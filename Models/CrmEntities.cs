namespace dot_net.Models;

public class CurrencyInfo
{
    public string Code { get; set; } = "USD";
    public string Name { get; set; } = "";
    public string Symbol { get; set; } = "$";
    public byte DecimalPlaces { get; set; } = 2;
    public decimal RateToUsd { get; set; } = 1m;
}

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public string BaseCurrency { get; set; } = "USD";
    public string PlanTier { get; set; } = "";
    public int DpdpRetentionDays { get; set; }
    public decimal LoyaltyPointsPerUnit { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class PropertyInfo
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string? OrganizationName { get; set; }
    public string Name { get; set; } = "";
    public string PropertyType { get; set; } = "";
    public string City { get; set; } = "";
    public string? StateRegion { get; set; }
    public string CountryCode { get; set; } = "";
    public string Timezone { get; set; } = "";
    public string DefaultCurrency { get; set; } = "USD";
    public decimal TaxRate { get; set; }
    public string? PmsPropertyCode { get; set; }
    public bool IsActive { get; set; }
}

public class HelpText
{
    public int Id { get; set; }
    public string SectionKey { get; set; } = "";
    public string SectionTitle { get; set; } = "";
    public string HelpSummary { get; set; } = "";
    public string HelpDetails { get; set; } = "";
    public string? TipsJson { get; set; }
}

public class Guest
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int PrimaryPropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string? OrganizationName { get; set; }
    public string? Salutation { get; set; }
    public string LegalName { get; set; } = "";
    public string? PreferredName { get; set; }
    public string FullName { get; set; } = "";
    public DateTime? Dob { get; set; }
    public DateTime? AnniversaryDate { get; set; }
    public string? Nationality { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string CountryCode { get; set; } = "";
    public string? PhoneE164 { get; set; }
    public string? SecondaryPhoneE164 { get; set; }
    public string? Email { get; set; }
    public string PreferredLang { get; set; } = "en";
    public string PreferredChannel { get; set; } = "whatsapp";
    public decimal LtvTotal { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public int VisitCount { get; set; }
    public int TotalNights { get; set; }
    public decimal Abv { get; set; }
    public int DirectBookingsCount { get; set; }
    public int OtaBookingsCount { get; set; }
    public int CancellationCount { get; set; }
    public string? PreferredRoomCategory { get; set; }
    public string PartyComposition { get; set; } = "";
    public string? DietaryNotes { get; set; }
    public int RfmScore { get; set; }
    public string ValueTier { get; set; } = "";
    public DateTime? LastStayDate { get; set; }
    public bool IsAnonymized { get; set; }
    public string? LoyaltyTier { get; set; }
    public int? PointsBalance { get; set; }
}

public class GuestIdentifier
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public string IdType { get; set; } = "";
    public string IdValue { get; set; } = "";
    public bool IsVerified { get; set; }
    public bool IsProxy { get; set; }
    public decimal ConfidenceScore { get; set; }
}

public class GuestPreference
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public string Category { get; set; } = "";
    public string PreferenceValue { get; set; } = "";
    public string Source { get; set; } = "";
    public decimal Confidence { get; set; }
}

public class ConsentRecord
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public string Purpose { get; set; } = "";
    public string Status { get; set; } = "";
    public string Source { get; set; } = "";
    public DateTime UpdatedAt { get; set; }
}

public class GuestPrediction
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public string PredictionType { get; set; } = "";
    public decimal Score { get; set; }
    public string TargetWindow { get; set; } = "";
    public string? RecommendedPackage { get; set; }
    public DateTime? OptimalOutreachDate { get; set; }
    public string FactorsJson { get; set; } = "[]";
}

