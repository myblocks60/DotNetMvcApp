using Dapper;
using dot_net.Data;
using dot_net.Models;

namespace dot_net.Services;

/// <summary>
/// Executes parameterized read and write operations against the GUEST_CRM MySQL database.
/// </summary>
public sealed class CrmDataService
{
    private readonly DbConnectionFactory _db;

    public CrmDataService(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(int? propertyId)
    {
        await using var conn = _db.CreateConnection();
        var propFilter = propertyId.HasValue ? "WHERE b.property_id = @propertyId" : "";
        var guestFilter = propertyId.HasValue ? "WHERE g.primary_property_id = @propertyId" : "";

        var bookings = (await conn.QueryAsync<Booking>($@"
            SELECT b.*, g.full_name AS guest_name, p.name AS property_name
            FROM bookings b
            JOIN guests g ON g.id = b.guest_id
            JOIN properties p ON p.id = b.property_id
            {propFilter}
            ORDER BY b.created_at DESC, b.id DESC", new { propertyId })).ToList();

        var activeBookings = bookings.Where(b => b.Status != "CANCELLED").ToList();
        var directBookings = activeBookings.Where(b => b.Channel.StartsWith("DIRECT", StringComparison.OrdinalIgnoreCase)).ToList();
        var otaBookings = activeBookings.Where(b => b.Channel == "OTA").ToList();

        var guests = (await conn.QueryAsync<Guest>($@"
            SELECT g.*, p.name AS property_name, l.tier_name AS loyalty_tier, l.points_balance
            FROM guests g
            JOIN properties p ON p.id = g.primary_property_id
            LEFT JOIN loyalty_accounts l ON l.guest_id = g.id
            {guestFilter}
            ORDER BY g.rfm_score DESC, g.ltv_total DESC", new { propertyId })).ToList();

        var channelBreakdown = activeBookings
            .GroupBy(b => b.Channel)
            .Select(grp => new ChannelRevenuePoint
            {
                Channel = grp.Key,
                BookingsCount = grp.Count(),
                RevenueUsd = grp.Sum(x => x.BaseAmountUsd)
            })
            .OrderByDescending(c => c.RevenueUsd)
            .ToList();

        var propertyPerf = (await conn.QueryAsync<PropertyPerformancePoint>(@"
            SELECT p.id AS property_id, p.name AS property_name, p.city,
                   COUNT(DISTINCT b.id) AS bookings_count,
                   COUNT(DISTINCT g.id) AS guest_count,
                   COALESCE(SUM(CASE WHEN b.status <> 'CANCELLED' THEN b.base_amount_usd ELSE 0 END), 0) AS revenue_usd
            FROM properties p
            LEFT JOIN bookings b ON b.property_id = p.id
            LEFT JOIN guests g ON g.primary_property_id = p.id
            GROUP BY p.id, p.name, p.city
            ORDER BY revenue_usd DESC")).ToList();

        var ticketWhere = propertyId.HasValue ? "WHERE t.property_id = @propertyId AND t.status <> 'RESOLVED'" : "WHERE t.status <> 'RESOLVED'";
        var urgentTickets = (await conn.QueryAsync<ServiceTicket>($@"
            SELECT t.*, g.full_name AS guest_name, p.name AS property_name
            FROM service_tickets t
            JOIN guests g ON g.id = t.guest_id
            JOIN properties p ON p.id = t.property_id
            {ticketWhere}
            ORDER BY FIELD(t.priority, 'CRITICAL','HIGH','MEDIUM','LOW'), t.created_at DESC
            LIMIT 5", new { propertyId })).ToList();

        var convWhere = propertyId.HasValue ? "WHERE c.property_id = @propertyId" : "";
        var activeConvs = (await conn.QueryAsync<Conversation>($@"
            SELECT c.*, g.full_name AS guest_name, g.value_tier AS guest_tier, p.name AS property_name
            FROM conversations c
            JOIN guests g ON g.id = c.guest_id
            JOIN properties p ON p.id = c.property_id
            {convWhere}
            ORDER BY FIELD(c.status,'HUMAN_HANDOVER','AI_ACTIVE','CLOSED'), c.last_message_at DESC
            LIMIT 5", new { propertyId })).ToList();

        var pendingReviews = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM repa_reviews WHERE approval_status = 'PENDING_APPROVAL'" +
            (propertyId.HasValue ? " AND property_id = @propertyId" : ""), new { propertyId });

        var pendingMerges = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM guest_merge_queue WHERE status = 'PENDING'" +
            (propertyId.HasValue ? " AND property_id = @propertyId" : ""), new { propertyId });

        var directRev = directBookings.Sum(b => b.BaseAmountUsd);
        // Typical 18% OTA commission saved on direct bookings
        var commissionSaved = directRev * 0.18m;

        return new DashboardViewModel
        {
            TotalRevenueUsd = activeBookings.Sum(b => b.BaseAmountUsd),
            DirectRevenueUsd = directRev,
            OtaRevenueUsd = otaBookings.Sum(b => b.BaseAmountUsd),
            OtaCommissionSavedUsd = commissionSaved,
            TotalBookings = activeBookings.Count,
            DirectBookings = directBookings.Count,
            TotalGuests = guests.Count,
            RepeatGuests = guests.Count(g => g.VisitCount > 1),
            AverageRfm = guests.Count > 0 ? Math.Round((decimal)guests.Average(g => g.RfmScore), 1) : 0,
            OpenTicketsCount = urgentTickets.Count,
            HandoverChatsCount = activeConvs.Count(c => c.Status == "HUMAN_HANDOVER"),
            PendingReviewsCount = pendingReviews,
            PendingMergesCount = pendingMerges,
            ChannelBreakdown = channelBreakdown,
            PropertyPerformance = propertyPerf,
            RecentBookings = bookings.Take(7).ToList(),
            UrgentTickets = urgentTickets,
            ActiveConversations = activeConvs,
            TopVipGuests = guests.Take(5).ToList()
        };
    }

    public async Task<GuestListViewModel> GetGuestsAsync(int? propertyId, string? query, string? valueTier, string? channel)
    {
        await using var conn = _db.CreateConnection();
        var conditions = new List<string>();
        if (propertyId.HasValue) conditions.Add("g.primary_property_id = @propertyId");
        if (!string.IsNullOrWhiteSpace(valueTier)) conditions.Add("g.value_tier = @valueTier");
        if (!string.IsNullOrWhiteSpace(channel)) conditions.Add("g.preferred_channel = @channel");
        if (!string.IsNullOrWhiteSpace(query))
            conditions.Add("(g.full_name LIKE @q OR g.email LIKE @q OR g.phone_e164 LIKE @q OR g.city LIKE @q)");

        var where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
        var guests = (await conn.QueryAsync<Guest>($@"
            SELECT g.*, p.name AS property_name, o.name AS organization_name,
                   l.tier_name AS loyalty_tier, l.points_balance
            FROM guests g
            JOIN properties p ON p.id = g.primary_property_id
            JOIN organizations o ON o.id = g.organization_id
            LEFT JOIN loyalty_accounts l ON l.guest_id = g.id
            {where}
            ORDER BY g.rfm_score DESC, g.ltv_total DESC",
            new { propertyId, valueTier, channel, q = $"%{query?.Trim()}%" })).ToList();

        var tiers = (await conn.QueryAsync<string>(
            "SELECT option_value FROM dropdown_configs WHERE dropdown_key = 'value_tier' AND is_active = 1 ORDER BY sort_order")).ToList();

        var pendingMerges = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM guest_merge_queue WHERE status = 'PENDING'");

        return new GuestListViewModel
        {
            Query = query,
            ValueTier = valueTier,
            Channel = channel,
            Guests = guests,
            ValueTiers = tiers,
            PendingMergeCount = pendingMerges
        };
    }

    public async Task<GuestDetailViewModel?> GetGuestDetailAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        var guest = await conn.QueryFirstOrDefaultAsync<Guest>(@"
            SELECT g.*, p.name AS property_name, o.name AS organization_name,
                   l.tier_name AS loyalty_tier, l.points_balance
            FROM guests g
            JOIN properties p ON p.id = g.primary_property_id
            JOIN organizations o ON o.id = g.organization_id
            LEFT JOIN loyalty_accounts l ON l.guest_id = g.id
            WHERE g.id = @id", new { id });

        if (guest is null) return null;

        var identifiers = (await conn.QueryAsync<GuestIdentifier>(
            "SELECT * FROM guest_identifiers WHERE guest_id = @id ORDER BY is_verified DESC, id", new { id })).ToList();
        var preferences = (await conn.QueryAsync<GuestPreference>(
            "SELECT * FROM guest_preferences WHERE guest_id = @id ORDER BY source, confidence DESC", new { id })).ToList();
        var consents = (await conn.QueryAsync<ConsentRecord>(
            "SELECT * FROM consent_records WHERE guest_id = @id ORDER BY id", new { id })).ToList();
        var predictions = (await conn.QueryAsync<GuestPrediction>(
            "SELECT * FROM guest_predictions WHERE guest_id = @id ORDER BY FIELD(prediction_type,'REPEAT','UPSELL','CHURN')", new { id })).ToList();
        var bookings = (await conn.QueryAsync<Booking>(@"
            SELECT b.*, p.name AS property_name
            FROM bookings b JOIN properties p ON p.id = b.property_id
            WHERE b.guest_id = @id ORDER BY b.check_in DESC", new { id })).ToList();
        var convs = (await conn.QueryAsync<Conversation>(@"
            SELECT c.*, p.name AS property_name
            FROM conversations c JOIN properties p ON p.id = c.property_id
            WHERE c.guest_id = @id ORDER BY c.last_message_at DESC", new { id })).ToList();
        var upsells = (await conn.QueryAsync<UpsellOffer>(@"
            SELECT u.*, p.name AS property_name
            FROM upsell_offers u JOIN properties p ON p.id = u.property_id
            WHERE u.guest_id = @id ORDER BY u.created_at DESC", new { id })).ToList();
        var feedbacks = (await conn.QueryAsync<GuestFeedback>(@"
            SELECT f.*, p.name AS property_name
            FROM guest_feedback f JOIN properties p ON p.id = f.property_id
            WHERE f.guest_id = @id ORDER BY f.created_at DESC", new { id })).ToList();
        var loyalty = await conn.QueryFirstOrDefaultAsync<LoyaltyAccount>(
            "SELECT * FROM loyalty_accounts WHERE guest_id = @id", new { id });

        return new GuestDetailViewModel
        {
            Guest = guest,
            Identifiers = identifiers,
            Preferences = preferences,
            Consents = consents,
            Predictions = predictions,
            Bookings = bookings,
            Conversations = convs,
            Upsells = upsells,
            Feedbacks = feedbacks,
            Loyalty = loyalty
        };
    }

    public async Task ToggleConsentAsync(int consentId, string status)
    {
        var normalized = status == "OPT_IN" ? "OPT_IN" : "OPT_OUT";
        await using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE consent_records SET status = @status, source = 'STAFF_CONSOLE', updated_at = NOW() WHERE id = @consentId",
            new { status = normalized, consentId });
    }

    public async Task<List<GuestMergeItem>> GetMergeQueueAsync()
    {
        await using var conn = _db.CreateConnection();
        return (await conn.QueryAsync<GuestMergeItem>(@"
            SELECT m.*, sg.full_name AS source_guest_name, sg.phone_e164 AS source_phone, sg.email AS source_email,
                   tg.full_name AS target_guest_name, tg.phone_e164 AS target_phone, tg.email AS target_email
            FROM guest_merge_queue m
            JOIN guests sg ON sg.id = m.source_guest_id
            JOIN guests tg ON tg.id = m.target_guest_id
            ORDER BY FIELD(m.status,'PENDING','MERGED','REJECTED'), m.created_at DESC")).ToList();
    }

    public async Task UpdateMergeStatusAsync(int mergeId, string decision)
    {
        var status = decision == "MERGED" ? "MERGED" : "REJECTED";
        await using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE guest_merge_queue SET status = @status, reviewed_at = NOW() WHERE id = @mergeId",
            new { status, mergeId });
    }

    public async Task<BookingsViewModel> GetBookingsAsync(int? propertyId, string? status, string? channel)
    {
        await using var conn = _db.CreateConnection();
        var conds = new List<string>();
        if (propertyId.HasValue) conds.Add("b.property_id = @propertyId");
        if (!string.IsNullOrWhiteSpace(status)) conds.Add("b.status = @status");
        if (!string.IsNullOrWhiteSpace(channel)) conds.Add("b.channel = @channel");
        var where = conds.Count > 0 ? "WHERE " + string.Join(" AND ", conds) : "";

        var bookings = (await conn.QueryAsync<Booking>($@"
            SELECT b.*, g.full_name AS guest_name, p.name AS property_name
            FROM bookings b
            JOIN guests g ON g.id = b.guest_id
            JOIN properties p ON p.id = b.property_id
            {where}
            ORDER BY b.check_in DESC", new { propertyId, status, channel })).ToList();

        var roomWhere = propertyId.HasValue ? "WHERE r.property_id = @propertyId" : "";
        var rooms = (await conn.QueryAsync<RoomInventory>($@"
            SELECT r.*, p.name AS property_name
            FROM room_inventory r
            JOIN properties p ON p.id = r.property_id
            {roomWhere}
            ORDER BY r.property_id, r.base_rate", new { propertyId })).ToList();

        var rules = (await conn.QueryAsync<RateRule>($@"
            SELECT rr.*, p.name AS property_name
            FROM rate_rules rr
            JOIN properties p ON p.id = rr.property_id
            {(propertyId.HasValue ? "WHERE rr.property_id = @propertyId" : "")}
            ORDER BY rr.is_active DESC, rr.max_discount_pct DESC", new { propertyId })).ToList();

        return new BookingsViewModel
        {
            StatusFilter = status,
            ChannelFilter = channel,
            Bookings = bookings,
            Rooms = rooms,
            RateRules = rules
        };
    }

    public async Task<LeadsViewModel> GetLeadsAsync(int? propertyId)
    {
        await using var conn = _db.CreateConnection();
        var where = propertyId.HasValue ? "WHERE l.property_id = @propertyId" : "";
        var leads = (await conn.QueryAsync<CrmLead>($@"
            SELECT l.*, g.full_name AS guest_name, g.phone_e164 AS guest_phone, p.name AS property_name
            FROM crm_leads l
            JOIN guests g ON g.id = l.guest_id
            JOIN properties p ON p.id = l.property_id
            {where}
            ORDER BY l.updated_at DESC", new { propertyId })).ToList();

        return new LeadsViewModel { Leads = leads };
    }

    public async Task UpdateLeadStatusAsync(int leadId, string status)
    {
        await using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE crm_leads SET status = @status, updated_at = NOW() WHERE id = @leadId",
            new { status, leadId });
    }

    public async Task<InboxViewModel> GetInboxAsync(int? propertyId, int? conversationId)
    {
        await using var conn = _db.CreateConnection();
        var where = propertyId.HasValue ? "WHERE c.property_id = @propertyId" : "";
        var convs = (await conn.QueryAsync<Conversation>($@"
            SELECT c.*, g.full_name AS guest_name, g.phone_e164 AS guest_phone, g.value_tier AS guest_tier, p.name AS property_name
            FROM conversations c
            JOIN guests g ON g.id = c.guest_id
            JOIN properties p ON p.id = c.property_id
            {where}
            ORDER BY FIELD(c.status,'HUMAN_HANDOVER','AI_ACTIVE','CLOSED'), c.last_message_at DESC", new { propertyId })).ToList();

        var selected = conversationId.HasValue
            ? convs.FirstOrDefault(c => c.Id == conversationId.Value) ?? convs.FirstOrDefault()
            : convs.FirstOrDefault();

        var messages = selected is null
            ? []
            : (await conn.QueryAsync<ChatMessage>(
                "SELECT * FROM messages WHERE conversation_id = @cid ORDER BY created_at ASC, id ASC",
                new { cid = selected.Id })).ToList();

        var voiceCalls = (await conn.QueryAsync<VoiceCall>($@"
            SELECT v.*, g.full_name AS guest_name, p.name AS property_name
            FROM voice_calls v
            LEFT JOIN guests g ON g.id = v.guest_id
            JOIN properties p ON p.id = v.property_id
            {(propertyId.HasValue ? "WHERE v.property_id = @propertyId" : "")}
            ORDER BY v.created_at DESC", new { propertyId })).ToList();

        return new InboxViewModel
        {
            Conversations = convs,
            SelectedConversation = selected,
            Messages = messages,
            VoiceCalls = voiceCalls
        };
    }

    public async Task SendAgentMessageAsync(int conversationId, string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return;
        await using var conn = _db.CreateConnection();
        var conv = await conn.QueryFirstOrDefaultAsync<Conversation>(
            "SELECT id, organization_id, property_id FROM conversations WHERE id = @conversationId",
            new { conversationId });
        if (conv is null) return;

        await conn.ExecuteAsync(@"
            INSERT INTO messages (conversation_id, organization_id, property_id, sender_type, sender_name, content, delivery_status, created_at)
            VALUES (@conversationId, @orgId, @propId, 'AGENT', 'Front Desk Concierge', @content, 'SENT', NOW())",
            new { conversationId, orgId = conv.OrganizationId, propId = conv.PropertyId, content = content.Trim() });

        await conn.ExecuteAsync(
            "UPDATE conversations SET last_message_at = NOW(), unread_count = 0 WHERE id = @conversationId",
            new { conversationId });
    }

    public async Task UpdateConversationStatusAsync(int conversationId, string status)
    {
        await using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE conversations SET status = @status WHERE id = @conversationId",
            new { status, conversationId });
    }

    public async Task<GrowthViewModel> GetGrowthAsync(int? propertyId)
    {
        await using var conn = _db.CreateConnection();
        var segments = (await conn.QueryAsync<GuestSegment>(@"
            SELECT s.*, o.name AS organization_name
            FROM guest_segments s
            JOIN organizations o ON o.id = s.organization_id
            ORDER BY s.guest_count DESC")).ToList();

        var journeys = (await conn.QueryAsync<JourneyWorkflow>($@"
            SELECT j.*, p.name AS property_name
            FROM journey_workflows j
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
            GROUP BY c.id, p.name, s.name
            ORDER BY c.created_at DESC", new { propertyId })).ToList();

        var upsells = (await conn.QueryAsync<UpsellOffer>($@"
            SELECT u.*, g.full_name AS guest_name, p.name AS property_name
            FROM upsell_offers u
            JOIN guests g ON g.id = u.guest_id
            JOIN properties p ON p.id = u.property_id
            {(propertyId.HasValue ? "WHERE u.property_id = @propertyId" : "")}
            ORDER BY u.created_at DESC", new { propertyId })).ToList();

        var loyalty = (await conn.QueryAsync<LoyaltyAccount>(@"
            SELECT l.*, g.full_name AS guest_name, g.city AS guest_city, o.name AS organization_name
            FROM loyalty_accounts l
            JOIN guests g ON g.id = l.guest_id
            JOIN organizations o ON o.id = l.organization_id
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
            FROM guest_feedback f
            JOIN guests g ON g.id = f.guest_id
            JOIN properties p ON p.id = f.property_id
            {propWhere}
            ORDER BY f.created_at DESC", new { propertyId })).ToList();

        var tickets = (await conn.QueryAsync<ServiceTicket>($@"
            SELECT t.*, g.full_name AS guest_name, p.name AS property_name
            FROM service_tickets t
            JOIN guests g ON g.id = t.guest_id
            JOIN properties p ON p.id = t.property_id
            {(propertyId.HasValue ? "WHERE t.property_id = @propertyId" : "")}
            ORDER BY FIELD(t.status,'OPEN','IN_PROGRESS','RESOLVED'), FIELD(t.priority,'CRITICAL','HIGH','MEDIUM','LOW')", new { propertyId })).ToList();

        var reviews = (await conn.QueryAsync<RepaReview>($@"
            SELECT r.*, p.name AS property_name
            FROM repa_reviews r
            JOIN properties p ON p.id = r.property_id
            {(propertyId.HasValue ? "WHERE r.property_id = @propertyId" : "")}
            ORDER BY FIELD(r.approval_status,'PENDING_APPROVAL','APPROVED','PUBLISHED','REJECTED'), r.created_at DESC", new { propertyId })).ToList();

        return new ReputationViewModel
        {
            Feedbacks = feedbacks,
            Tickets = tickets,
            Reviews = reviews
        };
    }

    public async Task UpdateTicketStatusAsync(int ticketId, string status)
    {
        await using var conn = _db.CreateConnection();
        var resolvedExpr = status == "RESOLVED" ? "NOW()" : "NULL";
        await conn.ExecuteAsync(
            $"UPDATE service_tickets SET status = @status, resolved_at = {resolvedExpr} WHERE id = @ticketId",
            new { status, ticketId });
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
            WHERE id = @reviewId",
            new { approvalStatus, draftReply, reviewId });
    }

    public async Task<AdminViewModel> GetAdminAsync()
    {
        await using var conn = _db.CreateConnection();
        var orgs = (await conn.QueryAsync<Organization>("SELECT * FROM organizations ORDER BY id")).ToList();
        var props = (await conn.QueryAsync<PropertyInfo>(@"
            SELECT p.*, o.name AS organization_name
            FROM properties p JOIN organizations o ON o.id = p.organization_id
            ORDER BY p.organization_id, p.id")).ToList();
        var users = (await conn.QueryAsync<UserAccount>(@"
            SELECT u.*, o.name AS organization_name
            FROM users u LEFT JOIN organizations o ON o.id = u.organization_id
            ORDER BY u.id")).ToList();
        var apiKeys = (await conn.QueryAsync<AiApiKey>(
            "SELECT * FROM ai_api_keys ORDER BY task_type, priority_order")).ToList();
        var llmLogs = (await conn.QueryAsync<LlmUsageLog>(
            "SELECT * FROM llm_usage_logs ORDER BY created_at DESC LIMIT 20")).ToList();
        var appLogs = (await conn.QueryAsync<AppUsageLog>(
            "SELECT * FROM app_usage_logs ORDER BY created_at DESC LIMIT 20")).ToList();

        return new AdminViewModel
        {
            Organizations = orgs,
            Properties = props,
            Users = users,
            ApiKeys = apiKeys,
            LlmLogs = llmLogs,
            AppLogs = appLogs
        };
    }
}
