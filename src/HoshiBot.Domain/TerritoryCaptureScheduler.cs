using HoshiBot.Domain.Entities;

namespace HoshiBot.Domain;

// Pure capture-window computation for Territory Capture zones — no Discord/EF refs, same
// spirit as DurationParser. Tier/duration is a small fixed lookup (not per-zone data);
// Schedules are per zone AND region; a zone without one for the region is "unknown".
public static class TerritoryCaptureScheduler
{
    // The TC week starts Friday (Scopely's current cadence — there is no longer a capture-free
    // day). Every consumer derives its week boundary from this one constant, so the weekly digest,
    // daily digest, role-sync and capture reminders all agree on which week a zone falls in.
    public const DayOfWeek TcWeekStartWeekday = DayOfWeek.Friday;

    // The weekly digest posts the day before the week begins (Thursday, for a Friday anchor).
    public static readonly DayOfWeek WeeklyDigestWeekday = (DayOfWeek)(((int)TcWeekStartWeekday + 6) % 7);

    // Digest-due predicates for the half-hourly sweep. They take the alliance-local instant (the caller
    // converts UtcNow into GuildAlliance.TimeZoneId, DST-aware) and the configured local fire time.
    // "Due" is true for every tick at/after the time on the right local day; the digest's own
    // per-day/week dedup makes it fire exactly once and gives automatic catch-up after downtime.
    public static bool IsWeeklyDigestDue(DateTimeOffset nowInZone, TimeOnly weeklyLocalTime) =>
        nowInZone.DayOfWeek == WeeklyDigestWeekday && TimeOnly.FromDateTime(nowInZone.DateTime) >= weeklyLocalTime;

    public static bool IsDailyDigestDue(DateTimeOffset nowInZone, TimeOnly dailyLocalTime) =>
        TimeOnly.FromDateTime(nowInZone.DateTime) >= dailyLocalTime;

    // The anchor weekday (see TcWeekStartWeekday) that starts the TC week containing the given
    // instant (UTC calendar days — Zurich-local precision is explicitly out of scope).
    public static DateOnly GetWeekStart(DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var offset = ((int)today.DayOfWeek - (int)TcWeekStartWeekday + 7) % 7;
        return today.AddDays(-offset);
    }

    // The start of the *upcoming* TC week: the anchor weekday on or after today. The weekly digest
    // posts the day before the week begins (Thursday, for a Friday anchor) and previews the week that
    // is about to start — so on a Thursday this returns tomorrow (Fri), and a same-day Friday
    // misfire-replay returns today (Fri), never skipping or repeating a week. Contrast GetWeekStart,
    // which snaps *back* to the current week's anchor.
    public static DateOnly GetUpcomingWeekStart(DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var offset = ((int)TcWeekStartWeekday - (int)today.DayOfWeek + 7) % 7;
        return today.AddDays(offset);
    }

    public static (DateTimeOffset Start, DateTimeOffset End)? GetCaptureWindow(StfcTerritorySchedule? schedule, DateOnly weekStart)
    {
        if (schedule is null)
            return null;

        var dayOffset = ((int)schedule.Weekday - (int)TcWeekStartWeekday + 7) % 7;
        var captureDate = weekStart.AddDays(dayOffset);
        var start = new DateTimeOffset(captureDate, schedule.CaptureTimeUtc, TimeSpan.Zero);

        return (start, start.AddMinutes(schedule.DurationMinutes));
    }
}
