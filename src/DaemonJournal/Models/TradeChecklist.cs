// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Models;
public sealed class TradeChecklist
{
public int Id { get; set; }
public int TradeId { get; set; }
public bool HtfBias { get; set; }
public bool LiquiditySweep { get; set; }
public bool Choch { get; set; }
public bool Fvg { get; set; }
public bool Killzone { get; set; }
public int ChecklistScore =>
(HtfBias ? 1 : 0) +
(LiquiditySweep ? 1 : 0) +
(Choch ? 1 : 0) +
(Fvg ? 1 : 0) +
(Killzone ? 1 : 0);
public decimal CompletionPercentage =>
ChecklistScore / 5m * 100m;
public bool IsComplete =>
ChecklistScore == 5;
}
