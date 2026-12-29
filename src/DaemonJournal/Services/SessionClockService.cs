// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Services;
public sealed class SessionClockService
{
public sealed record SessionInfo(
string Name,
DateTime OpensUtc,
DateTime ClosesUtc,
bool IsActive,
TimeSpan TimeUntilNextChange);
private sealed record SessionDefinition(
string Name,
TimeSpan Open,
TimeSpan Close);
private static readonly SessionDefinition[] Sess
{
new("Sydney", new TimeSpan(21, 0, 0), new Ti
0)),

new("Tokyo", new TimeSpan(0, 0, 0), new Time
0)),
new("London", new TimeSpan(7, 0, 0), new Tim
0)),
new("New York", new TimeSpan(12, 0, 0), new
0, 0))
};
public IReadOnlyList<SessionInfo> GetSessions(Da
= null)
{
DateTime now = (utcNow ??
DateTime.UtcNow).ToUniversalTime();
return Sessions.Select(session =>
{
DateTime todayOpen = now.Date + session.
DateTime todayClose = now.Date + session
if (session.Close <= session.Open)
todayClose = todayClose.AddDays(1);
DateTime yesterdayOpen = todayOpen.AddDa
DateTime yesterdayClose = todayClose.Add
bool active =
(now >= todayOpen && now < todayClos
(now >= yesterdayOpen && now < yeste
DateTime nextChange;
if (active)
{
nextChange = now < todayClose
? todayClose
: yesterdayClose;
}
else
{
nextChange = now < todayOpen
? todayOpen
: todayOpen.AddDays(1);
}
return new SessionInfo(
session.Name,
todayOpen,
todayClose,
active,
nextChange - now);
}).ToList();
}

public string GetActiveSessionNames(DateTime? ut
{
var active = GetSessions(utcNow)
.Where(s => s.IsActive)
.Select(s => s.Name)
.ToList();
return active.Count == 0
? "No major session active"
: string.Join(" + ", active);
}
}
