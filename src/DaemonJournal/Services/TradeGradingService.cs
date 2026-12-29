// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Services;
public sealed class TradeGradingService
{
public sealed record IctChecklist(
bool HigherTimeframeBias,
bool LiquiditySweep,
bool ChangeOfCharacter,
bool FairValueGap,
bool Killzone);
public sealed record GradeResult(
int CompletedItems,
int TotalItems,
decimal ScorePercent,
string Grade,
string Description);

public GradeResult Grade(IctChecklist checklist)
{
int completed = new[]
{
checklist.HigherTimeframeBias,
checklist.LiquiditySweep,
checklist.ChangeOfCharacter,
checklist.FairValueGap,
checklist.Killzone
}.Count(x => x);
const int total = 5;
decimal score = completed / (decimal)total *
string grade = score switch
{
100m => "A+",
>= 80m => "A",
>= 60m => "B",
>= 40m => "C",
_ => "D"
};
string description = grade switch
{
"A+" => "All ICT conditions confirmed.",
"A" => "Strong setup with one condition
"B" => "Moderate setup. Review missing c
"C" => "Weak setup. Several conditions a
_ => "Low-quality setup. Consider avoidi
};
return new GradeResult(
completed,
total,
score,
grade,
description);
}
}
