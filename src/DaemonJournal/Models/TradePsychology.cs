// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class TradePsychology
{
public int Id { get; set; }

public int TradeId { get; set; }
public int Mood { get; set; } = 3;
public int Confidence { get; set; } = 3;
public int Sleep { get; set; } = 3;
public int Stress { get; set; } = 3;
public string EmotionalNotes { get; set; } =
string.Empty;
public decimal AverageWellbeingScore =>
(Mood + Confidence + Sleep + (6 - Stress)) /
public bool IsValid =>
Mood is >= 1 and <= 5 &&
Confidence is >= 1 and <= 5 &&
Sleep is >= 1 and <= 5 &&
Stress is >= 1 and <= 5;
}
