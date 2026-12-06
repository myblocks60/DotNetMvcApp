using Dapper;
using dot_net.Data;
using dot_net.Models;

namespace dot_net.Services;

public sealed class OperationsService
{
    private readonly DbConnectionFactory _db;

    public OperationsService(DbConnectionFactory db) => _db = db;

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
            SELECT r.*, p.name AS property_name FROM room_inventory r
            JOIN properties p ON p.id = r.property_id {roomWhere}
            ORDER BY r.property_id, r.base_rate", new { propertyId })).ToList();

        var rules = (await conn.QueryAsync<RateRule>($@"
            SELECT rr.*, p.name AS property_name FROM rate_rules rr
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
}