public class GuestMergeItem
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int PropertyId { get; set; }
    public int SourceGuestId { get; set; }
    public int TargetGuestId { get; set; }
    public string? SourceGuestName { get; set; }
    public string? TargetGuestName { get; set; }
    public string? SourcePhone { get; set; }
    public string? TargetPhone { get; set; }
    public string? SourceEmail { get; set; }
    public string? TargetEmail { get; set; }
    public decimal MatchScore { get; set; }
    public string MatchReason { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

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

public class GuestSegment
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string? OrganizationName { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string SegmentType { get; set; } = "";
    public string RuleDefinitionJson { get; set; } = "{}";
    public string TargetChannel { get; set; } = "";
    public int GuestCount { get; set; }
    public bool IsDynamic { get; set; }
}

public class JourneyWorkflow
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string Stage { get; set; } = "";
    public string TriggerEvent { get; set; } = "";
    public string Channel { get; set; } = "";
    public string TemplateText { get; set; } = "";
    public int DelayHours { get; set; }
    public bool IsActive { get; set; }
    public int ExecutionsCount { get; set; }
}

public class Campaign
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string? SegmentName { get; set; }
    public string Name { get; set; } = "";
    public string Channel { get; set; } = "";
    public string LanguageCode { get; set; } = "";
    public string MessageBody { get; set; } = "";
    public string? OfferRuleJson { get; set; }
    public string Status { get; set; } = "";
    public int SentCount { get; set; }
    public decimal AttributedRevenueUsd { get; set; }
    public int AttributedBookings { get; set; }
}

public class UpsellOffer
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? PropertyName { get; set; }
    public string OfferType { get; set; } = "";
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class LoyaltyAccount
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? OrganizationName { get; set; }
    public string? GuestCity { get; set; }
    public string TierName { get; set; } = "";
    public int PointsBalance { get; set; }
    public int LifetimePoints { get; set; }
    public string ReferralCode { get; set; } = "";
    public int ReferralsCount { get; set; }
}

public class GuestFeedback
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? PropertyName { get; set; }
    public string Source { get; set; } = "";
    public byte? Rating { get; set; }
    public string? CommentText { get; set; }
    public decimal SentimentScore { get; set; }
    public string Urgency { get; set; } = "";
    public string? AspectTagsJson { get; set; }
    public string TicketStatus { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class ServiceTicket
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int GuestId { get; set; }
    public string? GuestName { get; set; }
    public string? PropertyName { get; set; }
    public string Department { get; set; } = "";
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class RepaReview
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public string SourcePlatform { get; set; } = "";
    public string ReviewerName { get; set; } = "";
    public byte Rating { get; set; }
    public string ReviewText { get; set; } = "";
    public string? AiDraftReply { get; set; }
    public string ApprovalStatus { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class AiApiKey
{
    public int Id { get; set; }
    public string ProviderName { get; set; } = "";
    public string KeyLabel { get; set; } = "";
    public string ApiKeyMasked { get; set; } = "";
    public string TaskType { get; set; } = "";
    public string ModelName { get; set; } = "";
    public long AllocatedTokens { get; set; }
    public long UsedTokens { get; set; }
    public int PriorityOrder { get; set; }
    public bool IsActive { get; set; }
    public string Status { get; set; } = "";
}

public class LlmUsageLog
{
    public long Id { get; set; }
    public string ProviderName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string TaskType { get; set; } = "";
    public string TaskName { get; set; } = "";
    public int TotalTokens { get; set; }
    public decimal EstimatedCostUsd { get; set; }
    public int LatencyMs { get; set; }
    public string Status { get; set; } = "";
    public string? PromptPreview { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserAccount
{
    public int Id { get; set; }
    public int? OrganizationId { get; set; }
    public string? OrganizationName { get; set; }
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public string? PreferredCurrency { get; set; }
    public string Status { get; set; } = "";
    public DateTime? LastLoginAt { get; set; }
}

public class AppUsageLog
{
    public long Id { get; set; }
    public string? UserName { get; set; }
    public string? UserRole { get; set; }
    public string PagePath { get; set; } = "";
    public string PageName { get; set; } = "";
    public string ActionType { get; set; } = "";
    public string? EntityType { get; set; }
    public string DeviceType { get; set; } = "";
    public string? Region { get; set; }
    public DateTime CreatedAt { get; set; }
}
