namespace dot_net.Models;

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
