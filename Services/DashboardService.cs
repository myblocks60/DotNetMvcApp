using Dapper;
using dot_net.Data;
using dot_net.Models;

namespace dot_net.Services;

public sealed class DashboardService
{
    private readonly DbConnectionFactory _db;

    public DashboardService(DbConnectionFactory db) => _db = db;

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

        return new DashboardViewModel
        {
            TotalRevenueUsd = activeBookings.Sum(b => b.BaseAmountUsd),
            DirectRevenueUsd = directRev,
            OtaRevenueUsd = otaBookings.Sum(b => b.BaseAmountUsd),
            OtaCommissionSavedUsd = directRev * 0.18m,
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
}
