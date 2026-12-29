// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using System.Windows;
using System.Windows.Media;
namespace DaemonJournal.Core;
public static class ThemeManager
{
public static Color PageBackground =>
Color.FromRgb(244, 247, 252);
public static Color CardBackground =>
Colors.White;
public static Color PrimaryBlue =>
Color.FromRgb(26, 92, 255);
public static Color PrimaryText =>
Color.FromRgb(11, 26, 51);
public static Color SecondaryText =>
Color.FromRgb(91, 107, 134);
public static Color MutedText =>
Color.FromRgb(138, 151, 173);
public static Color BorderColor =>
Color.FromRgb(227, 233, 243);
public static Color ProfitColor =>
Color.FromRgb(18, 183, 106);
public static Color LossColor =>
Color.FromRgb(240, 68, 56);
public static Brush CreateBrush(Color color)
{
return new SolidColorBrush(color);
}
public static Brush ProfitBrush =>
CreateBrush(ProfitColor);
public static Brush LossBrush =>
CreateBrush(LossColor);
public static Brush PrimaryBrush =>
CreateBrush(PrimaryBlue);
}
