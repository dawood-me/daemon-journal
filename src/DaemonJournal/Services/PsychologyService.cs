// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Services;
public sealed class PsychologyService
{
public sealed record PsychologyInput(
int Mood,
int Confidence,
int Sleep,
int Stress);
public sealed record PsychologyResult(
decimal Score,
string Rating,
string Advice);
public PsychologyResult Calculate(PsychologyInpu
{
Validate(input.Mood, nameof(input.Mood));
Validate(input.Confidence, nameof(input.Conf
Validate(input.Sleep, nameof(input.Sleep));
Validate(input.Stress, nameof(input.Stress))
decimal score =
(input.Mood +
input.Confidence +
input.Sleep +
(6 - input.Stress)) / 4m;
string rating;
string advice;
if (score >= 4.5m)
{
rating = "Excellent";
advice = "Your recorded conditions look

Follow your trading plan.";
}
else if (score >= 3.5m)
{
rating = "Good";
advice = "Stay disciplined and avoid imp
entries.";
}
else if (score >= 2.5m)
{
rating = "Moderate";
advice = "Review your focus and risk bef
trade.";
}
else
{
rating = "Poor";
advice = "Consider stepping away instead
trade.";
}
return new PsychologyResult(
Math.Round(score, 2),
rating,
advice);
}
private static void Validate(int value, string f
{
if (value < 1 || value > 5)
throw new ArgumentOutOfRangeException(
field,
"Value must be between 1 and 5.");
}
}
