using Dapper;
using dot_net.Data;
using dot_net.Models;

namespace dot_net.Services;

/// <summary>
/// Provides shared shell context, multi-currency conversion, and contextual help loading.
/// </summary>
public sealed class CrmContextService
{
    private readonly DbConnectionFactory _db;

    public CrmContextService(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<ShellContext> BuildShellContextAsync(string activeNav, string helpKey, string? displayCurrency, int? propertyId)
    {
        await using var conn = _db.CreateConnection();
        var currencies = (await conn.QueryAsync<CurrencyInfo>(
            "SELECT code, name, symbol, decimal_places, rate_to_usd FROM currencies ORDER BY code")).ToList();

        var properties = (await conn.QueryAsync<PropertyInfo>(@"
            SELECT p.id, p.organization_id, o.name AS organization_name, p.name, p.property_type,
                   p.city, p.state_region, p.country_code, p.timezone, p.default_currency, p.tax_rate,
                   p.pms_property_code, p.is_active
            FROM properties p
            JOIN organizations o ON o.id = p.organization_id
            ORDER BY p.organization_id, p.id")).ToList();

        var help = await conn.QueryFirstOrDefaultAsync<HelpText>(
            "SELECT id, section_key, section_title, help_summary, help_details, tips_json FROM help_texts WHERE section_key = @key LIMIT 1",
            new { key = helpKey });

        var alerts = await conn.ExecuteScalarAsync<int>(@"
            SELECT
                (SELECT COUNT(*) FROM service_tickets WHERE status <> 'RESOLVED') +
                (SELECT COUNT(*) FROM conversations WHERE status = 'HUMAN_HANDOVER') +
                (SELECT COUNT(*) FROM repa_reviews WHERE approval_status = 'PENDING_APPROVAL') +
                (SELECT COUNT(*) FROM guest_merge_queue WHERE status = 'PENDING')");

        var validCurrency = currencies.Any(c => c.Code.Equals(displayCurrency, StringComparison.OrdinalIgnoreCase))
            ? displayCurrency!.ToUpperInvariant()
            : "USD";

        return new ShellContext
        {
            DisplayCurrency = validCurrency,
            SelectedPropertyId = propertyId,
            Currencies = currencies,
            Properties = properties,
            Help = help,
            ActiveNav = activeNav,
            PendingAlertsCount = alerts
        };
    }

    public static string FormatFromUsd(decimal amountUsd, string targetCurrency, IReadOnlyList<CurrencyInfo> currencies)
    {
        var cur = currencies.FirstOrDefault(c => c.Code == targetCurrency)
                  ?? new CurrencyInfo { Code = "USD", Symbol = "$", DecimalPlaces = 2, RateToUsd = 1m };
        var converted = amountUsd * cur.RateToUsd;
        var decimals = cur.Code is "INR" ? 0 : cur.DecimalPlaces;
        return $"{cur.Symbol}{converted.ToString($"N{decimals}")}";
    }

    public static string FormatConverted(decimal amount, string sourceCurrency, string targetCurrency, IReadOnlyList<CurrencyInfo> currencies)
    {
        var src = currencies.FirstOrDefault(c => c.Code == sourceCurrency)
                  ?? new CurrencyInfo { Code = "USD", RateToUsd = 1m };
        var usd = src.RateToUsd == 0 ? amount : amount / src.RateToUsd;
        return FormatFromUsd(usd, targetCurrency, currencies);
    }
}
