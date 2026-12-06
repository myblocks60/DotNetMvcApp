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
