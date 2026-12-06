namespace dot_net.Models;

public class Booking
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int PropertyId { get; set; }
    public int GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? PropertyName { get; set; }
    public string PmsBookingRef { get; set; } = "";
    public string Channel { get; set; } = "";
    public string ChannelName { get; set; } = "";
    public decimal OtaCommissionPct { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int Nights { get; set; }
    public int Adults { get; set; }
    public int Children { get; set; }
    public string RoomType { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public decimal BaseAmountUsd { get; set; }
    public string Status { get; set; } = "";
    public string? SpecialRequests { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RoomInventory
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string RoomTypeCode { get; set; } = "";
    public string RoomTypeName { get; set; } = "";
    public decimal BaseRate { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int MaxAdults { get; set; }
    public int MaxChildren { get; set; }
    public string? AmenitiesJson { get; set; }
}

public class RateRule
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string PromoCode { get; set; } = "";
    public string Title { get; set; } = "";
    public decimal MaxDiscountPct { get; set; }
    public int MinNights { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
}

public class CrmLead
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int PropertyId { get; set; }
    public int GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? GuestPhone { get; set; }
    public string? PropertyName { get; set; }
    public int? ConversationId { get; set; }
    public string SourceChannel { get; set; } = "";
    public DateTime? CheckInReq { get; set; }
    public DateTime? CheckOutReq { get; set; }
    public string? PaxJson { get; set; }
    public string? PreferredRoomType { get; set; }
    public decimal? QuotedAmount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public string Status { get; set; } = "";
    public string? LostReason { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class Conversation
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int PropertyId { get; set; }
    public int GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? GuestPhone { get; set; }
    public string? GuestTier { get; set; }
    public string? PropertyName { get; set; }
    public string Channel { get; set; } = "";
    public string Status { get; set; } = "";
    public string LanguageCode { get; set; } = "en";
    public string SentimentLabel { get; set; } = "NEUTRAL";
    public string? AiSummary { get; set; }
    public int UnreadCount { get; set; }
    public DateTime LastMessageAt { get; set; }
}

public class ChatMessage
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public int OrganizationId { get; set; }
    public int PropertyId { get; set; }
    public string SenderType { get; set; } = "";
    public string? SenderName { get; set; }
    public string Content { get; set; } = "";
    public string? ToolCallsJson { get; set; }
    public string DeliveryStatus { get; set; } = "SENT";
    public DateTime CreatedAt { get; set; }
}

public class VoiceCall
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int? GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? PropertyName { get; set; }
    public string Direction { get; set; } = "";
    public string CallerNumber { get; set; } = "";
    public int DurationSec { get; set; }
    public string LanguageCode { get; set; } = "";
    public decimal SentimentScore { get; set; }
    public bool TraiWindowOk { get; set; }
    public string? TranscriptText { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
