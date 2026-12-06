namespace dot_net.Models;

public class ShellContext
{
    public string DisplayCurrency { get; set; } = "USD";
    public int? SelectedPropertyId { get; set; }
    public List<CurrencyInfo> Currencies { get; set; } = [];
    public List<PropertyInfo> Properties { get; set; } = [];
    public HelpText? Help { get; set; }
    public string ActiveNav { get; set; } = "dashboard";
    public int PendingAlertsCount { get; set; }
}

public class ChannelRevenuePoint
{
    public string Channel { get; set; } = "";
    public int BookingsCount { get; set; }
    public decimal RevenueUsd { get; set; }
}

public class PropertyPerformancePoint
{
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = "";
    public string City { get; set; } = "";
    public int BookingsCount { get; set; }
    public int GuestCount { get; set; }
    public decimal RevenueUsd { get; set; }
}

public class DashboardViewModel
{
    public decimal TotalRevenueUsd { get; set; }
    public decimal DirectRevenueUsd { get; set; }
    public decimal OtaRevenueUsd { get; set; }
    public decimal OtaCommissionSavedUsd { get; set; }
    public int TotalBookings { get; set; }
    public int DirectBookings { get; set; }
    public int TotalGuests { get; set; }
    public int RepeatGuests { get; set; }
    public decimal AverageRfm { get; set; }
    public int OpenTicketsCount { get; set; }
    public int HandoverChatsCount { get; set; }
    public int PendingReviewsCount { get; set; }
    public int PendingMergesCount { get; set; }
    public List<ChannelRevenuePoint> ChannelBreakdown { get; set; } = [];
    public List<PropertyPerformancePoint> PropertyPerformance { get; set; } = [];
    public List<Booking> RecentBookings { get; set; } = [];
    public List<ServiceTicket> UrgentTickets { get; set; } = [];
    public List<Conversation> ActiveConversations { get; set; } = [];
    public List<Guest> TopVipGuests { get; set; } = [];
}

public class GuestListViewModel
{
    public string? Query { get; set; }
    public string? ValueTier { get; set; }
    public string? Channel { get; set; }
    public List<Guest> Guests { get; set; } = [];
    public List<string> ValueTiers { get; set; } = [];
    public int PendingMergeCount { get; set; }
}

public class GuestDetailViewModel
{
    public Guest Guest { get; set; } = new();
    public List<GuestIdentifier> Identifiers { get; set; } = [];
    public List<GuestPreference> Preferences { get; set; } = [];
    public List<ConsentRecord> Consents { get; set; } = [];
    public List<GuestPrediction> Predictions { get; set; } = [];
    public List<Booking> Bookings { get; set; } = [];
    public List<Conversation> Conversations { get; set; } = [];
    public List<UpsellOffer> Upsells { get; set; } = [];
    public List<GuestFeedback> Feedbacks { get; set; } = [];
    public LoyaltyAccount? Loyalty { get; set; }
}

public class BookingsViewModel
{
    public string? StatusFilter { get; set; }
    public string? ChannelFilter { get; set; }
    public List<Booking> Bookings { get; set; } = [];
    public List<RoomInventory> Rooms { get; set; } = [];
    public List<RateRule> RateRules { get; set; } = [];
}

public class LeadsViewModel
{
    public List<CrmLead> Leads { get; set; } = [];
    public string[] Stages { get; } =
    [
        "NEW_ENQUIRY",
        "AI_RESPONDED",
        "QUOTATION_SENT",
        "BOOKING_LINK_SHARED",
        "FOLLOW_UP_REQUIRED",
        "BOOKING_CONFIRMED",
        "LOST"
    ];
}

public class InboxViewModel
{
    public List<Conversation> Conversations { get; set; } = [];
    public Conversation? SelectedConversation { get; set; }
    public List<ChatMessage> Messages { get; set; } = [];
    public List<VoiceCall> VoiceCalls { get; set; } = [];
}

public class GrowthViewModel
{
    public List<GuestSegment> Segments { get; set; } = [];
    public List<JourneyWorkflow> Journeys { get; set; } = [];
    public List<Campaign> Campaigns { get; set; } = [];
    public List<UpsellOffer> Upsells { get; set; } = [];
    public List<LoyaltyAccount> LoyaltyAccounts { get; set; } = [];
}

public class ReputationViewModel
{
    public List<GuestFeedback> Feedbacks { get; set; } = [];
    public List<ServiceTicket> Tickets { get; set; } = [];
    public List<RepaReview> Reviews { get; set; } = [];
}

public class AdminViewModel
{
    public List<Organization> Organizations { get; set; } = [];
    public List<PropertyInfo> Properties { get; set; } = [];
    public List<UserAccount> Users { get; set; } = [];
    public List<AiApiKey> ApiKeys { get; set; } = [];
    public List<LlmUsageLog> LlmLogs { get; set; } = [];
    public List<AppUsageLog> AppLogs { get; set; } = [];
}
