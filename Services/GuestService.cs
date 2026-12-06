using Dapper;
using dot_net.Data;
using dot_net.Models;

namespace dot_net.Services;

public sealed class GuestService
{
    private readonly DbConnectionFactory _db;

    public GuestService(DbConnectionFactory db) => _db = db;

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

        return new GuestDetailViewModel
        {
            Guest = guest,
            Identifiers = (await conn.QueryAsync<GuestIdentifier>(
                "SELECT * FROM guest_identifiers WHERE guest_id = @id ORDER BY is_verified DESC, id", new { id })).ToList(),
            Preferences = (await conn.QueryAsync<GuestPreference>(
                "SELECT * FROM guest_preferences WHERE guest_id = @id ORDER BY source, confidence DESC", new { id })).ToList(),
            Consents = (await conn.QueryAsync<ConsentRecord>(
                "SELECT * FROM consent_records WHERE guest_id = @id ORDER BY id", new { id })).ToList(),
            Predictions = (await conn.QueryAsync<GuestPrediction>(
                "SELECT * FROM guest_predictions WHERE guest_id = @id ORDER BY FIELD(prediction_type,'REPEAT','UPSELL','CHURN')", new { id })).ToList(),
            Bookings = (await conn.QueryAsync<Booking>(@"
                SELECT b.*, p.name AS property_name FROM bookings b JOIN properties p ON p.id = b.property_id
                WHERE b.guest_id = @id ORDER BY b.check_in DESC", new { id })).ToList(),
            Conversations = (await conn.QueryAsync<Conversation>(@"
                SELECT c.*, p.name AS property_name FROM conversations c JOIN properties p ON p.id = c.property_id
                WHERE c.guest_id = @id ORDER BY c.last_message_at DESC", new { id })).ToList(),
            Upsells = (await conn.QueryAsync<UpsellOffer>(@"
                SELECT u.*, p.name AS property_name FROM upsell_offers u JOIN properties p ON p.id = u.property_id
                WHERE u.guest_id = @id ORDER BY u.created_at DESC", new { id })).ToList(),
            Feedbacks = (await conn.QueryAsync<GuestFeedback>(@"
                SELECT f.*, p.name AS property_name FROM guest_feedback f JOIN properties p ON p.id = f.property_id
                WHERE f.guest_id = @id ORDER BY f.created_at DESC", new { id })).ToList(),
            Loyalty = await conn.QueryFirstOrDefaultAsync<LoyaltyAccount>(
                "SELECT * FROM loyalty_accounts WHERE guest_id = @id", new { id })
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
}
