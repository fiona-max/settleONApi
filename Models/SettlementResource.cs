namespace SettleON.Api.Models;

public class SettlementResource
{
    public int Id { get; set; }

    public string TitleEn { get; set; } = string.Empty;
    public string TitleFr { get; set; } = string.Empty;

    public string SummaryEn { get; set; } = string.Empty;
    public string SummaryFr { get; set; } = string.Empty;

    public ResourceCategory Category { get; set; }
    public string City { get; set; } = "Ottawa";
    public string OfficialUrl { get; set; } = string.Empty;

    // Eligibility criteria
    public List<ImmigrationStatus> EligibleStatuses { get; set; } = [];
    public int? MaxMonthsSinceArrival { get; set; }
    public bool RequiresChildren { get; set; }

    public DateOnly LastVerified { get; set; }
}