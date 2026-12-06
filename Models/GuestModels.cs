namespace dot_net.Models;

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
