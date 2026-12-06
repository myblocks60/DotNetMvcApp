using Dapper;
using dot_net.Data;
using dot_net.Models;

namespace dot_net.Services;

public sealed class GrowthService
{
    private readonly DbConnectionFactory _db;

    public GrowthService(DbConnectionFactory db) => _db = db;

    public async Task<GrowthViewModel> GetGrowthAsync(int? propertyId)
    {
        await using var conn = _db.CreateConnection();
        var segments = (await conn.QueryAsync<GuestSegment>(@"
            SELECT s.*, o.name AS organization_name FROM guest_segments s
            JOIN organizations o ON o.id = s.organization_id ORDER BY s.guest_count DESC")).ToList();

        var journeys = (await conn.QueryAsync<JourneyWorkflow>($@"
            SELECT j.*, p.name AS property_name FROM journey_workflows j
            JOIN properties p ON p.id = j.property_id
            {(propertyId.HasValue ? "WHERE j.property_id = @propertyId" : "")}
            ORDER BY j.property_id, FIELD(j.stage,'ENQUIRY','BOOKING_CONFIRMED','PRE_ARRIVAL','CHECK_IN','IN_STAY','CHECKOUT','POST_STAY','WIN_BACK')",
            new { propertyId })).ToList();

        var campaigns = (await conn.QueryAsync<Campaign>($@"
            SELECT c.*, p.name AS property_name, s.name AS segment_name,
                   COALESCE(SUM(ca.attributed_revenue / NULLIF(cur.rate_to_usd, 0)), 0) AS attributed_revenue_usd,
                   COUNT(ca.id) AS attributed_bookings
            FROM campaigns c
            JOIN properties p ON p.id = c.property_id
            LEFT JOIN guest_segments s ON s.id = c.segment_id
            LEFT JOIN campaign_attribution ca ON ca.campaign_id = c.id
            LEFT JOIN currencies cur ON cur.code = ca.currency_code
            {(propertyId.HasValue ? "WHERE c.property_id = @propertyId" : "")}
            GROUP BY c.id, p.name, s.name ORDER BY c.created_at DESC", new { propertyId })).ToList();

        var upsells = (await conn.QueryAsync<UpsellOffer>($@"
            SELECT u.*, g.full_name AS guest_name, p.name AS property_name
            FROM upsell_offers u JOIN guests g ON g.id = u.guest_id JOIN properties p ON p.id = u.property_id
            {(propertyId.HasValue ? "WHERE u.property_id = @propertyId" : "")}
            ORDER BY u.created_at DESC", new { propertyId })).ToList();

        var loyalty = (await conn.QueryAsync<LoyaltyAccount>(@"
            SELECT l.*, g.full_name AS guest_name, g.city AS guest_city, o.name AS organization_name
            FROM loyalty_accounts l JOIN guests g ON g.id = l.guest_id JOIN organizations o ON o.id = l.organization_id
            ORDER BY l.points_balance DESC")).ToList();

        return new GrowthViewModel
        {
            Segments = segments,
            Journeys = journeys,
            Campaigns = campaigns,
            Upsells = upsells,
            LoyaltyAccounts = loyalty
        };
    }

    public async Task ToggleJourneyAsync(int journeyId, bool isActive)
    {
        await using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("UPDATE journey_workflows SET is_active = @isActive WHERE id = @journeyId", new { isActive, journeyId });
    }

    public async Task<ReputationViewModel> GetReputationAsync(int? propertyId)
    {
        await using var conn = _db.CreateConnection();
        var propWhere = propertyId.HasValue ? "WHERE f.property_id = @propertyId" : "";
        var feedbacks = (await conn.QueryAsync<GuestFeedback>($@"
            SELECT f.*, g.full_name AS guest_name, p.name AS property_name
            FROM guest_feedback f JOIN guests g ON g.id = f.guest_id JOIN properties p ON p.id = f.property_id
            {propWhere} ORDER BY f.created_at DESC", new { propertyId })).ToList();

        var tickets = (await conn.QueryAsync<ServiceTicket>($@"
            SELECT t.*, g.full_name AS guest_name, p.name AS property_name
            FROM service_tickets t JOIN guests g ON g.id = t.guest_id JOIN properties p ON p.id = t.property_id
            {(propertyId.HasValue ? "WHERE t.property_id = @propertyId" : "")}
            ORDER BY FIELD(t.status,'OPEN','IN_PROGRESS','RESOLVED'), FIELD(t.priority,'CRITICAL','HIGH','MEDIUM','LOW')", new { propertyId })).ToList();

        var reviews = (await conn.QueryAsync<RepaReview>($@"
            SELECT r.*, p.name AS property_name FROM repa_reviews r JOIN properties p ON p.id = r.property_id
            {(propertyId.HasValue ? "WHERE r.property_id = @propertyId" : "")}
            ORDER BY FIELD(r.approval_status,'PENDING_APPROVAL','APPROVED','PUBLISHED','REJECTED'), r.created_at DESC", new { propertyId })).ToList();

        return new ReputationViewModel { Feedbacks = feedbacks, Tickets = tickets, Reviews = reviews };
    }

    public async Task UpdateTicketStatusAsync(int ticketId, string status)
    {
        await using var conn = _db.CreateConnection();
        var resolvedExpr = status == "RESOLVED" ? "NOW()" : "NULL";
        await conn.ExecuteAsync($"UPDATE service_tickets SET status = @status, resolved_at = {resolvedExpr} WHERE id = @ticketId", new { status, ticketId });
    }

    public async Task UpdateReviewApprovalAsync(int reviewId, string approvalStatus, string? draftReply)
    {
        await using var conn = _db.CreateConnection();
        var pubExpr = approvalStatus == "PUBLISHED" ? "NOW()" : "NULL";
        await conn.ExecuteAsync($@"
            UPDATE repa_reviews
            SET approval_status = @approvalStatus,
                ai_draft_reply = COALESCE(@draftReply, ai_draft_reply),
                published_at = {pubExpr}
            WHERE id = @reviewId", new { approvalStatus, draftReply, reviewId });
    }

    public async Task<AdminViewModel> GetAdminAsync()
    {
        await using var conn = _db.CreateConnection();
        return new AdminViewModel
        {
            Organizations = (await conn.QueryAsync<Organization>("SELECT * FROM organizations ORDER BY id")).ToList(),
            Properties = (await conn.QueryAsync<PropertyInfo>(@"
                SELECT p.*, o.name AS organization_name FROM properties p JOIN organizations o ON o.id = p.organization_id
                ORDER BY p.organization_id, p.id")).ToList(),
            Users = (await conn.QueryAsync<UserAccount>(@"
                SELECT u.*, o.name AS organization_name FROM users u LEFT JOIN organizations o ON o.id = u.organization_id
                ORDER BY u.id")).ToList(),
            ApiKeys = (await conn.QueryAsync<AiApiKey>("SELECT * FROM ai_api_keys ORDER BY task_type, priority_order")).ToList(),
            LlmLogs = (await conn.QueryAsync<LlmUsageLog>("SELECT * FROM llm_usage_logs ORDER BY created_at DESC LIMIT 20")).ToList(),
            AppLogs = (await conn.QueryAsync<AppUsageLog>("SELECT * FROM app_usage_logs ORDER BY created_at DESC LIMIT 20")).ToList()
        };
    }
}
