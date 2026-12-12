using SettleON.Api.Models;

namespace SettleON.Api.DTOs;

public record EligibilityQueryDto(
    ImmigrationStatus Status,
    string City = "Ottawa",
    int MonthsSinceArrival = 0,
    bool HasChildren = false,
    ResourceCategory? Category = null,
    string Language = "en"
);

public record MatchedResourceDto(
    int Id,
    string Title,
    string Summary,
    string Category,
    string City,
    string OfficialUrl,
    string EligibilityNote,
    DateOnly LastVerified
);