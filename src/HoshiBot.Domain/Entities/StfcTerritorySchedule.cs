namespace HoshiBot.Domain.Entities;

// When a territory-capture zone can be taken over, per region: the same zone opens at a different
// UTC time on EU, US and APAC servers, and sometimes on a different UTC weekday. No row means the
// schedule for that region isn't known.
//
// Synced from territory.lol by TerritoryServiceSyncService. Admins can edit a row by hand; the edit
// holds until the source publishes a new version.
public class StfcTerritorySchedule
{
    public int TerritoryId { get; set; }

    public StfcTerritory Territory { get; set; } = null!;

    public int RegionId { get; set; }

    public StfcRegion Region { get; set; } = null!;

    // Both UTC, so the weekday is the UTC day the takeover starts on.
    public DayOfWeek Weekday { get; set; }

    public TimeOnly CaptureTimeUtc { get; set; }

    public int DurationMinutes { get; set; }
}
