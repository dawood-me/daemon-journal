using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;

namespace DaemonJournal;

public class MainWindow : Window, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<CheckBox, int, int> _003C_003E9__0_13;

		public static Func<CheckBox, bool> _003C_003E9__0_16;

		public static Func<CheckBox, bool> _003C_003E9__0_17;

		public static Func<TradeRecord, bool> _003C_003E9__3_0;

		public static Func<TradeRecord, double> _003C_003E9__3_1;

		public static Func<TradeRecord, double> _003C_003E9__4_0;

		public static Func<TradeRecord, DateTime?> _003C_003E9__4_1;

		public static Func<TradeRecord, double> _003C_003E9__4_3;

		public static Func<int, string> _003C_003E9__16_8;

		public static Func<TradeRecord, double> _003C_003E9__16_4;

		public static Func<TradeRecord, bool> _003C_003E9__16_5;

		public static Func<string, string> _003C_003E9__45_0;

		public static Func<TradeRecord, double> _003C_003E9__58_1;

		public static Func<TradeRecord, bool> _003C_003E9__58_2;

		public static Func<TradeRecord, bool> _003C_003E9__58_3;

		public static Func<TradeRecord, double> _003C_003E9__58_4;

		public static Func<TradeRecord, bool> _003C_003E9__58_5;

		public static Func<TradeRecord, double> _003C_003E9__58_6;

		public static Func<TradeRecord, bool> _003C_003E9__58_8;

		public static Func<TradeRecord, bool> _003C_003E9__58_9;

		public static Func<TradeRecord, bool> _003C_003E9__58_10;

		public static Func<TradeRecord, DateTime> _003C_003E9__60_4;

		public static Func<TradeRecord, DateTime> _003C_003E9__61_0;

		public static Func<TradeRecord, double> _003C_003E9__61_1;

		public static Func<TradeRecord, double> _003C_003E9__61_3;

		public static Func<TradeRecord, double> _003C_003E9__61_4;

		public static Func<TradeRecord, bool> _003C_003E9__63_0;

		public static Func<TradeRecord, bool> _003C_003E9__63_1;

		public static Func<TradeRecord, double> _003C_003E9__63_2;

		public static Func<TradeRecord, bool> _003C_003E9__65_9;

		public static Func<TradeRecord, bool> _003C_003E9__65_10;

		public static Func<TradeRecord, bool> _003C_003E9__65_11;

		public static Func<string, int, CheckBox> _003C_003E9__70_2;

		public static Func<CheckBox, bool> _003C_003E9__70_5;

		public static Func<CheckBox, bool> _003C_003E9__70_7;

		public static Func<CheckBox, int, int> _003C_003E9__70_8;

		public static Func<TradeRecord, string> _003C_003E9__77_1;

		public static Func<TradeRecord, bool> _003C_003E9__77_14;

		public static Func<IGrouping<string, TradeRecord>, (string, double)> _003C_003E9__77_2;

		public static Func<TradeRecord, string> _003C_003E9__77_3;

		public static Func<TradeRecord, bool> _003C_003E9__77_15;

		public static Func<IGrouping<string, TradeRecord>, (string Key, double)> _003C_003E9__77_4;

		public static Func<TradeRecord, bool> _003C_003E9__77_17;

		public static Func<(string, string, double), (string, double)> _003C_003E9__77_6;

		public static Func<TradeRecord, bool> _003C_003E9__77_7;

		public static Func<TradeRecord, string> _003C_003E9__77_8;

		public static Func<TradeRecord, double> _003C_003E9__77_18;

		public static Func<TradeRecord, bool> _003C_003E9__77_10;

		public static Func<TradeRecord, IEnumerable<string>> _003C_003E9__77_11;

		public static Func<string, string> _003C_003E9__77_12;

		public static Func<TradeRecord, double> _003C_003E9__77_20;

		public static Func<TradeRecord, double> _003C_003E9__81_3;

		public static Func<TradeRecord, double> _003C_003E9__81_4;

		public static Func<TradeRecord, double> _003C_003E9__81_5;

		public static Func<TradeRecord, double> _003C_003E9__81_6;

		public static Func<Border, bool> _003C_003E9__85_0;

		public static Func<TradeRecord, bool> _003C_003E9__86_2;

		public static Func<TradeRecord, double> _003C_003E9__86_3;

		public static RoutedEventHandler _003C_003E9__87_1;

		public static Func<TradeRecord, bool> _003C_003E9__88_1;

		public static Func<TradeRecord, double> _003C_003E9__88_2;

		public static Func<TradeRecord, bool> _003C_003E9__88_3;

		public static Func<TradeRecord, bool> _003C_003E9__88_6;

		public static Func<TradeRecord, double> _003C_003E9__90_3;

		public static Func<EconomicRelease, bool> _003C_003E9__92_1;

		public static Func<TradeRecord, DateTime> _003C_003E9__93_1;

		public static Func<TradeRecord, double> _003C_003E9__93_3;

		public static Func<TradeRecord, bool> _003C_003E9__93_4;

		public static Func<TradeRecord, double> _003C_003E9__93_5;

		public static Func<TradeRecord, bool> _003C_003E9__93_6;

		public static Func<TradeRecord, string> _003C_003E9__93_7;

		internal int _003CPlannerOrCalculator_003Eb__0_13(CheckBox b, int i)
		{
			if (((ToggleButton)b).IsChecked != true)
			{
				return 0;
			}
			return 1 << i;
		}

		internal bool _003CPlannerOrCalculator_003Eb__0_16(CheckBox x)
		{
			return ((ToggleButton)x).IsChecked == true;
		}

		internal bool _003CPlannerOrCalculator_003Eb__0_17(CheckBox x)
		{
			return ((ToggleButton)x).IsChecked == true;
		}

		internal bool _003CAvgR_003Eb__3_0(TradeRecord t)
		{
			return t.Stop != t.Entry;
		}

		internal double _003CAvgR_003Eb__3_1(TradeRecord t)
		{
			return t.Pnl / Math.Max(1.0, Math.Abs(t.Entry - t.Stop) * t.Lots * 100.0);
		}

		internal double _003CMaxDd_003Eb__4_0(TradeRecord x)
		{
			return x.Pnl;
		}

		internal DateTime? _003CMaxDd_003Eb__4_1(TradeRecord x)
		{
			return x.Closed;
		}

		internal double _003CMaxDd_003Eb__4_3(TradeRecord y)
		{
			return y.Pnl;
		}

		internal string _003CReportsPage_003Eb__16_8(int i)
		{
			return DateTime.Today.AddMonths(-i).ToString("MMMM yyyy");
		}

		internal double _003CReportsPage_003Eb__16_4(TradeRecord x)
		{
			return x.Pnl;
		}

		internal bool _003CReportsPage_003Eb__16_5(TradeRecord x)
		{
			return x.Pnl > 0.0;
		}

		internal string _003C_002Ector_003Eb__45_0(string n)
		{
			return n + " account";
		}

		internal double _003CDashboardPage_003Eb__58_1(TradeRecord x)
		{
			return x.Pnl;
		}

		internal bool _003CDashboardPage_003Eb__58_2(TradeRecord x)
		{
			return x.Pnl > 0.0;
		}

		internal bool _003CDashboardPage_003Eb__58_3(TradeRecord x)
		{
			return x.Pnl < 0.0;
		}

		internal double _003CDashboardPage_003Eb__58_4(TradeRecord x)
		{
			return Math.Abs(x.Pnl);
		}

		internal bool _003CDashboardPage_003Eb__58_5(TradeRecord x)
		{
			return x.Pnl > 0.0;
		}

		internal double _003CDashboardPage_003Eb__58_6(TradeRecord x)
		{
			return x.Pnl;
		}

		internal bool _003CDashboardPage_003Eb__58_8(TradeRecord x)
		{
			return x.Pnl > 0.0;
		}

		internal bool _003CDashboardPage_003Eb__58_9(TradeRecord x)
		{
			return x.Pnl < 0.0;
		}

		internal bool _003CDashboardPage_003Eb__58_10(TradeRecord x)
		{
			return x.Pnl == 0.0;
		}

		internal DateTime _003CEquityChart_003Eb__60_4(TradeRecord t)
		{
			return t.Closed ?? t.Opened;
		}

		internal DateTime _003CDrawCurve_003Eb__61_0(TradeRecord x)
		{
			return x.Closed ?? x.Opened;
		}

		internal double _003CDrawCurve_003Eb__61_1(TradeRecord x)
		{
			return x.Pnl;
		}

		internal double _003CDrawCurve_003Eb__61_3(TradeRecord x)
		{
			return x.Pnl;
		}

		internal double _003CDrawCurve_003Eb__61_4(TradeRecord x)
		{
			return Math.Abs(x.Pnl);
		}

		internal bool _003CTodayCard_003Eb__63_0(TradeRecord t)
		{
			return t.Closed?.Date == DateTime.Today;
		}

		internal bool _003CTodayCard_003Eb__63_1(TradeRecord x)
		{
			return x.Pnl < 0.0;
		}

		internal double _003CTodayCard_003Eb__63_2(TradeRecord x)
		{
			return Math.Abs(x.Pnl);
		}

		internal bool _003CTradesPage_003Eb__65_9(TradeRecord x)
		{
			return x.Opened.Date == DateTime.Today;
		}

		internal bool _003CTradesPage_003Eb__65_10(TradeRecord x)
		{
			return x.Opened >= DateTime.Today.AddDays(-7.0);
		}

		internal bool _003CTradesPage_003Eb__65_11(TradeRecord x)
		{
			return x.Opened >= DateTime.Today.AddDays(-30.0);
		}

		internal CheckBox _003CLegacyPlannerOrCalculator_003Eb__70_2(string n, int i)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			return new CheckBox
			{
				Content = n,
				IsChecked = (i < 4),
				Margin = new Thickness(0.0, 0.0, 22.0, 0.0),
				FontSize = 13.0,
				VerticalContentAlignment = (VerticalAlignment)1
			};
		}

		internal bool _003CLegacyPlannerOrCalculator_003Eb__70_5(CheckBox x)
		{
			return ((ToggleButton)x).IsChecked == true;
		}

		internal bool _003CLegacyPlannerOrCalculator_003Eb__70_7(CheckBox x)
		{
			return ((ToggleButton)x).IsChecked == true;
		}

		internal int _003CLegacyPlannerOrCalculator_003Eb__70_8(CheckBox b, int i)
		{
			if (((ToggleButton)b).IsChecked != true)
			{
				return 0;
			}
			return 1 << i;
		}

		internal string _003CAnalyticsPage_003Eb__77_1(TradeRecord x)
		{
			return x.Strategy;
		}

		internal (string, double) _003CAnalyticsPage_003Eb__77_2(IGrouping<string, TradeRecord> g)
		{
			return (string.IsNullOrWhiteSpace(g.Key) ? "Untagged" : g.Key, (double)g.Count((TradeRecord x) => x.Pnl > 0.0) * 100.0 / (double)Math.Max(1, g.Count()));
		}

		internal bool _003CAnalyticsPage_003Eb__77_14(TradeRecord x)
		{
			return x.Pnl > 0.0;
		}

		internal string _003CAnalyticsPage_003Eb__77_3(TradeRecord x)
		{
			return x.Session;
		}

		internal (string Key, double) _003CAnalyticsPage_003Eb__77_4(IGrouping<string, TradeRecord> g)
		{
			return (Key: g.Key, (double)g.Count((TradeRecord x) => x.Pnl > 0.0) * 100.0 / (double)Math.Max(1, g.Count()));
		}

		internal bool _003CAnalyticsPage_003Eb__77_15(TradeRecord x)
		{
			return x.Pnl > 0.0;
		}

		internal bool _003CAnalyticsPage_003Eb__77_17(TradeRecord z)
		{
			return z.Pnl > 0.0;
		}

		internal (string, double) _003CAnalyticsPage_003Eb__77_6((string, string, double) x)
		{
			return (x.Item1, x.Item3);
		}

		internal bool _003CAnalyticsPage_003Eb__77_7(TradeRecord x)
		{
			return !string.IsNullOrWhiteSpace(x.Emotion);
		}

		internal string _003CAnalyticsPage_003Eb__77_8(TradeRecord x)
		{
			return x.Emotion;
		}

		internal double _003CAnalyticsPage_003Eb__77_18(TradeRecord x)
		{
			return x.Pnl;
		}

		internal bool _003CAnalyticsPage_003Eb__77_10(TradeRecord x)
		{
			return !string.IsNullOrWhiteSpace(x.Mistakes);
		}

		internal IEnumerable<string> _003CAnalyticsPage_003Eb__77_11(TradeRecord x)
		{
			return x.Mistakes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		}

		internal string _003CAnalyticsPage_003Eb__77_12(string x)
		{
			return x;
		}

		internal double _003CAnalyticsPage_003Eb__77_20(TradeRecord x)
		{
			return x.Pnl;
		}

		internal double _003CCalendarPage_003Eb__81_3(TradeRecord x)
		{
			return x.Pnl;
		}

		internal double _003CCalendarPage_003Eb__81_4(TradeRecord x)
		{
			return x.Pnl;
		}

		internal double _003CCalendarPage_003Eb__81_5(TradeRecord x)
		{
			return x.Pnl;
		}

		internal double _003CCalendarPage_003Eb__81_6(TradeRecord x)
		{
			return x.Pnl;
		}

		internal bool _003CShowStrategy_003Eb__85_0(Border x)
		{
			return Grid.GetColumn((UIElement)(object)x) == 1;
		}

		internal bool _003CPopulateStrategyDetail_003Eb__86_2(TradeRecord x)
		{
			return x.Pnl > 0.0;
		}

		internal double _003CPopulateStrategyDetail_003Eb__86_3(TradeRecord x)
		{
			return x.Pnl;
		}

		internal void _003CLegacyWatchlistPage_003Eb__87_1(object _, RoutedEventArgs _)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			MessageBox.Show("Price alert thresholds can be saved once a live price source is connected.", "Price alerts");
		}

		internal bool _003CRiskPage_003Eb__88_1(TradeRecord x)
		{
			return x.Pnl < 0.0;
		}

		internal double _003CRiskPage_003Eb__88_2(TradeRecord x)
		{
			return Math.Abs(x.Pnl);
		}

		internal bool _003CRiskPage_003Eb__88_3(TradeRecord x)
		{
			return x.Pnl < 0.0;
		}

		internal bool _003CRiskPage_003Eb__88_6(TradeRecord x)
		{
			return x.Pnl < 0.0;
		}

		internal double _003CAccountsPage_003Eb__90_3(TradeRecord x)
		{
			return x.Pnl;
		}

		internal bool _003CLoadEconomicCalendar_003Eb__92_1(EconomicRelease x)
		{
			return x.Time >= DateTimeOffset.UtcNow.AddHours(-1.0);
		}

		internal DateTime _003CPrintReport_003Eb__93_1(TradeRecord t)
		{
			return t.Closed ?? t.Opened;
		}

		internal double _003CPrintReport_003Eb__93_3(TradeRecord t)
		{
			return t.Pnl;
		}

		internal bool _003CPrintReport_003Eb__93_4(TradeRecord t)
		{
			return t.Pnl > 0.0;
		}

		internal double _003CPrintReport_003Eb__93_5(TradeRecord t)
		{
			return t.Pnl;
		}

		internal bool _003CPrintReport_003Eb__93_6(TradeRecord t)
		{
			return !string.IsNullOrWhiteSpace(t.Mistakes);
		}

		internal string _003CPrintReport_003Eb__93_7(TradeRecord t)
		{
			return t.Mistakes;
		}
	}

	private static readonly string[] Pages = new string[13]
	{
		"Dashboard", "Trades", "Trade Planner", "Calculator", "Analytics", "Calendar", "Strategies", "Watchlist", "Risk & Prop", "Accounts",
		"Market", "Reports", "Settings"
	};

	private static readonly string[] Icons = new string[13]
	{
		"▦", "↗", "▣", "▤", "▥", "▦", "♘", "☆", "⛨", "▱",
		"⌁", "▤", "⚙"
	};

	private readonly Dictionary<string, Button> navButtons = new Dictionary<string, Button>();

	private string active = "Dashboard";

	private string tradeFilter = "Closed";

	private readonly DispatcherTimer sessionTimer = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(30.0)
	};

	private readonly DispatcherTimer quoteTimer = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(10.0)
	};

	private readonly DispatcherTimer tickerTimer = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(60.0)
	};

	private double tickerOffset;

	private readonly Dictionary<string, (TextBlock Price, TextBlock Change)> quoteLabels = new Dictionary<string, (TextBlock, TextBlock)>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, TextBlock> watchValues = new Dictionary<string, TextBlock>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<long> triggeredAlerts = new HashSet<long>();

	private readonly List<string> notices = new List<string>();

	internal ComboBox AccountSelector;

	internal TextBlock AccountBalance;

	internal StackPanel Navigation;

	internal Button SettingsNav;

	internal TextBlock PageHeading;

	internal TextBlock SessionLabel;

	internal Button UsdButton;

	internal Button PkrButton;

	internal ScrollViewer TickerScroll;

	internal StackPanel Ticker;

	internal ScrollViewer ContentScroll;

	internal Grid PageContent;

	private bool _contentLoaded;

	private string CurrentAccount => (((Selector)AccountSelector).SelectedItem?.ToString() ?? "Live account").Replace(" account", "");

	private UIElement PlannerOrCalculator(bool planner)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_0219: Expected O, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		//IL_025b: Expected O, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected O, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected O, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Expected O, but got Unknown
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected O, but got Unknown
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Expected O, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Expected O, but got Unknown
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Expected O, but got Unknown
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Expected O, but got Unknown
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Expected O, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Expected O, but got Unknown
		//IL_0601: Expected O, but got Unknown
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Expected O, but got Unknown
		//IL_062c: Expected O, but got Unknown
		StackPanel val = new StackPanel();
		StackPanel tabs = new StackPanel
		{
			Orientation = (Orientation)0,
			Margin = new Thickness(0.0, 0.0, 0.0, 16.0)
		};
		if (!planner)
		{
			((Panel)val).Children.Add((UIElement)(object)tabs);
		}
		Grid val2 = new Grid();
		val2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		val2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		((Panel)val).Children.Add((UIElement)(object)val2);
		Border val3 = Card(planner ? "Plan inputs" : "Inputs");
		((FrameworkElement)val3).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		((Panel)val2).Children.Add((UIElement)(object)val3);
		Border val4 = Card(planner ? "Plan summary" : "Results");
		Grid.SetColumn((UIElement)(object)val4, 1);
		((Panel)val2).Children.Add((UIElement)(object)val4);
		StackPanel form = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		Body(val3, (UIElement)(object)form);
		StackPanel val5 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		Body(val4, (UIElement)(object)val5);
		TextBlock heroLabel = new TextBlock
		{
			FontSize = 14.0,
			HorizontalAlignment = (HorizontalAlignment)1,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		};
		TextBlock hero = new TextBlock
		{
			FontSize = 42.0,
			FontWeight = FontWeights.Bold,
			HorizontalAlignment = (HorizontalAlignment)1,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush")
		};
		StackPanel val6 = new StackPanel();
		((Panel)val6).Children.Add((UIElement)(object)heroLabel);
		((Panel)val6).Children.Add((UIElement)(object)hero);
		((Panel)val5).Children.Add((UIElement)new Border
		{
			Background = (Brush)new SolidColorBrush(Color.FromRgb((byte)234, (byte)241, byte.MaxValue)),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(12.0, 14.0, 12.0, 14.0),
			Child = (UIElement)(object)val6
		});
		StackPanel rows = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		((Panel)val5).Children.Add((UIElement)(object)rows);
		Dictionary<string, FrameworkElement> fields = new Dictionary<string, FrameworkElement>();
		string mode = "Lot Size";
		if (planner)
		{
			Build();
		}
		else
		{
			SelectMode("Lot Size");
		}
		List<CheckBox> checklistBoxes = new List<CheckBox>();
		Button val7 = new Button
		{
			Content = (planner ? "Save as Planned" : "Add to Trade Planner"),
			Style = (Style)((FrameworkElement)this).FindResource((object)"PrimaryButton"),
			HorizontalAlignment = (HorizontalAlignment)3,
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		((ButtonBase)val7).Click += (RoutedEventHandler)delegate
		{
			TradeRecord tradeRecord = new TradeRecord
			{
				Symbol = Symbol(),
				Direction = ChoiceValue("Direction", "Buy"),
				Account = ChoiceValue("Account", CurrentAccount),
				Strategy = ChoiceValue("Strategy", "London Sweep"),
				Entry = Number("Entry price"),
				Stop = Number("Stop loss"),
				Target = Number("Take profit"),
				RiskPercent = Number("Risk %", 1.0),
				Lots = Number("Lot size", 0.01),
				State = "Planned",
				Checklist = checklistBoxes.Select((CheckBox b, int i) => (((ToggleButton)b).IsChecked == true) ? (1 << i) : 0).Sum()
			};
			if (planner)
			{
				double num2 = JournalStore.Spec(tradeRecord.Symbol, "contract", tradeRecord.Symbol.Contains("XAU") ? 100 : 100000);
				double num3 = Math.Abs(tradeRecord.Entry - tradeRecord.Stop);
				tradeRecord.Lots = ((num3 * num2 > 0.0) ? (Math.Floor(Number("Account balance") * tradeRecord.RiskPercent / 100.0 / (num3 * num2) * 100.0 + 1E-08) / 100.0) : 0.0);
				TradeEditorWindow tradeEditorWindow = new TradeEditorWindow(tradeRecord);
				((Window)tradeEditorWindow).Owner = (Window)(object)this;
				if (((Window)tradeEditorWindow).ShowDialog() == true)
				{
					ShowPage("Trades");
				}
			}
			else
			{
				TradeEditorWindow tradeEditorWindow2 = new TradeEditorWindow(tradeRecord);
				((Window)tradeEditorWindow2).Owner = (Window)(object)this;
				if (((Window)tradeEditorWindow2).ShowDialog() == true)
				{
					ShowPage("Trades");
				}
			}
		};
		((Panel)val5).Children.Add((UIElement)(object)val7);
		if (planner)
		{
			Border val8 = Card("Setup checklist");
			((FrameworkElement)val8).Margin = new Thickness(0.0, 16.0, 0.0, 0.0);
			((Panel)val).Children.Add((UIElement)(object)val8);
			WrapPanel val9 = new WrapPanel
			{
				Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
			};
			TextBlock grade = new TextBlock
			{
				FontWeight = FontWeights.Bold,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"ProfitBrush"),
				Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
			};
			StackPanel val10 = new StackPanel();
			((Panel)val10).Children.Add((UIElement)(object)val9);
			((Panel)val10).Children.Add((UIElement)(object)grade);
			List<CheckBox> list = checklistBoxes;
			string[] array = new string[5] { "HTF bias aligned", "Liquidity swept", "CHoCH confirmed", "FVG at entry", "Inside killzone" };
			RoutedEventHandler val12 = default(RoutedEventHandler);
			RoutedEventHandler val15 = default(RoutedEventHandler);
			foreach (string content in array)
			{
				CheckBox val11 = new CheckBox
				{
					Content = content,
					Margin = new Thickness(0.0, 0.0, 18.0, 6.0)
				};
				list.Add(val11);
				((Panel)val9).Children.Add((UIElement)(object)val11);
				RoutedEventHandler obj = val12;
				if (obj == null)
				{
					RoutedEventHandler val13 = delegate
					{
						grade.Text = "Setup grade  " + Grade(list.Count((CheckBox x) => ((ToggleButton)x).IsChecked == true));
					};
					RoutedEventHandler val14 = val13;
					val12 = val13;
					obj = val14;
				}
				((ToggleButton)val11).Checked += obj;
				RoutedEventHandler obj2 = val15;
				if (obj2 == null)
				{
					RoutedEventHandler val16 = delegate
					{
						grade.Text = "Setup grade  " + Grade(list.Count((CheckBox x) => ((ToggleButton)x).IsChecked == true));
					};
					RoutedEventHandler val14 = val16;
					val15 = val16;
					obj2 = val14;
				}
				((ToggleButton)val11).Unchecked += obj2;
			}
			grade.Text = "Setup grade  C";
			Body(val8, (UIElement)(object)val10);
		}
		return (UIElement)(object)val;
		void AddRow(string name, FrameworkElement control)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected O, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected O, but got Unknown
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected O, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Expected O, but got Unknown
			Grid val17 = new Grid
			{
				Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
			};
			val17.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(0.95, (GridUnitType)2)
			});
			val17.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.25, (GridUnitType)2)
			});
			((Panel)val17).Children.Add((UIElement)new TextBlock
			{
				Text = name,
				FontSize = 14.0,
				VerticalAlignment = (VerticalAlignment)1
			});
			Grid.SetColumn((UIElement)(object)control, 1);
			((Panel)val17).Children.Add((UIElement)(object)control);
			((Panel)form).Children.Add((UIElement)(object)val17);
			fields[name] = control;
			TextBox val18 = (TextBox)(object)((control is TextBox) ? control : null);
			if (val18 != null)
			{
				((TextBoxBase)val18).TextChanged += (TextChangedEventHandler)delegate
				{
					Calculate();
				};
			}
			ComboBox val19 = (ComboBox)(object)((control is ComboBox) ? control : null);
			if (val19 != null)
			{
				((Selector)val19).SelectionChanged += (SelectionChangedEventHandler)delegate
				{
					Calculate();
				};
			}
		}
		void Build()
		{
			fields.Clear();
			((Panel)form).Children.Clear();
			TextField("Symbol", "XAUUSD");
			Choice("Direction", new string[2] { "Buy", "Sell" }, "Buy");
			if (planner)
			{
				Choice("Account", JournalStore.Names("accounts", "name"), CurrentAccount);
				Choice("Strategy", JournalStore.Names("strategies", "name"), "London Sweep");
			}
			TextField("Entry price", "5012.40");
			TextField("Stop loss", "5008.40");
			TextField("Take profit", "5022.40");
			TextField("Risk %", "1.0");
			TextField("Account balance", JournalStore.Equity(CurrentAccount).ToString("0.00", CultureInfo.InvariantCulture));
			if (!planner)
			{
				TextField("Lot size", "0.31");
				TextField("Leverage (1:x)", "100");
			}
			Calculate();
		}
		void Calculate()
		{
			if (fields.ContainsKey("Entry price"))
			{
				string text = Symbol();
				double num2 = JournalStore.Spec(text, "contract", text.Contains("XAU") ? 100 : 100000);
				double num3 = JournalStore.Spec(text, "pip", text.Contains("XAU") ? 0.1 : (text.Contains("JPY") ? 0.01 : 0.0001));
				double num4 = JournalStore.Spec(text, "point", num3 / 10.0);
				double num5 = Number("Entry price");
				double num6 = Number("Stop loss");
				double num7 = Number("Take profit");
				double num8 = Number("Lot size", 0.01);
				double num9 = Math.Abs(num5 - num6);
				double num10 = Math.Abs(num7 - num5);
				double num11 = Number("Account balance") * Number("Risk %", 1.0) / 100.0;
				double num12 = ((num9 > 0.0 && num2 > 0.0) ? (Math.Floor(num11 / (num9 * num2) * 100.0 + 1E-08) / 100.0) : 0.0);
				if (mode == "Lot Size")
				{
					num8 = num12;
				}
				double num13 = ((!(ChoiceValue("Direction", "Buy") == "Sell")) ? 1 : (-1));
				double v = (num7 - num5) * num2 * num8 * num13;
				double v2 = num5 * num2 * num8 / Math.Max(1.0, Number("Leverage (1:x)", 100.0));
				TextBlock val17 = heroLabel;
				val17.Text = mode switch
				{
					"P&L" => "Potential P&L", 
					"Risk:Reward" => "Risk:Reward", 
					"Pips" => "Stop distance", 
					"Margin" => "Required margin", 
					_ => "Lot size", 
				};
				val17 = hero;
				val17.Text = mode switch
				{
					"P&L" => Money(v), 
					"Risk:Reward" => $"1 : {((num9 == 0.0) ? 0.0 : (num10 / num9)):0.0}", 
					"Pips" => $"{((num3 == 0.0) ? 0.0 : (num9 / num3)):0.0} pips", 
					"Margin" => Money(v2), 
					_ => num12.ToString("0.00", CultureInfo.InvariantCulture), 
				};
				((Panel)rows).Children.Clear();
				(string, string)[] array2 = new(string, string)[7]
				{
					("Risk", Money(num11)),
					("SL distance", $"{((num3 == 0.0) ? 0.0 : (num9 / num3)):0.0} pips · {((num4 == 0.0) ? 0.0 : (num9 / num4)):0} points"),
					("TP distance", $"{((num3 == 0.0) ? 0.0 : (num10 / num3)):0.0} pips"),
					("Pip value", Money(num8 * num2 * num3) + " per pip"),
					("Risk:Reward", $"1 : {((num9 == 0.0) ? 0.0 : (num10 / num9)):0.0}"),
					("Potential P&L", Money(v)),
					("Margin", Money(v2))
				};
				for (int i = 0; i < array2.Length; i++)
				{
					var (left, right) = array2[i];
					((Panel)rows).Children.Add((UIElement)(object)SummaryRow(left, right));
				}
			}
		}
		ComboBox Choice(string name, IEnumerable<string> values, string selected)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			ComboBox val17 = new ComboBox
			{
				ItemsSource = values,
				SelectedItem = selected,
				Height = 40.0,
				Padding = new Thickness(10.0, 6.0, 10.0, 6.0),
				FontSize = 14.0
			};
			AddRow(name, (FrameworkElement)(object)val17);
			return val17;
		}
		string ChoiceValue(string name, string fallback = "")
		{
			if (fields.TryGetValue(name, out FrameworkElement value))
			{
				ComboBox val17 = (ComboBox)(object)((value is ComboBox) ? value : null);
				if (val17 != null)
				{
					return ((Selector)val17).SelectedItem?.ToString() ?? fallback;
				}
			}
			return fallback;
		}
		double Number(string name, double fallback = 0.0)
		{
			if (fields.TryGetValue(name, out FrameworkElement value))
			{
				TextBox val17 = (TextBox)(object)((value is TextBox) ? value : null);
				if (val17 != null && double.TryParse(val17.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					return result;
				}
			}
			return fallback;
		}
		void SelectMode(string selected)
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Expected O, but got Unknown
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Expected O, but got Unknown
			mode = selected;
			((Panel)tabs).Children.Clear();
			string[] array2 = new string[5] { "Lot Size", "P&L", "Risk:Reward", "Pips", "Margin" };
			foreach (string name in array2)
			{
				Button val17 = new Button
				{
					Content = name,
					Style = (Style)((FrameworkElement)this).FindResource((object)((name == mode) ? "PrimaryButton" : "OutlineButton")),
					Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
				};
				((ButtonBase)val17).Click += (RoutedEventHandler)delegate
				{
					SelectMode(name);
				};
				((Panel)tabs).Children.Add((UIElement)(object)val17);
			}
			Build();
		}
		string Symbol()
		{
			if (fields.TryGetValue("Symbol", out FrameworkElement value))
			{
				TextBox val17 = (TextBox)(object)((value is TextBox) ? value : null);
				if (val17 != null)
				{
					return val17.Text.Trim().ToUpperInvariant();
				}
			}
			return "XAUUSD";
		}
		TextBox TextField(string name, string value)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			//IL_0028: Expected O, but got Unknown
			TextBox val17 = new TextBox
			{
				Text = value,
				Style = (Style)((FrameworkElement)this).FindResource((object)"FieldBox")
			};
			AddRow(name, (FrameworkElement)(object)val17);
			return val17;
		}
	}

	private string Money(double v, bool convert = true)
	{
		string text = JournalStore.Get("currency", "USD");
		double result;
		bool flag = convert && text == "PKR" && double.TryParse(JournalStore.Get("usdPkrRate"), NumberStyles.Any, CultureInfo.InvariantCulture, out result) && result > 0.0;
		if (flag && double.TryParse(JournalStore.Get("usdPkrRate"), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
		{
			v *= result2;
		}
		return ((v < 0.0) ? "−" : "") + (flag ? "₨" : "$") + Math.Abs(v).ToString("N2", CultureInfo.InvariantCulture);
	}

	private string Amount(double v)
	{
		return Money(v, convert: false);
	}

	private static string AvgR(List<TradeRecord> rows)
	{
		List<double> list = (from t in rows
			where t.Stop != t.Entry
			select t.Pnl / Math.Max(1.0, Math.Abs(t.Entry - t.Stop) * t.Lots * 100.0)).ToList();
		if (list.Count != 0)
		{
			return list.Average().ToString("+0.00;-0.00;0.00") + "R";
		}
		return "—";
	}

	private static string MaxDd(List<TradeRecord> rows)
	{
		double num = rows.Sum((TradeRecord tradeRecord) => tradeRecord.Pnl);
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (TradeRecord x in rows.OrderBy((TradeRecord tradeRecord) => tradeRecord.Closed))
		{
			num = rows.Where((TradeRecord y) => y.Closed <= x.Closed).Sum((TradeRecord y) => y.Pnl);
			num2 = Math.Max(num2, num);
			if (num2 > 0.0)
			{
				num3 = Math.Max(num3, (num2 - num) / num2 * 100.0);
			}
		}
		if (num3 != 0.0)
		{
			return num3.ToString("0.0") + "%";
		}
		return "0.0%";
	}

	private Brush ThemeColor(string resource)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		return (Brush)((FrameworkElement)this).FindResource((object)resource);
	}

	private string RiskMultiple(TradeRecord t)
	{
		if (t.Stop != t.Entry)
		{
			return (t.Pnl / Math.Max(0.01, Math.Abs(t.Entry - t.Stop) * Math.Max(0.01, t.Lots) * 100.0)).ToString("0.0") + "R";
		}
		return "—";
	}

	private Border GradeBadge(string grade)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00e6: Expected O, but got Unknown
		string text = grade switch
		{
			"A+" => "#00A85A", 
			"A" => "#1764F5", 
			"B" => "#F28A00", 
			_ => "#667085", 
		};
		return new Border
		{
			Background = (Brush)((TypeConverter)new BrushConverter()).ConvertFromString(text),
			CornerRadius = new CornerRadius(7.0),
			Padding = new Thickness(9.0, 5.0, 9.0, 5.0),
			Child = (UIElement)new TextBlock
			{
				Text = grade,
				Foreground = (Brush)(object)Brushes.White,
				FontWeight = FontWeights.Bold,
				FontSize = 13.0,
				HorizontalAlignment = (HorizontalAlignment)1
			}
		};
	}

	private Border Chip(string title, bool selected)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0117: Expected O, but got Unknown
		return new Border
		{
			Padding = new Thickness(12.0, 7.0, 12.0, 7.0),
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0),
			CornerRadius = new CornerRadius(18.0),
			Background = (Brush)(selected ? ((Brush)((FrameworkElement)this).FindResource((object)"BlueBrush")) : new SolidColorBrush(Color.FromRgb((byte)246, (byte)248, (byte)252))),
			BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
			BorderThickness = new Thickness(1.0),
			Child = (UIElement)new TextBlock
			{
				Text = title,
				FontSize = 12.0,
				Foreground = (Brush)(selected ? ((object)Brushes.White) : ((object)(Brush)((FrameworkElement)this).FindResource((object)"InkBrush")))
			}
		};
	}

	private TextBlock Empty(string text)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		return new TextBlock
		{
			Text = text,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"MutedBrush"),
			FontSize = 13.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 12.0)
		};
	}

	private Border SummaryRow(string left, string right, bool positive = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		Grid val = new Grid
		{
			Margin = new Thickness(0.0, 5.0, 0.0, 5.0)
		};
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = left,
			FontSize = 13.0,
			VerticalAlignment = (VerticalAlignment)1
		});
		TextBlock val2 = new TextBlock
		{
			Text = right,
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = (positive ? ((Brush)((FrameworkElement)this).FindResource((object)"ProfitBrush")) : ((Brush)((FrameworkElement)this).FindResource((object)"InkBrush"))),
			VerticalAlignment = (VerticalAlignment)1
		};
		Grid.SetColumn((UIElement)(object)val2, 1);
		((Panel)val).Children.Add((UIElement)(object)val2);
		return new Border
		{
			BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
			BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0),
			Padding = new Thickness(0.0, 6.0, 0.0, 6.0),
			Child = (UIElement)(object)val
		};
	}

	private Button Outline(string text)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		return new Button
		{
			Content = text,
			Style = (Style)((FrameworkElement)this).FindResource((object)"OutlineButton"),
			MinWidth = 92.0
		};
	}

	private Button Primary(string text)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		return new Button
		{
			Content = text,
			Style = (Style)((FrameworkElement)this).FindResource((object)"PrimaryButton"),
			MinWidth = 92.0
		};
	}

	private TextBox Field(string hint, double width = 200.0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		return new TextBox
		{
			Text = "",
			ToolTip = hint,
			Width = width,
			Height = 40.0,
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0),
			BorderThickness = new Thickness(1.0),
			BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
			Background = (Brush)(object)Brushes.White,
			VerticalContentAlignment = (VerticalAlignment)1
		};
	}

	private void SetTheme(bool dark)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		JournalStore.Set("theme", dark ? "Dark" : "Light");
		Color val = (dark ? Color.FromRgb((byte)17, (byte)24, (byte)39) : Color.FromRgb((byte)244, (byte)247, (byte)252));
		Application.Current.Resources[(object)"CanvasBrush"] = (object)new SolidColorBrush(val);
		Application.Current.Resources[(object)"CardBrush"] = (object)new SolidColorBrush(dark ? Color.FromRgb((byte)31, (byte)41, (byte)55) : Colors.White);
		Application.Current.Resources[(object)"InkBrush"] = (object)new SolidColorBrush(dark ? Color.FromRgb((byte)239, (byte)244, (byte)252) : Color.FromRgb((byte)13, (byte)25, (byte)55));
		Application.Current.Resources[(object)"SecondaryBrush"] = (object)new SolidColorBrush(dark ? Color.FromRgb((byte)172, (byte)185, (byte)205) : Color.FromRgb((byte)80, (byte)98, (byte)130));
		Application.Current.Resources[(object)"MutedBrush"] = (object)new SolidColorBrush(dark ? Color.FromRgb((byte)145, (byte)158, (byte)179) : Color.FromRgb((byte)125, (byte)140, (byte)164));
		Application.Current.Resources[(object)"LineBrush"] = (object)new SolidColorBrush(dark ? Color.FromRgb((byte)55, (byte)68, (byte)90) : Color.FromRgb((byte)216, (byte)226, (byte)243));
	}

	private void ApplyThemeAndRestart(bool dark)
	{
		JournalStore.Set("theme", dark ? "Dark" : "Light");
		MainWindow mainWindow = new MainWindow();
		Application.Current.MainWindow = (Window)(object)mainWindow;
		((Window)mainWindow).Show();
		((Window)this).Close();
	}

	private UIElement ReportsPage()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected O, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected O, but got Unknown
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected O, but got Unknown
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Expected O, but got Unknown
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Expected O, but got Unknown
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Expected O, but got Unknown
		Grid val = new Grid();
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		Border val2 = Card("Generate report");
		((FrameworkElement)val2).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		StackPanel val3 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		ComboBox month = new ComboBox
		{
			ItemsSource = (from i in Enumerable.Range(0, 12)
				select DateTime.Today.AddMonths(-i).ToString("MMMM yyyy")).ToArray(),
			SelectedIndex = 0,
			Height = 38.0
		};
		((Panel)val3).Children.Add((UIElement)(object)month);
		CheckBox[] checks = (CheckBox[])(object)new CheckBox[3]
		{
			new CheckBox
			{
				Content = "Include equity curve",
				IsChecked = true
			},
			new CheckBox
			{
				Content = "Include trade list",
				IsChecked = true
			},
			new CheckBox
			{
				Content = "Include mistakes summary",
				IsChecked = true
			}
		};
		CheckBox[] array = checks;
		foreach (CheckBox val4 in array)
		{
			((FrameworkElement)val4).Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			((Panel)val3).Children.Add((UIElement)(object)val4);
		}
		Button val5 = Primary("Download PDF report");
		((FrameworkElement)val5).Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
		((ButtonBase)val5).Click += (RoutedEventHandler)delegate
		{
			PrintReport(((Selector)month).SelectedItem?.ToString() ?? "", ((ToggleButton)checks[0]).IsChecked == true, ((ToggleButton)checks[1]).IsChecked == true, ((ToggleButton)checks[2]).IsChecked == true);
		};
		((Panel)val3).Children.Add((UIElement)(object)val5);
		StackPanel val6 = new StackPanel
		{
			Orientation = (Orientation)0,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		Button val7 = Outline("Export CSV");
		((ButtonBase)val7).Click += (RoutedEventHandler)delegate
		{
			ExportCsv();
		};
		((Panel)val6).Children.Add((UIElement)(object)val7);
		Button val8 = Outline("Export JSON");
		((FrameworkElement)val8).Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		((ButtonBase)val8).Click += (RoutedEventHandler)delegate
		{
			ExportJson();
		};
		((Panel)val6).Children.Add((UIElement)(object)val8);
		((Panel)val3).Children.Add((UIElement)(object)val6);
		Button val9 = Outline("Import CSV / JSON");
		((FrameworkElement)val9).Margin = new Thickness(0.0, 16.0, 0.0, 0.0);
		((ButtonBase)val9).Click += (RoutedEventHandler)delegate
		{
			ImportFile();
		};
		((Panel)val3).Children.Add((UIElement)(object)val9);
		Body(val2, (UIElement)(object)val3);
		Grid.SetColumn((UIElement)(object)val2, 0);
		Border val10 = Card("Journal overview");
		Grid.SetColumn((UIElement)(object)val10, 1);
		((Panel)val).Children.Add((UIElement)(object)val10);
		StackPanel val11 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		((Panel)val11).Children.Add((UIElement)(object)SummaryRow("Recorded trades", JournalStore.Trades().Count.ToString()));
		((Panel)val11).Children.Add((UIElement)(object)SummaryRow("Closed P&L", Money(JournalStore.Trades("Closed").Sum((TradeRecord x) => x.Pnl)), positive: true));
		((Panel)val11).Children.Add((UIElement)(object)SummaryRow("Win rate", ((JournalStore.Trades("Closed").Count == 0) ? 0.0 : (100.0 * (double)JournalStore.Trades("Closed").Count((TradeRecord x) => x.Pnl > 0.0) / (double)JournalStore.Trades("Closed").Count)).ToString("0.0") + "%"));
		Button val12 = Outline("Back up journal database");
		((FrameworkElement)val12).Margin = new Thickness(0.0, 16.0, 0.0, 0.0);
		((ButtonBase)val12).Click += (RoutedEventHandler)delegate
		{
			BackupDatabase();
		};
		((Panel)val11).Children.Add((UIElement)(object)val12);
		Button val13 = Outline("Restore journal backup");
		((FrameworkElement)val13).Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		((ButtonBase)val13).Click += (RoutedEventHandler)delegate
		{
			RestoreDatabase();
		};
		((Panel)val11).Children.Add((UIElement)(object)val13);
		Body(val10, (UIElement)(object)val11);
		return (UIElement)(object)val;
	}

	private UIElement SettingsPage()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Expected O, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Expected O, but got Unknown
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Expected O, but got Unknown
		//IL_053d: Expected O, but got Unknown
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Expected O, but got Unknown
		//IL_058b: Expected O, but got Unknown
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected O, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Expected O, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Expected O, but got Unknown
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		Grid val = new Grid();
		for (int i = 0; i < 2; i++)
		{
			val.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			});
			val.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		Border val2 = Card("Appearance");
		StackPanel val3 = new StackPanel
		{
			Orientation = (Orientation)0,
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		Button val4 = Outline("Light theme");
		((FrameworkElement)val4).VerticalAlignment = (VerticalAlignment)0;
		((FrameworkElement)val4).HorizontalAlignment = (HorizontalAlignment)0;
		((ButtonBase)val4).Click += (RoutedEventHandler)delegate
		{
			ApplyThemeAndRestart(dark: false);
		};
		((Panel)val3).Children.Add((UIElement)(object)val4);
		Button val5 = Outline("Dark theme");
		((FrameworkElement)val5).Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
		((FrameworkElement)val5).VerticalAlignment = (VerticalAlignment)0;
		((FrameworkElement)val5).HorizontalAlignment = (HorizontalAlignment)0;
		((ButtonBase)val5).Click += (RoutedEventHandler)delegate
		{
			ApplyThemeAndRestart(dark: true);
		};
		((Panel)val3).Children.Add((UIElement)(object)val5);
		Body(val2, (UIElement)(object)val3);
		((FrameworkElement)val2).Margin = new Thickness(0.0, 0.0, 12.0, 12.0);
		Grid.SetRow((UIElement)(object)val2, 0);
		Grid.SetColumn((UIElement)(object)val2, 0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		Border val6 = Card("Currency and time");
		StackPanel val7 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		((Panel)val7).Children.Add((UIElement)(object)SummaryRow("Display currency", JournalStore.Get("currency", "USD")));
		TextBox rate = Field("USD to PKR exchange rate", 180.0);
		rate.Text = JournalStore.Get("usdPkrRate");
		Button val8 = Primary("Save exchange rate");
		((FrameworkElement)val8).Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		((ButtonBase)val8).Click += (RoutedEventHandler)delegate
		{
			JournalStore.Set("usdPkrRate", rate.Text);
		};
		((Panel)val7).Children.Add((UIElement)(object)rate);
		((Panel)val7).Children.Add((UIElement)(object)val8);
		ComboBox val9 = new ComboBox();
		((ItemsControl)val9).ItemsSource = new string[4] { "Asia/Karachi", "UTC", "Europe/London", "America/New_York" };
		((Selector)val9).SelectedItem = JournalStore.Get("timezone", "Asia/Karachi");
		((FrameworkElement)val9).Height = 38.0;
		((FrameworkElement)val9).Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		ComboBox tz = val9;
		((Selector)tz).SelectionChanged += (SelectionChangedEventHandler)delegate
		{
			JournalStore.Set("timezone", ((Selector)tz).SelectedItem?.ToString() ?? "Asia/Karachi");
		};
		((Panel)val7).Children.Add((UIElement)(object)tz);
		Body(val6, (UIElement)(object)val7);
		((FrameworkElement)val6).Margin = new Thickness(0.0, 0.0, 12.0, 12.0);
		Grid.SetRow((UIElement)(object)val6, 0);
		Grid.SetColumn((UIElement)(object)val6, 1);
		((Panel)val).Children.Add((UIElement)(object)val6);
		Border val10 = Card("Security");
		Button val11 = Primary(string.IsNullOrEmpty(JournalStore.Get("pin")) ? "Set PIN" : "Change PIN");
		((ButtonBase)val11).Click += (RoutedEventHandler)delegate
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			string text = PromptWindow("Set a 4 digit PIN", "PIN");
			if (text != null && text.Length == 4 && text.All(char.IsDigit))
			{
				JournalStore.Set("pin", text);
				MessageBox.Show("PIN saved.");
			}
		};
		CheckBox val12 = new CheckBox
		{
			Content = "Ask for PIN every time the app opens",
			IsChecked = !string.IsNullOrEmpty(JournalStore.Get("pin")),
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		StackPanel val13 = new StackPanel();
		((Panel)val13).Children.Add((UIElement)(object)val11);
		((Panel)val13).Children.Add((UIElement)(object)val12);
		Body(val10, (UIElement)val13);
		((FrameworkElement)val10).Margin = new Thickness(0.0, 0.0, 12.0, 12.0);
		Grid.SetRow((UIElement)(object)val10, 1);
		Grid.SetColumn((UIElement)(object)val10, 0);
		((Panel)val).Children.Add((UIElement)(object)val10);
		Border val14 = Card("Connection and backup");
		StackPanel val15 = new StackPanel();
		((Panel)val15).Children.Add((UIElement)new TextBlock
		{
			Text = "Live FX, metals, crypto and index quotes use the free BiQuote feed. Some symbols (including OGDC) are not covered.",
			TextWrapping = (TextWrapping)2,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		((Panel)val15).Children.Add((UIElement)new TextBlock
		{
			Text = "Economic calendar and quotes require an internet connection. Market prices are provided by BiQuote.",
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		});
		StackPanel val16 = val15;
		Button val17 = Outline("Back up now");
		((FrameworkElement)val17).Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		((ButtonBase)val17).Click += (RoutedEventHandler)delegate
		{
			BackupDatabase();
		};
		((Panel)val16).Children.Add((UIElement)(object)val17);
		((Panel)val16).Children.Add((UIElement)new TextBlock
		{
			Text = "© 2026 Dawood Tariq. All rights reserved.",
			FontSize = 11.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"MutedBrush"),
			Margin = new Thickness(0.0, 18.0, 0.0, 0.0)
		});
		Body(val14, (UIElement)(object)val16);
		((FrameworkElement)val14).Margin = new Thickness(0.0, 0.0, 12.0, 12.0);
		Grid.SetRow((UIElement)(object)val14, 1);
		Grid.SetColumn((UIElement)(object)val14, 1);
		((Panel)val).Children.Add((UIElement)(object)val14);
		return (UIElement)(object)val;
	}

	private void ExportCsv()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "CSV files|*.csv",
			FileName = "daemon-journal.csv"
		};
		if (((CommonDialog)val).ShowDialog() != true)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("Symbol,Direction,State,Account,Strategy,Grade,Entry,Stop,Target,Exit,Lots,P&L,Opened,Closed,Notes\r\n");
		foreach (TradeRecord item in JournalStore.Trades())
		{
			stringBuilder.AppendLine(string.Join(",", new string[15]
			{
				item.Symbol,
				item.Direction,
				item.State,
				item.Account,
				item.Strategy,
				item.Grade,
				item.Entry.ToString(CultureInfo.InvariantCulture),
				item.Stop.ToString(CultureInfo.InvariantCulture),
				item.Target.ToString(CultureInfo.InvariantCulture),
				item.Exit.ToString(CultureInfo.InvariantCulture),
				item.Lots.ToString(CultureInfo.InvariantCulture),
				item.Pnl.ToString(CultureInfo.InvariantCulture),
				item.Opened.ToString("O"),
				item.Closed?.ToString("O") ?? "",
				item.NotesRtf
			}.Select(Csv)));
		}
		File.WriteAllText(((FileDialog)val).FileName, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	private static string Csv(string s)
	{
		return "\"" + s.Replace("\"", "\"\"") + "\"";
	}

	private void ExportJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "JSON files|*.json",
			FileName = "daemon-journal.json"
		};
		if (((CommonDialog)val).ShowDialog() == true)
		{
			File.WriteAllText(((FileDialog)val).FileName, JsonSerializer.Serialize(JournalStore.Trades(), new JsonSerializerOptions
			{
				WriteIndented = true
			}));
		}
	}

	private void ImportFile()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "Journal data|*.json;*.csv"
		};
		if (((CommonDialog)val).ShowDialog() != true)
		{
			return;
		}
		try
		{
			if (((FileDialog)val).FileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
			{
				JournalStore.ImportTrades(JsonSerializer.Deserialize<List<TradeRecord>>(File.ReadAllText(((FileDialog)val).FileName)) ?? new List<TradeRecord>());
			}
			else
			{
				foreach (string item in File.ReadAllLines(((FileDialog)val).FileName).Skip(1))
				{
					List<string> list = ParseCsv(item);
					if (list.Count >= 12)
					{
						JournalStore.Save(new TradeRecord
						{
							Symbol = list[0],
							Direction = list[1],
							State = list[2],
							Account = list[3],
							Strategy = list[4],
							Grade = list[5],
							Entry = Parse(list[6]),
							Stop = Parse(list[7]),
							Target = Parse(list[8]),
							Exit = Parse(list[9]),
							Lots = Parse(list[10]),
							Pnl = Parse(list[11]),
							Opened = ((list.Count > 12 && DateTime.TryParse(list[12], out var result)) ? result : DateTime.Now),
							Closed = ((list.Count > 13 && DateTime.TryParse(list[13], out var result2)) ? new DateTime?(result2) : ((DateTime?)null)),
							NotesRtf = ((list.Count > 14) ? list[14] : "")
						});
					}
				}
			}
			MessageBox.Show("Import completed.");
			ShowPage("Trades");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Could not import this file: " + ex.Message);
		}
	}

	private static double Parse(string s)
	{
		if (!double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return 0.0;
		}
		return result;
	}

	private static List<string> ParseCsv(string line)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			if (c == '"' && flag && i + 1 < line.Length && line[i + 1] == '"')
			{
				stringBuilder.Append('"');
				i++;
				continue;
			}
			switch (c)
			{
			case '"':
				flag = !flag;
				continue;
			case ',':
				if (!flag)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
					continue;
				}
				break;
			}
			stringBuilder.Append(c);
		}
		list.Add(stringBuilder.ToString());
		return list;
	}

	private void BackupDatabase()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "Daemon Journal backup|*.db",
			FileName = "daemon-journal-backup.db"
		};
		if (((CommonDialog)val).ShowDialog() == true)
		{
			File.Copy(JournalStore.PathName, ((FileDialog)val).FileName, overwrite: true);
			JournalStore.Set("backup", DateTime.Now.ToString("O"));
		}
	}

	private void RestoreDatabase()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "Daemon Journal backup|*.db"
		};
		if (((CommonDialog)val).ShowDialog() == true && (int)MessageBox.Show("Replace the current journal with this backup?", "Restore backup", (MessageBoxButton)4, (MessageBoxImage)48) == 6)
		{
			File.Copy(((FileDialog)val).FileName, JournalStore.PathName, overwrite: true);
			MessageBox.Show("Backup restored. Restart the app to reload it.");
		}
	}

	private void AccountSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (((FrameworkElement)this).IsInitialized && ((Selector)AccountSelector).SelectedItem != null)
		{
			JournalStore.Set("activeAccount", CurrentAccount);
			UpdateSession();
			if (PageContent != null)
			{
				ShowPage(active);
			}
		}
	}

	private void SettingsNav_Click(object sender, RoutedEventArgs e)
	{
		ShowPage("Settings");
	}

	private void Currency_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		string text = ((ContentControl)(Button)sender).Content?.ToString() ?? "USD";
		JournalStore.Set("currency", text);
		((Control)UsdButton).Background = (Brush)((!(text == "USD")) ? ((object)Brushes.Transparent) : ((object)(Brush)((FrameworkElement)this).FindResource((object)"BlueBrush")));
		((Control)PkrButton).Background = (Brush)((!(text == "PKR")) ? ((object)Brushes.Transparent) : ((object)(Brush)((FrameworkElement)this).FindResource((object)"BlueBrush")));
		((Control)UsdButton).Foreground = (Brush)((text == "USD") ? ((object)Brushes.White) : ((object)(Brush)((FrameworkElement)this).FindResource((object)"InkBrush")));
		((Control)PkrButton).Foreground = (Brush)((text == "PKR") ? ((object)Brushes.White) : ((object)(Brush)((FrameworkElement)this).FindResource((object)"InkBrush")));
		ShowPage(active);
	}

	private void Notification_Click(object sender, RoutedEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		MessageBox.Show("Alerts are stored in your journal. Windows notifications will appear when alert rules are connected.", "Notifications");
	}

	private void NewTrade_Click(object sender, RoutedEventArgs e)
	{
		TradeEditorWindow tradeEditorWindow = new TradeEditorWindow(new TradeRecord
		{
			Account = CurrentAccount
		});
		((Window)tradeEditorWindow).Owner = (Window)(object)this;
		if (((Window)tradeEditorWindow).ShowDialog() == true)
		{
			ShowPage("Trades");
		}
	}

	private void EditTrade(TradeRecord t)
	{
		TradeEditorWindow tradeEditorWindow = new TradeEditorWindow(t);
		((Window)tradeEditorWindow).Owner = (Window)(object)this;
		if (((Window)tradeEditorWindow).ShowDialog() == true)
		{
			ShowPage("Trades");
		}
	}

	private void ShowPinGate()
	{
		PinWindow pinWindow = new PinWindow(JournalStore.Get("pin"));
		((Window)pinWindow).Owner = (Window)(object)this;
		if (((Window)pinWindow).ShowDialog() != true)
		{
			((Window)this).Close();
		}
	}

	private static IEnumerable<T> FindVisualChildren<T>(DependencyObject d) where T : DependencyObject
	{
		if (d == null)
		{
			yield break;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
		{
			DependencyObject c = VisualTreeHelper.GetChild(d, i);
			T val = (T)(object)((c is T) ? c : null);
			if (val != null)
			{
				yield return val;
			}
			foreach (T item in FindVisualChildren<T>(c))
			{
				yield return item;
			}
		}
	}

	private string PromptWindow(string title, string hint)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0061: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		Window w = new Window
		{
			Title = title,
			Width = 380.0,
			Height = 190.0,
			WindowStartupLocation = (WindowStartupLocation)2,
			Owner = (Window)(object)this,
			ResizeMode = (ResizeMode)0,
			Background = (Brush)((FrameworkElement)this).FindResource((object)"CanvasBrush")
		};
		StackPanel val = new StackPanel
		{
			Margin = new Thickness(20.0)
		};
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = title,
			FontSize = 18.0,
			FontWeight = FontWeights.Bold,
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		});
		TextBox val2 = Field(hint, 320.0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		Button val3 = Primary("Save");
		((FrameworkElement)val3).HorizontalAlignment = (HorizontalAlignment)2;
		((FrameworkElement)val3).Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
		((ButtonBase)val3).Click += (RoutedEventHandler)delegate
		{
			w.DialogResult = true;
		};
		((Panel)val).Children.Add((UIElement)(object)val3);
		((ContentControl)w).Content = val;
		if (w.ShowDialog() != true)
		{
			return "";
		}
		return val2.Text;
	}

	public MainWindow()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		InitializeComponent();
		BuildNavigation();
		BuildTicker();
		((ItemsControl)AccountSelector).ItemsSource = (from n in JournalStore.Names("accounts", "name")
			select n + " account").ToList();
		((Selector)AccountSelector).SelectedItem = JournalStore.Get("activeAccount", "Live") + " account";
		SetTheme(JournalStore.Get("theme", "Light") == "Dark");
		UpdateSession();
		sessionTimer.Tick += delegate
		{
			UpdateSession();
		};
		sessionTimer.Start();
		quoteTimer.Tick += async delegate
		{
			await RefreshQuotes();
		};
		quoteTimer.Start();
		tickerTimer.Tick += delegate
		{
			if (!(TickerScroll.ScrollableWidth <= 0.0) && !((UIElement)TickerScroll).IsMouseOver)
			{
				tickerOffset += 1.0;
				if (tickerOffset > TickerScroll.ScrollableWidth)
				{
					tickerOffset = 0.0;
				}
				TickerScroll.ScrollToHorizontalOffset(tickerOffset);
			}
		};
		tickerTimer.Start();
		((Window)this).Closed += delegate
		{
			sessionTimer.Stop();
			quoteTimer.Stop();
			tickerTimer.Stop();
		};
		RefreshQuotes();
		ShowPage("Dashboard");
		if (!string.IsNullOrWhiteSpace(JournalStore.Get("pin")))
		{
			((FrameworkElement)this).Loaded += (RoutedEventHandler)delegate
			{
				ShowPinGate();
			};
		}
	}

	private void BuildNavigation()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		for (int i = 0; i < Pages.Length - 1; i++)
		{
			string page = Pages[i];
			Button val = NavigationButton(Icons[i], page);
			navButtons[page] = val;
			((ButtonBase)val).Click += (RoutedEventHandler)delegate
			{
				ShowPage(page);
			};
			((Panel)Navigation).Children.Add((UIElement)(object)val);
		}
		navButtons["Settings"] = SettingsNav;
	}

	private Button NavigationButton(string icon, string title)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		StackPanel val = new StackPanel
		{
			Orientation = (Orientation)0,
			VerticalAlignment = (VerticalAlignment)1
		};
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = icon,
			FontSize = 18.0,
			Width = 26.0,
			Foreground = (Brush)new SolidColorBrush(Color.FromRgb((byte)25, (byte)43, (byte)78)),
			VerticalAlignment = (VerticalAlignment)1
		});
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = title,
			FontSize = 14.0,
			VerticalAlignment = (VerticalAlignment)1
		});
		return new Button
		{
			Content = val,
			HorizontalContentAlignment = (HorizontalAlignment)0,
			Height = 35.0,
			Padding = new Thickness(12.0, 0.0, 8.0, 0.0),
			Margin = new Thickness(0.0, 1.0, 0.0, 1.0),
			Background = (Brush)(object)Brushes.White,
			BorderThickness = new Thickness(0.0),
			Cursor = Cursors.Hand,
			Template = ButtonTemplate()
		};
	}

	private static ControlTemplate ButtonTemplate()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0116: Expected O, but got Unknown
		//IL_0117: Expected O, but got Unknown
		ControlTemplate val = new ControlTemplate(typeof(Button));
		FrameworkElementFactory val2 = new FrameworkElementFactory(typeof(Border));
		val2.Name = "bd";
		val2.SetValue(Border.CornerRadiusProperty, (object)new CornerRadius(6.0));
		val2.SetValue(Border.BackgroundProperty, (object)new TemplateBindingExtension(Control.BackgroundProperty));
		val2.SetValue(Border.PaddingProperty, (object)new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory val3 = new FrameworkElementFactory(typeof(ContentPresenter));
		val3.Name = "cp";
		val3.SetValue(FrameworkElement.HorizontalAlignmentProperty, (object)new TemplateBindingExtension(Control.HorizontalContentAlignmentProperty));
		val3.SetValue(FrameworkElement.VerticalAlignmentProperty, (object)(VerticalAlignment)1);
		val2.AppendChild(val3);
		((FrameworkTemplate)val).VisualTree = val2;
		TriggerCollection triggers = val.Triggers;
		Trigger val4 = new Trigger
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		((Collection<SetterBase>)(object)val4.Setters).Add((SetterBase)new Setter(Control.BackgroundProperty, (object)new SolidColorBrush(Color.FromRgb((byte)242, (byte)246, (byte)252))));
		((Collection<TriggerBase>)(object)triggers).Add((TriggerBase)val4);
		return val;
	}

	private void BuildTicker()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		List<string> saved = JournalStore.Names("watchlist", "symbol");
		string[] preferred = new string[8] { "XAUUSD", "EURUSD", "GBPUSD", "US30", "NAS100", "BTCUSD", "NVDA", "OGDC" };
		foreach (string item in from x in preferred.Concat(saved.Where((string x) => !preferred.Contains<string>(x, StringComparer.OrdinalIgnoreCase)))
			where saved.Contains<string>(x, StringComparer.OrdinalIgnoreCase)
			select x)
		{
			StackPanel val = new StackPanel
			{
				Orientation = (Orientation)0,
				Margin = new Thickness(0.0, 0.0, 20.0, 0.0)
			};
			((Panel)val).Children.Add((UIElement)new TextBlock
			{
				Text = item + "  ",
				FontWeight = FontWeights.SemiBold,
				FontSize = 11.0,
				VerticalAlignment = (VerticalAlignment)1
			});
			TextBlock val2 = new TextBlock
			{
				Text = "Connecting… ",
				FontSize = 11.0,
				VerticalAlignment = (VerticalAlignment)1
			};
			TextBlock val3 = new TextBlock
			{
				Text = "—",
				FontSize = 11.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"MutedBrush"),
				VerticalAlignment = (VerticalAlignment)1
			};
			((Panel)val).Children.Add((UIElement)(object)val2);
			((Panel)val).Children.Add((UIElement)(object)val3);
			quoteLabels[item] = (val2, val3);
			((Panel)Ticker).Children.Add((UIElement)(object)val);
		}
	}

	private async Task RefreshQuotes()
	{
		IReadOnlyDictionary<string, MarketQuote> quotes = await MarketData.RefreshMany(quoteLabels.Keys.Concat(JournalStore.Names("alerts", "symbol")).Distinct().ToList());
		await ((DispatcherObject)this).Dispatcher.InvokeAsync((Action)delegate
		{
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Expected O, but got Unknown
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Expected O, but got Unknown
			foreach (string item in quoteLabels.Keys.ToList())
			{
				(TextBlock, TextBlock) tuple = quoteLabels[item];
				if (!quotes.TryGetValue(item, out MarketQuote value))
				{
					MarketQuote marketQuote = MarketData.Get(item);
					tuple.Item1.Text = ((marketQuote == null) ? "No quote " : (marketQuote.Mid.ToString("N2", CultureInfo.InvariantCulture) + " "));
					tuple.Item2.Text = ((marketQuote == null) ? "Unavailable" : (((marketQuote.ChangePercent >= 0.0) ? "▲ " : "▼ ") + Math.Abs(marketQuote.ChangePercent).ToString("0.00", CultureInfo.InvariantCulture) + "%"));
					tuple.Item2.Foreground = (Brush)((FrameworkElement)this).FindResource((object)((marketQuote == null) ? "MutedBrush" : ((marketQuote.ChangePercent >= 0.0) ? "ProfitBrush" : "LossBrush")));
					((FrameworkElement)tuple.Item1).ToolTip = "This symbol has no quote from the selected free market feed";
				}
				else
				{
					int num = (item.Contains("JPY") ? 3 : ((item.Contains("XAU") || item.Contains("BTC") || item.Contains("US30") || item.Contains("NAS")) ? 2 : ((item.Length == 6) ? 5 : 2)));
					tuple.Item1.Text = value.Mid.ToString("N" + num, CultureInfo.InvariantCulture) + " ";
					tuple.Item2.Text = ((value.ChangePercent >= 0.0) ? "▲ " : "▼ ") + Math.Abs(value.ChangePercent).ToString("0.00", CultureInfo.InvariantCulture) + "%";
					tuple.Item2.Foreground = (Brush)((FrameworkElement)this).FindResource((object)((value.ChangePercent >= 0.0) ? "ProfitBrush" : "LossBrush"));
					((FrameworkElement)tuple.Item1).ToolTip = $"{(value.Stale ? "Delayed" : "Live")} {value.Source} · {value.Timestamp.ToLocalTime():g} · {(value.Stale ? "Last known quote" : value.MarketState)}";
				}
			}
			foreach (string item2 in watchValues.Keys.ToList())
			{
				UpdateWatchValue(item2);
			}
			CheckPriceAlerts();
		});
	}

	private void UpdateSession()
	{
		DateTime dateTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time"));
		int hour = dateTime.Hour;
		string text = ((hour >= 5 && hour < 13) ? "Asia" : ((hour >= 13 && hour < 18) ? "London" : ((hour >= 18 && hour < 23) ? "New York" : "Closed")));
		DateTime dateTime2 = dateTime.Date.AddHours(text switch
		{
			"Asia" => 13, 
			"London" => 18, 
			"New York" => 23, 
			_ => 29, 
		});
		if (dateTime2 <= dateTime)
		{
			dateTime2 = dateTime2.AddDays(1.0);
		}
		TimeSpan timeSpan = dateTime2 - dateTime;
		SessionLabel.Text = $"{text} · {((text == "Closed") ? "Closed" : "Live")}   {(int)timeSpan.TotalHours}h {timeSpan.Minutes:00}m {((text == "Closed") ? "until open" : "left")}";
		AccountBalance.Text = Money(JournalStore.Equity(CurrentAccount), convert: false);
	}

	private void ShowPage(string name)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		active = name;
		PageHeading.Text = name;
		foreach (KeyValuePair<string, Button> navButton in navButtons)
		{
			bool flag = navButton.Key == name;
			((Control)navButton.Value).Background = (Brush)(flag ? ((object)(Brush)((FrameworkElement)this).FindResource((object)"SoftBlueNav")) : ((object)Brushes.White));
			SetNavForeground(navButton.Value, flag);
		}
		((Panel)PageContent).Children.Clear();
		UIElementCollection children = ((Panel)PageContent).Children;
		children.Add((UIElement)(name switch
		{
			"Dashboard" => DashboardPage(), 
			"Trades" => TradesPage(), 
			"Trade Planner" => TradePlannerPage(), 
			"Calculator" => CalculatorPage(), 
			"Analytics" => AnalyticsPage(), 
			"Calendar" => CalendarPage(), 
			"Strategies" => StrategiesPage(), 
			"Watchlist" => WatchlistPage(), 
			"Risk & Prop" => RiskPage(), 
			"Accounts" => AccountsPage(), 
			"Market" => MarketPage(), 
			"Reports" => ReportsPage(), 
			"Settings" => SettingsPage(), 
			_ => DashboardPage(), 
		}));
		ContentScroll.ScrollToTop();
		UpdateSession();
	}

	private static void SetNavForeground(Button b, bool selected)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		((Control)b).Foreground = (Brush)(selected ? new SolidColorBrush(Color.FromRgb((byte)26, (byte)92, byte.MaxValue)) : new SolidColorBrush(Color.FromRgb((byte)11, (byte)26, (byte)51)));
		object content = ((ContentControl)b).Content;
		StackPanel val = (StackPanel)((content is StackPanel) ? content : null);
		if (val == null)
		{
			return;
		}
		foreach (object child in ((Panel)val).Children)
		{
			TextBlock val2 = (TextBlock)((child is TextBlock) ? child : null);
			if (val2 != null)
			{
				val2.Foreground = ((Control)b).Foreground;
			}
		}
	}

	private Border Card(string title, string? subtitle = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		Border val = new Border
		{
			Style = (Style)((FrameworkElement)this).FindResource((object)"Card"),
			Margin = new Thickness(0.0),
			MinHeight = 80.0
		};
		Grid val2 = new Grid();
		val2.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val2.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		Grid val3 = new Grid();
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		((Panel)val3).Children.Add((UIElement)new TextBlock
		{
			Text = title,
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold
		});
		if (subtitle != null)
		{
			TextBlock val4 = new TextBlock
			{
				Text = subtitle,
				FontSize = 12.0,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
				HorizontalAlignment = (HorizontalAlignment)2
			};
			Grid.SetColumn((UIElement)(object)val4, 1);
			((Panel)val3).Children.Add((UIElement)(object)val4);
		}
		((Panel)val2).Children.Add((UIElement)(object)val3);
		((Decorator)val).Child = (UIElement)(object)val2;
		((FrameworkElement)val).Tag = val2;
		return val;
	}

	private static void Body(Border card, UIElement child)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Grid val = (Grid)((FrameworkElement)card).Tag;
		Grid.SetRow(child, 1);
		((Panel)val).Children.Add(child);
	}

	private UIElement DashboardPage()
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Expected O, but got Unknown
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		List<TradeRecord> list = (from t in JournalStore.Trades("Closed")
			where t.Account == CurrentAccount
			select t).ToList();
		double num = list.Sum((TradeRecord x) => x.Pnl);
		double num2 = list.Count((TradeRecord x) => x.Pnl > 0.0);
		double num3 = list.Where((TradeRecord x) => x.Pnl < 0.0).Sum((TradeRecord x) => Math.Abs(x.Pnl));
		double value = ((list.Count == 0) ? 0.0 : (num2 / (double)list.Count * 100.0));
		double num4 = ((num3 == 0.0) ? 0.0 : (list.Where((TradeRecord x) => x.Pnl > 0.0).Sum((TradeRecord x) => x.Pnl) / num3));
		Grid val = new Grid();
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		UniformGrid val2 = new UniformGrid
		{
			Rows = 1,
			Columns = 6,
			Margin = new Thickness(0.0, 0.0, 0.0, 16.0)
		};
		string[] array = new string[6] { "Net P&L", "Win rate", "Profit factor", "Average R", "Expectancy", "Max drawdown" };
		string[] array2 = new string[6]
		{
			Money(num),
			$"{value:0.0}%",
			(list.Count == 0) ? "—" : num4.ToString("0.00"),
			AvgR(list),
			(list.Count == 0) ? "—" : Money(num / (double)list.Count),
			MaxDd(list)
		};
		string[] array3 = new string[6]
		{
			(list.Count == 0) ? "Closed trades" : "All accounts",
			$"{list.Count((TradeRecord x) => x.Pnl > 0.0)} W · {list.Count((TradeRecord x) => x.Pnl < 0.0)} L · {list.Count((TradeRecord x) => x.Pnl == 0.0)} BE",
			"Gross profit / loss",
			"Across closed trades",
			"Per trade",
			"From peak equity"
		};
		for (int num5 = 0; num5 < 6; num5++)
		{
			string title = array[num5];
			string value2 = array2[num5];
			string hint = array3[num5];
			object accent;
			switch (num5)
			{
			default:
				accent = null;
				break;
			case 5:
				accent = ThemeColor("LossBrush");
				break;
			case 0:
			case 3:
			case 4:
				accent = ThemeColor("ProfitBrush");
				break;
			}
			Border val3 = Kpi(title, value2, hint, (Brush?)accent);
			((FrameworkElement)val3).Margin = new Thickness(0.0, 0.0, (double)((num5 != 5) ? 12 : 0), 0.0);
			((Panel)val2).Children.Add((UIElement)(object)val3);
		}
		((Panel)val).Children.Add((UIElement)(object)val2);
		Border val4 = Card("↗   Equity curve");
		Grid.SetRow((UIElement)(object)val4, 1);
		((Panel)val).Children.Add((UIElement)(object)val4);
		Body(val4, EquityChart(list));
		UniformGrid val5 = new UniformGrid
		{
			Rows = 1,
			Columns = 3,
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		List<TradeRecord> trades = (from x in JournalStore.Trades("Open")
			where x.Account == CurrentAccount
			select x).ToList();
		((Panel)val5).Children.Add((UIElement)(object)OpenTradesCard(trades));
		((Panel)val5).Children.Add((UIElement)(object)TodayCard(list));
		((Panel)val5).Children.Add((UIElement)(object)RecentTradesCard(list));
		Grid.SetRow((UIElement)(object)val5, 2);
		((Panel)val).Children.Add((UIElement)(object)val5);
		return (UIElement)(object)val;
	}

	private Border Kpi(string title, string value, string hint, Brush? accent)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0071: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_012b: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Border val = new Border
		{
			Style = (Style)((FrameworkElement)this).FindResource((object)"Card"),
			Margin = new Thickness(0.0)
		};
		StackPanel val2 = new StackPanel();
		((Panel)val2).Children.Add((UIElement)new TextBlock
		{
			Text = title,
			FontSize = 13.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		((Panel)val2).Children.Add((UIElement)new TextBlock
		{
			Text = value,
			FontSize = 23.0,
			FontWeight = FontWeights.Bold,
			Foreground = (Brush)(((object)accent) ?? ((object)(Brush)((FrameworkElement)this).FindResource((object)"InkBrush"))),
			Margin = new Thickness(0.0, 6.0, 0.0, 2.0)
		});
		((Panel)val2).Children.Add((UIElement)new TextBlock
		{
			Text = hint,
			FontSize = 11.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		((Decorator)val).Child = (UIElement)(object)val2;
		return val;
	}

	private UIElement EquityChart(List<TradeRecord> trades)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		Grid val = new Grid();
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		StackPanel ranges = new StackPanel
		{
			Orientation = (Orientation)0,
			HorizontalAlignment = (HorizontalAlignment)2
		};
		Grid.SetRow((UIElement)(object)ranges, 0);
		((Panel)val).Children.Add((UIElement)(object)ranges);
		Canvas chart = new Canvas
		{
			Height = 245.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0),
			ClipToBounds = true,
			Background = (Brush)(object)Brushes.White
		};
		Grid.SetRow((UIElement)(object)chart, 1);
		((Panel)val).Children.Add((UIElement)(object)chart);
		Grid labels = new Grid
		{
			Margin = new Thickness(65.0, 8.0, 16.0, 0.0)
		};
		for (int i = 0; i < 5; i++)
		{
			labels.ColumnDefinitions.Add(new ColumnDefinition());
		}
		Grid.SetRow((UIElement)(object)labels, 2);
		((Panel)val).Children.Add((UIElement)(object)labels);
		((FrameworkElement)chart).Loaded += (RoutedEventHandler)delegate
		{
			DrawCurve(chart, (((FrameworkElement)chart).Tag as List<TradeRecord>) ?? trades);
		};
		((FrameworkElement)chart).SizeChanged += (SizeChangedEventHandler)delegate
		{
			DrawCurve(chart, (((FrameworkElement)chart).Tag as List<TradeRecord>) ?? trades);
		};
		SetRange("1M");
		return (UIElement)(object)val;
		void SetRange(string range)
		{
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Expected O, but got Unknown
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Expected O, but got Unknown
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Expected O, but got Unknown
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Expected O, but got Unknown
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Expected O, but got Unknown
			DateTime today = DateTime.Today;
			DateTime start = range switch
			{
				"1W" => today.AddDays(-7.0), 
				"1M" => today.AddMonths(-1), 
				"3M" => today.AddMonths(-3), 
				"YTD" => new DateTime(today.Year, 1, 1), 
				_ => DateTime.MinValue, 
			};
			List<TradeRecord> list = trades.Where((TradeRecord t) => (t.Closed ?? t.Opened) >= start).ToList();
			((FrameworkElement)chart).Tag = list;
			DrawCurve(chart, list);
			((Panel)labels).Children.Clear();
			DateTime dateTime = ((!(start == DateTime.MinValue)) ? start : ((list.Count > 0) ? list.Min((TradeRecord t) => t.Closed ?? t.Opened).Date : today));
			for (int num = 0; num < 5; num++)
			{
				TextBlock val2 = new TextBlock
				{
					Text = dateTime.AddDays((today - dateTime).TotalDays * (double)num / 4.0).ToString("MMM d"),
					FontSize = 11.0,
					Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
					HorizontalAlignment = (HorizontalAlignment)((num == 4) ? 2 : 0)
				};
				Grid.SetColumn((UIElement)(object)val2, num);
				((Panel)labels).Children.Add((UIElement)(object)val2);
			}
			((Panel)ranges).Children.Clear();
			string[] array = new string[5] { "1W", "1M", "3M", "YTD", "All" };
			foreach (string r in array)
			{
				Button val3 = new Button
				{
					Content = r,
					Style = (Style)((FrameworkElement)this).FindResource((object)((r == range) ? "PrimaryButton" : "OutlineButton")),
					Padding = new Thickness(11.0, 5.0, 11.0, 5.0),
					Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
				};
				((ButtonBase)val3).Click += (RoutedEventHandler)delegate
				{
					SetRange(r);
				};
				((Panel)ranges).Children.Add((UIElement)(object)val3);
			}
		}
	}

	private void DrawCurve(Canvas c, List<TradeRecord> rows)
	{
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected O, but got Unknown
		//IL_025e: Expected O, but got Unknown
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02dd: Expected O, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Expected O, but got Unknown
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected O, but got Unknown
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected O, but got Unknown
		//IL_04de: Expected O, but got Unknown
		((Panel)c).Children.Clear();
		if (((FrameworkElement)c).ActualWidth < 200.0)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)c).ActualWidth;
		double actualHeight = ((FrameworkElement)c).ActualHeight;
		double num = 68.0;
		double num2 = actualWidth - 18.0;
		double top = 14.0;
		double bottom = actualHeight - 24.0;
		List<TradeRecord> list = rows.OrderBy((TradeRecord x) => x.Closed ?? x.Opened).ToList();
		double num3 = JournalStore.Equity(CurrentAccount) - list.Sum((TradeRecord x) => x.Pnl);
		List<double> list2 = new List<double> { num3 };
		foreach (TradeRecord item in list)
		{
			num3 += item.Pnl;
			list2.Add(num3);
		}
		double min = list2.Min();
		double max = list2.Max();
		double num4 = Math.Max(10.0, (max - min) * 0.12);
		min -= num4;
		max += num4;
		for (int num5 = 0; num5 < 4; num5++)
		{
			double num6 = top + (bottom - top - 38.0) * (double)num5 / 3.0;
			Line val = new Line
			{
				X1 = num,
				Y1 = num6,
				X2 = num2,
				Y2 = num6,
				Stroke = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
				StrokeThickness = 1.0
			};
			((Panel)c).Children.Add((UIElement)(object)val);
			TextBlock val2 = new TextBlock
			{
				Text = Money(max - (max - min) * (double)num5 / 3.0),
				FontSize = 10.0,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
			};
			Canvas.SetLeft((UIElement)(object)val2, 0.0);
			Canvas.SetTop((UIElement)(object)val2, num6 - 8.0);
			((Panel)c).Children.Add((UIElement)(object)val2);
		}
		if (list.Count == 0)
		{
			TextBlock val3 = new TextBlock
			{
				Text = "Your equity curve will appear here as closed trades are recorded.",
				FontSize = 14.0,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"MutedBrush")
			};
			Canvas.SetLeft((UIElement)(object)val3, num + 18.0);
			Canvas.SetTop((UIElement)(object)val3, top + 45.0);
			((Panel)c).Children.Add((UIElement)(object)val3);
			return;
		}
		PointCollection val4 = new PointCollection();
		for (int num7 = 0; num7 < list2.Count; num7++)
		{
			val4.Add(new Point(num + (num2 - num) * (double)num7 / (double)(list2.Count - 1), Y(list2[num7])));
		}
		Polyline val5 = new Polyline
		{
			Points = val4,
			Stroke = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush"),
			StrokeThickness = 2.4,
			StrokeLineJoin = (PenLineJoin)2
		};
		((Panel)c).Children.Add((UIElement)(object)val5);
		int num8 = Math.Min(40, list.Count);
		for (int num9 = 0; num9 < num8; num9++)
		{
			int num10 = num9 * list.Count / num8;
			int num11 = Math.Max(num10 + 1, (num9 + 1) * list.Count / num8);
			double num12 = list.Skip(num10).Take(num11 - num10).Sum((TradeRecord x) => x.Pnl);
			Rectangle val6 = new Rectangle
			{
				Width = Math.Max(3.0, (num2 - num) / (double)num8 - 3.0),
				Height = Math.Clamp(Math.Abs(num12) / Math.Max(1.0, list.Sum((TradeRecord x) => Math.Abs(x.Pnl))) * 110.0, 3.0, 34.0),
				Fill = (Brush)((FrameworkElement)this).FindResource((object)((num12 >= 0.0) ? "ProfitBrush" : "LossBrush"))
			};
			Canvas.SetLeft((UIElement)(object)val6, num + (double)num9 * (num2 - num) / (double)num8);
			Canvas.SetTop((UIElement)(object)val6, bottom - ((FrameworkElement)val6).Height);
			((Panel)c).Children.Add((UIElement)(object)val6);
		}
		double Y(double n)
		{
			return bottom - (n - min) / (max - min) * (bottom - top - 38.0) - 38.0;
		}
	}

	private Border OpenTradesCard(List<TradeRecord> trades)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		Border val = Card("▣   Open trades");
		StackPanel val2 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		if (trades.Count == 0)
		{
			((Panel)val2).Children.Add((UIElement)(object)Empty("No open trades yet"));
		}
		foreach (TradeRecord item in trades.Take(4))
		{
			((Panel)val2).Children.Add((UIElement)(object)SummaryRow(item.Symbol + "   " + item.Direction + "   " + item.Lots.ToString("0.00") + " lot", Money(item.Pnl)));
		}
		Body(val, (UIElement)(object)val2);
		return val;
	}

	private Border TodayCard(List<TradeRecord> trades)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_0219: Expected O, but got Unknown
		Border obj = Card("▥   Today");
		StackPanel val = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		List<TradeRecord> list = trades.Where((TradeRecord t) => t.Closed?.Date == DateTime.Today).ToList();
		int result;
		int value = (int.TryParse(JournalStore.Get("maxTrades", "5"), out result) ? result : 5);
		double result2;
		double num = (double.TryParse(JournalStore.Get("dailyLimit", "600"), out result2) ? result2 : 600.0);
		double num2 = list.Where((TradeRecord x) => x.Pnl < 0.0).Sum((TradeRecord x) => Math.Abs(x.Pnl));
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = "Daily loss used      " + Math.Clamp(num2 / num * 100.0, 0.0, 100.0).ToString("0") + "%",
			FontSize = 13.0
		});
		ProgressBar val2 = new ProgressBar
		{
			Maximum = 100.0,
			Value = Math.Clamp(num2 / num * 100.0, 0.0, 100.0),
			Height = 10.0,
			Margin = new Thickness(0.0, 10.0, 0.0, 14.0),
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush"),
			Background = (Brush)new SolidColorBrush(Color.FromRgb((byte)232, (byte)238, (byte)248))
		};
		((Panel)val).Children.Add((UIElement)(object)val2);
		((Panel)val).Children.Add((UIElement)(object)SummaryRow("Trades taken", $"{list.Count} of {value}"));
		((Panel)val).Children.Add((UIElement)(object)Chip("●  Calm", selected: false));
		Body(obj, (UIElement)(object)val);
		return obj;
	}

	private Border RecentTradesCard(List<TradeRecord> trades)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		Border val = Card("◷   Recent trades");
		StackPanel val2 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		if (trades.Count == 0)
		{
			((Panel)val2).Children.Add((UIElement)(object)Empty("Closed trades will appear here"));
		}
		foreach (TradeRecord item in trades.Take(3))
		{
			((Panel)val2).Children.Add((UIElement)(object)SummaryRow(item.Symbol + "   " + (object)GradeBadge(item.Grade), Money(item.Pnl), positive: true));
		}
		Body(val, (UIElement)(object)val2);
		return val;
	}

	private UIElement TradesPage()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected O, but got Unknown
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Expected O, but got Unknown
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Expected O, but got Unknown
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Expected O, but got Unknown
		//IL_05d7: Expected O, but got Unknown
		Grid val = new Grid();
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		StackPanel val2 = new StackPanel
		{
			Orientation = (Orientation)0,
			Margin = new Thickness(0.0, 0.0, 0.0, 18.0)
		};
		string[] array = new string[4] { "All", "Planned", "Open", "Closed" };
		foreach (string x in array)
		{
			int value = ((x == "All") ? JournalStore.Trades().Count : JournalStore.Trades(x).Count);
			Button val3 = new Button
			{
				Content = $"{x}   {value}",
				Padding = new Thickness(13.0, 8.0, 13.0, 8.0),
				Margin = new Thickness(0.0, 0.0, 8.0, 0.0),
				Background = (Brush)(object)Brushes.Transparent,
				BorderThickness = new Thickness(0.0, 0.0, 0.0, (double)((x == tradeFilter) ? 2 : 0)),
				BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush"),
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)((x == tradeFilter) ? "BlueBrush" : "InkBrush")),
				FontSize = 14.0
			};
			((ButtonBase)val3).Click += (RoutedEventHandler)delegate
			{
				tradeFilter = x;
				ShowPage("Trades");
			};
			((Panel)val2).Children.Add((UIElement)(object)val3);
		}
		((Panel)val).Children.Add((UIElement)(object)val2);
		Grid val4 = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 16.0)
		};
		val4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		for (int num = 0; num < 4; num++)
		{
			val4.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(150.0)
			});
		}
		TextBox search = Field("Search trades", 330.0);
		((FrameworkElement)search).Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
		((Panel)val4).Children.Add((UIElement)(object)search);
		List<ComboBox> selectors = new List<ComboBox>();
		for (int num2 = 0; num2 < 4; num2++)
		{
			ComboBox val5 = new ComboBox();
			((ItemsControl)val5).ItemsSource = num2 switch
			{
				2 => new string[5] { "Grade", "A+", "A", "B", "C" }, 
				1 => new string[1] { "Strategy" }.Concat(JournalStore.Names("strategies", "name")).ToArray(), 
				0 => new string[1] { "Pair" }.Concat(JournalStore.Names("watchlist", "symbol")).ToArray(), 
				_ => new string[5] { "Date range", "Today", "7 days", "30 days", "All time" }, 
			};
			((Selector)val5).SelectedIndex = 0;
			((FrameworkElement)val5).Height = 40.0;
			((FrameworkElement)val5).Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
			((Control)val5).Padding = new Thickness(8.0, 8.0, 8.0, 8.0);
			((Control)val5).BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush");
			ComboBox val6 = val5;
			selectors.Add(val6);
			Grid.SetColumn((UIElement)(object)val6, num2 + 1);
			((Panel)val4).Children.Add((UIElement)(object)val6);
		}
		Grid.SetRow((UIElement)(object)val4, 1);
		((Panel)val).Children.Add((UIElement)(object)val4);
		UniformGrid cards = new UniformGrid
		{
			Rows = 2,
			Columns = 3
		};
		Grid.SetRow((UIElement)(object)cards, 2);
		((Panel)val).Children.Add((UIElement)(object)cards);
		((TextBoxBase)search).TextChanged += (TextChangedEventHandler)delegate
		{
			Refresh();
		};
		SelectionChangedEventHandler val7 = default(SelectionChangedEventHandler);
		foreach (ComboBox item in selectors)
		{
			SelectionChangedEventHandler obj = val7;
			if (obj == null)
			{
				SelectionChangedEventHandler val8 = delegate
				{
					Refresh();
				};
				SelectionChangedEventHandler val9 = val8;
				val7 = val8;
				obj = val9;
			}
			((Selector)item).SelectionChanged += obj;
		}
		Refresh();
		return (UIElement)(object)val;
		void Refresh()
		{
			((Panel)cards).Children.Clear();
			IEnumerable<TradeRecord> source = from tradeRecord in JournalStore.Trades()
				where tradeRecord.Account == CurrentAccount
				select tradeRecord;
			if (tradeFilter != "All")
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.State == tradeFilter);
			}
			if (!string.IsNullOrWhiteSpace(search.Text))
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.Symbol.Contains(search.Text, StringComparison.OrdinalIgnoreCase) || tradeRecord.Strategy.Contains(search.Text, StringComparison.OrdinalIgnoreCase));
			}
			string pair = ((Selector)selectors[0]).SelectedItem?.ToString() ?? "Pair";
			string strategy = ((Selector)selectors[1]).SelectedItem?.ToString() ?? "Strategy";
			string grade = ((Selector)selectors[2]).SelectedItem?.ToString() ?? "Grade";
			string? obj2 = ((Selector)selectors[3]).SelectedItem?.ToString() ?? "Date range";
			if (pair != "Pair")
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.Symbol == pair);
			}
			if (strategy != "Strategy")
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.Strategy == strategy);
			}
			if (grade != "Grade")
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.Grade == grade);
			}
			if (obj2 == "Today")
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.Opened.Date == DateTime.Today);
			}
			if (obj2 == "7 days")
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.Opened >= DateTime.Today.AddDays(-7.0));
			}
			if (obj2 == "30 days")
			{
				source = source.Where((TradeRecord tradeRecord) => tradeRecord.Opened >= DateTime.Today.AddDays(-30.0));
			}
			List<TradeRecord> list = source.ToList();
			if (list.Count == 0)
			{
				((Panel)cards).Children.Add((UIElement)(object)EmptyCard("No matching trades", "Try another filter or create a new trade."));
			}
			foreach (TradeRecord item2 in list.Take(12))
			{
				((Panel)cards).Children.Add((UIElement)(object)TradeCard(item2));
			}
		}
	}

	private Border TradeCard(TradeRecord t)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected O, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected O, but got Unknown
		//IL_0309: Expected O, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected O, but got Unknown
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Expected O, but got Unknown
		//IL_03df: Expected O, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Expected O, but got Unknown
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_0481: Expected O, but got Unknown
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected O, but got Unknown
		//IL_04b2: Expected O, but got Unknown
		Border val = new Border
		{
			Style = (Style)((FrameworkElement)this).FindResource((object)"Card"),
			Margin = new Thickness(0.0, 0.0, 14.0, 14.0),
			Cursor = Cursors.Hand
		};
		Grid val2 = new Grid();
		val2.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val2.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val2.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		val2.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		Grid val3 = new Grid();
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		((Panel)val3).Children.Add((UIElement)new TextBlock
		{
			Text = t.Symbol,
			FontSize = 18.0,
			FontWeight = FontWeights.Bold
		});
		Border val4 = Chip(t.Direction, t.Direction == "Buy");
		Grid.SetColumn((UIElement)(object)val4, 1);
		((Panel)val3).Children.Add((UIElement)(object)val4);
		Border val5 = GradeBadge(t.Grade);
		Grid.SetColumn((UIElement)(object)val5, 2);
		((FrameworkElement)val5).HorizontalAlignment = (HorizontalAlignment)2;
		((Panel)val3).Children.Add((UIElement)(object)val5);
		((Panel)val2).Children.Add((UIElement)(object)val3);
		TextBlock val6 = new TextBlock
		{
			Text = Money(t.Pnl),
			FontSize = 30.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)((t.Pnl >= 0.0) ? "ProfitBrush" : "LossBrush")),
			Margin = new Thickness(0.0, 18.0, 0.0, 10.0)
		};
		Grid.SetRow((UIElement)(object)val6, 1);
		((Panel)val2).Children.Add((UIElement)(object)val6);
		StackPanel val7 = new StackPanel
		{
			Orientation = (Orientation)0,
			VerticalAlignment = (VerticalAlignment)1
		};
		((Panel)val7).Children.Add((UIElement)new TextBlock
		{
			Text = RiskMultiple(t),
			FontSize = 12.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		((Panel)val7).Children.Add((UIElement)new Border
		{
			Width = 1.0,
			Height = 17.0,
			Background = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
			Margin = new Thickness(14.0, 0.0, 14.0, 0.0)
		});
		((Panel)val7).Children.Add((UIElement)new TextBlock
		{
			Text = (string.IsNullOrWhiteSpace(t.Strategy) ? "—" : t.Strategy),
			FontSize = 12.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		Grid.SetRow((UIElement)(object)val7, 2);
		((Panel)val2).Children.Add((UIElement)(object)val7);
		DockPanel val8 = new DockPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		((Panel)val8).Children.Add((UIElement)new TextBlock
		{
			Text = t.Opened.ToString("ddd, d MMM yyyy"),
			FontSize = 11.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		Grid.SetRow((UIElement)(object)val8, 3);
		((Panel)val2).Children.Add((UIElement)(object)val8);
		((Decorator)val).Child = (UIElement)(object)val2;
		((UIElement)val).MouseLeftButtonUp += (MouseButtonEventHandler)delegate
		{
			EditTrade(t);
		};
		return val;
	}

	private Border EmptyCard(string title, string description)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00f3: Expected O, but got Unknown
		//IL_00f4: Expected O, but got Unknown
		Border val = new Border
		{
			Style = (Style)((FrameworkElement)this).FindResource((object)"Card"),
			Margin = new Thickness(0.0, 0.0, 14.0, 14.0)
		};
		StackPanel val2 = new StackPanel();
		((Panel)val2).Children.Add((UIElement)new TextBlock
		{
			Text = title,
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold
		});
		((Panel)val2).Children.Add((UIElement)new TextBlock
		{
			Text = description,
			FontSize = 13.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		});
		((Decorator)val).Child = (UIElement)val2;
		return val;
	}

	private UIElement TradePlannerPage()
	{
		return PlannerOrCalculator(planner: true);
	}

	private UIElement CalculatorPage()
	{
		return PlannerOrCalculator(planner: false);
	}

	private UIElement LegacyPlannerOrCalculator(bool planner)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected O, but got Unknown
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Expected O, but got Unknown
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Expected O, but got Unknown
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Expected O, but got Unknown
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Expected O, but got Unknown
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Expected O, but got Unknown
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Expected O, but got Unknown
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Expected O, but got Unknown
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Expected O, but got Unknown
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Expected O, but got Unknown
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Expected O, but got Unknown
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Expected O, but got Unknown
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Expected O, but got Unknown
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Expected O, but got Unknown
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6d: Expected O, but got Unknown
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Expected O, but got Unknown
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_0947: Expected O, but got Unknown
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Expected O, but got Unknown
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Expected O, but got Unknown
		//IL_0b93: Expected O, but got Unknown
		//IL_0bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcd: Expected O, but got Unknown
		//IL_0bd2: Expected O, but got Unknown
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Expected O, but got Unknown
		//IL_0a50: Expected O, but got Unknown
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac3: Expected O, but got Unknown
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a95: Expected O, but got Unknown
		//IL_0a9a: Expected O, but got Unknown
		Grid val = new Grid();
		if (!planner)
		{
			val.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			val.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, (GridUnitType)2)
			});
			StackPanel val2 = new StackPanel
			{
				Orientation = (Orientation)0,
				Margin = new Thickness(0.0, 0.0, 0.0, 18.0)
			};
			string[] array = new string[5] { "Lot Size", "P&L", "Risk:Reward", "Pips", "Margin" };
			foreach (string text in array)
			{
				((Panel)val2).Children.Add((UIElement)(object)Chip(text, text == "Lot Size"));
			}
			((Panel)val).Children.Add((UIElement)(object)val2);
		}
		else
		{
			val.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, (GridUnitType)2)
			});
		}
		int num = ((!planner) ? 1 : 0);
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		Grid val3 = new Grid();
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		Grid.SetRow((UIElement)(object)val3, num);
		((Panel)val).Children.Add((UIElement)(object)val3);
		double defaultBalance = JournalStore.Equity(CurrentAccount);
		StackPanel symbol = InputField("Symbol", "XAUUSD");
		StackPanel direction = SelectField("Direction", new string[2] { "Buy", "Sell" }, "Buy");
		StackPanel balance = InputField("Account balance", defaultBalance.ToString("0.00"));
		StackPanel risk = InputField("Risk %", "1.0");
		StackPanel entry = InputField("Entry price", "");
		StackPanel stop = InputField("Stop loss", "");
		StackPanel target = InputField("Take profit", "");
		StackPanel lots = InputField("Lot size", "0.01");
		StackPanel contract = InputField("Contract size", JournalStore.Spec("XAUUSD", "contract", 100.0).ToString("0.##"));
		StackPanel pip = InputField("Pip size", JournalStore.Spec("XAUUSD", "pip", 0.1).ToString("0.#####"));
		StackPanel point = InputField("Point size", JournalStore.Spec("XAUUSD", "point", 0.01).ToString("0.#####"));
		StackPanel leverage = InputField("Leverage (1:x)", "100");
		StackPanel val4 = InputField("Spread / commission", "0");
		Border val5 = Card("Inputs");
		((FrameworkElement)val5).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		Grid val6 = new Grid();
		for (int j = 0; j < 7; j++)
		{
			val6.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		val6.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		val6.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		UIElement[] array2 = (UIElement[])(object)((!planner) ? new UIElement[7]
		{
			(UIElement)symbol,
			(UIElement)direction,
			(UIElement)balance,
			(UIElement)risk,
			(UIElement)entry,
			(UIElement)stop,
			(UIElement)target
		} : new UIElement[7]
		{
			(UIElement)symbol,
			(UIElement)direction,
			(UIElement)entry,
			(UIElement)stop,
			(UIElement)target,
			(UIElement)risk,
			(UIElement)balance
		});
		UIElement[] array3 = (UIElement[])(object)((!planner) ? new UIElement[7]
		{
			(UIElement)lots,
			(UIElement)contract,
			(UIElement)pip,
			(UIElement)point,
			(UIElement)leverage,
			(UIElement)val4,
			(UIElement)InputField("Pip value per lot", "Auto")
		} : new UIElement[7]
		{
			(UIElement)SelectField("Account", JournalStore.Names("accounts", "name"), CurrentAccount),
			(UIElement)SelectField("Strategy", new string[3] { "London Sweep", "NY Reversal", "Asia Range Break" }, "London Sweep"),
			(UIElement)lots,
			(UIElement)contract,
			(UIElement)pip,
			(UIElement)point,
			(UIElement)leverage
		});
		for (int k = 0; k < 7; k++)
		{
			Grid.SetColumn(array2[k], 0);
			Grid.SetColumn(array3[k], 1);
			Grid.SetRow(array2[k], k);
			Grid.SetRow(array3[k], k);
			((Panel)val6).Children.Add(array2[k]);
			((Panel)val6).Children.Add(array3[k]);
		}
		Body(val5, (UIElement)(object)val6);
		((Panel)val3).Children.Add((UIElement)(object)val5);
		Border val7 = Card(planner ? "Plan summary" : "Results");
		Grid.SetColumn((UIElement)(object)val7, 1);
		((Panel)val3).Children.Add((UIElement)(object)val7);
		StackPanel val8 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		TextBlock val9 = new TextBlock
		{
			Text = "Lot size",
			FontSize = 14.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
			HorizontalAlignment = (HorizontalAlignment)1
		};
		((Panel)val8).Children.Add((UIElement)(object)val9);
		TextBlock hero = new TextBlock
		{
			Text = "0.31",
			FontSize = 48.0,
			FontWeight = FontWeights.Bold,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush"),
			HorizontalAlignment = (HorizontalAlignment)1
		};
		((Panel)val8).Children.Add((UIElement)(object)hero);
		StackPanel resultRows = new StackPanel
		{
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		((Panel)val8).Children.Add((UIElement)(object)resultRows);
		Body(val7, (UIElement)(object)val8);
		Border val10 = (planner ? Card("☑   Setup checklist") : null);
		if (planner && val10 != null)
		{
			Grid.SetRow((UIElement)(object)val10, 1);
			Grid.SetColumnSpan((UIElement)(object)val10, 2);
			((FrameworkElement)val10).Margin = new Thickness(0.0, 16.0, 0.0, 0.0);
			((Panel)val).Children.Add((UIElement)(object)val10);
			StackPanel val11 = new StackPanel
			{
				Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
			};
			WrapPanel val12 = new WrapPanel();
			string[] source = new string[5] { "HTF bias aligned", "Liquidity swept", "CHoCH confirmed", "FVG at entry", "Inside killzone" };
			CheckBox[] boxes = ((IEnumerable<string>)source).Select((Func<string, int, CheckBox>)((string n, int num2) => new CheckBox
			{
				Content = n,
				IsChecked = (num2 < 4),
				Margin = new Thickness(0.0, 0.0, 22.0, 0.0),
				FontSize = 13.0,
				VerticalContentAlignment = (VerticalAlignment)1
			})).ToArray();
			CheckBox[] array4 = boxes;
			foreach (CheckBox val13 in array4)
			{
				((Panel)val12).Children.Add((UIElement)(object)val13);
			}
			((Panel)val11).Children.Add((UIElement)(object)val12);
			TextBlock grade = new TextBlock
			{
				Text = "Setup grade  A",
				FontSize = 15.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"ProfitBrush"),
				Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
			};
			((Panel)val11).Children.Add((UIElement)(object)grade);
			StackPanel val14 = new StackPanel
			{
				Orientation = (Orientation)0,
				HorizontalAlignment = (HorizontalAlignment)2,
				Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
			};
			((Panel)val14).Children.Add((UIElement)(object)Outline("Clear"));
			Button val15 = Primary("Save as Planned");
			((FrameworkElement)val15).Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
			((Panel)val14).Children.Add((UIElement)(object)val15);
			((Panel)val11).Children.Add((UIElement)(object)val14);
			Body(val10, (UIElement)(object)val11);
			array4 = boxes;
			RoutedEventHandler val16 = default(RoutedEventHandler);
			foreach (CheckBox obj in array4)
			{
				RoutedEventHandler obj2 = val16;
				if (obj2 == null)
				{
					RoutedEventHandler val17 = delegate
					{
						grade.Text = "Setup grade  " + Grade(boxes.Count((CheckBox x) => ((ToggleButton)x).IsChecked == true));
					};
					RoutedEventHandler val18 = val17;
					val16 = val17;
					obj2 = val18;
				}
				((ToggleButton)obj).Checked += obj2;
			}
			array4 = boxes;
			RoutedEventHandler val19 = default(RoutedEventHandler);
			foreach (CheckBox obj3 in array4)
			{
				RoutedEventHandler obj4 = val19;
				if (obj4 == null)
				{
					RoutedEventHandler val20 = delegate
					{
						grade.Text = "Setup grade  " + Grade(boxes.Count((CheckBox x) => ((ToggleButton)x).IsChecked == true));
					};
					RoutedEventHandler val18 = val20;
					val19 = val20;
					obj4 = val18;
				}
				((ToggleButton)obj3).Unchecked += obj4;
			}
			((ButtonBase)val15).Click += (RoutedEventHandler)delegate
			{
				TradeEditorWindow tradeEditorWindow = new TradeEditorWindow(new TradeRecord
				{
					Symbol = Box(symbol).Text,
					Direction = Picker(direction).Text,
					Account = CurrentAccount,
					Strategy = "London Sweep",
					Entry = Val(entry),
					Stop = Val(stop),
					Target = Val(target),
					Lots = Val(lots),
					State = "Planned",
					Checklist = boxes.Select((CheckBox b, int num2) => (((ToggleButton)b).IsChecked == true) ? (1 << num2) : 0).Sum()
				});
				((Window)tradeEditorWindow).Owner = (Window)(object)this;
				if (((Window)tradeEditorWindow).ShowDialog() == true)
				{
					ShowPage("Trades");
				}
			};
		}
		StackPanel[] array5 = (StackPanel[])(object)new StackPanel[13]
		{
			symbol, direction, balance, risk, entry, stop, target, lots, contract, pip,
			point, leverage, val4
		};
		TextChangedEventHandler val24 = default(TextChangedEventHandler);
		SelectionChangedEventHandler val28 = default(SelectionChangedEventHandler);
		foreach (StackPanel val21 in array5)
		{
			if (val21 == null)
			{
				continue;
			}
			StackPanel val22 = val21;
			TextBox val23 = ((IEnumerable)((Panel)val22).Children).OfType<TextBox>().FirstOrDefault();
			if (val23 != null)
			{
				TextChangedEventHandler obj5 = val24;
				if (obj5 == null)
				{
					TextChangedEventHandler val25 = delegate
					{
						Calc();
					};
					TextChangedEventHandler val26 = val25;
					val24 = val25;
					obj5 = val26;
				}
				((TextBoxBase)val23).TextChanged += obj5;
			}
			ComboBox val27 = ((IEnumerable)((Panel)val22).Children).OfType<ComboBox>().FirstOrDefault();
			if (val27 == null)
			{
				continue;
			}
			SelectionChangedEventHandler obj6 = val28;
			if (obj6 == null)
			{
				SelectionChangedEventHandler val29 = delegate
				{
					Calc();
				};
				SelectionChangedEventHandler val30 = val29;
				val28 = val29;
				obj6 = val30;
			}
			((Selector)val27).SelectionChanged += obj6;
		}
		((TextBoxBase)Box(symbol)).TextChanged += (TextChangedEventHandler)delegate
		{
			string text2 = Box(symbol).Text.ToUpperInvariant();
			Box(contract).Text = JournalStore.Spec(text2, "contract", text2.Contains("XAU") ? 100 : 100000).ToString("0.##");
			Box(pip).Text = JournalStore.Spec(text2, "pip", text2.Contains("XAU") ? 0.1 : (text2.Contains("JPY") ? 0.01 : 0.0001)).ToString("0.#####");
			Box(point).Text = JournalStore.Spec(text2, "point", text2.Contains("XAU") ? 0.01 : (text2.Contains("JPY") ? 0.001 : 1E-05)).ToString("0.#####");
			Calc();
		};
		Calc();
		if (!planner)
		{
			TextBlock val31 = new TextBlock
			{
				Text = "●  MT5 not connected",
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
				HorizontalAlignment = (HorizontalAlignment)2,
				Margin = new Thickness(0.0, 0.0, 0.0, 10.0)
			};
			Grid.SetRow((UIElement)(object)val31, 0);
			((Panel)val).Children.Add((UIElement)(object)val31);
		}
		return (UIElement)(object)val;
		void Calc()
		{
			string text2 = Box(symbol).Text.ToUpperInvariant();
			double num2 = Val(entry);
			double num3 = Val(stop);
			double num4 = Val(target);
			double num5 = Val(contract, JournalStore.Spec(text2, "contract", text2.Contains("XAU") ? 100 : 100000));
			double num6 = Val(pip, JournalStore.Spec(text2, "pip", text2.Contains("XAU") ? 0.1 : (text2.Contains("JPY") ? 0.01 : 0.0001)));
			double num7 = Val(point, JournalStore.Spec(text2, "point", text2.Contains("XAU") ? 0.01 : (text2.Contains("JPY") ? 0.001 : 1E-05)));
			double num8 = Val(lots, 0.01);
			double num9 = Val(risk, 1.0);
			double num10 = Val(balance, defaultBalance);
			double val32 = Val(leverage, 100.0);
			double num11 = Math.Abs(num2 - num3);
			double num12 = Math.Abs(num4 - num2);
			double num13 = num10 * num9 / 100.0;
			double num14 = ((num11 * num5 == 0.0) ? 0.0 : (num13 / (num11 * num5)));
			double v = num2 * num5 * num8 / Math.Max(1.0, val32);
			hero.Text = num14.ToString("0.00");
			((Panel)resultRows).Children.Clear();
			string[][] array6 = new string[7][]
			{
				new string[2]
				{
					"Risk",
					Money(num13)
				},
				new string[2]
				{
					"SL distance",
					$"{((num6 == 0.0) ? 0.0 : (num11 / num6)):0.0} pips · {((num7 == 0.0) ? 0.0 : (num11 / num7)):0} points"
				},
				new string[2]
				{
					"TP distance",
					$"{((num6 == 0.0) ? 0.0 : (num12 / num6)):0.0} pips · {((num7 == 0.0) ? 0.0 : (num12 / num7)):0} points"
				},
				new string[2]
				{
					"Pip value",
					Money(num8 * num5 * num6) + " per pip"
				},
				new string[2]
				{
					"Risk:Reward",
					$"1 : {((num11 == 0.0) ? 0.0 : (num12 / num11)):0.0}"
				},
				new string[2]
				{
					"Potential profit",
					Money(num12 * num5 * num8)
				},
				new string[2]
				{
					"Margin",
					Money(v)
				}
			};
			foreach (string[] array7 in array6)
			{
				((Panel)resultRows).Children.Add((UIElement)(object)SummaryRow(array7[0], array7[1]));
			}
		}
	}

	private StackPanel InputField(string label, string value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00c3: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		StackPanel val = new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 14.0, 14.0)
		};
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = label,
			FontSize = 13.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		});
		TextBox val2 = new TextBox
		{
			Text = value,
			Style = (Style)((FrameworkElement)this).FindResource((object)"FieldBox")
		};
		((Panel)val).Children.Add((UIElement)(object)val2);
		return val;
	}

	private StackPanel SelectField(string label, IEnumerable<string> items, string selected)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0117: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		StackPanel val = new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 14.0, 14.0)
		};
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = label,
			FontSize = 13.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		});
		ComboBox val2 = new ComboBox
		{
			ItemsSource = items,
			SelectedItem = selected,
			Height = 40.0,
			FontSize = 15.0,
			Padding = new Thickness(8.0, 7.0, 6.0, 7.0),
			BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush")
		};
		((Panel)val).Children.Add((UIElement)(object)val2);
		return val;
	}

	private static TextBox Box(StackPanel field)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return (TextBox)(((object)((IEnumerable)((Panel)field).Children).OfType<TextBox>().FirstOrDefault()) ?? ((object)new TextBox()));
	}

	private static ComboBox Picker(StackPanel field)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return (ComboBox)(((object)((IEnumerable)((Panel)field).Children).OfType<ComboBox>().FirstOrDefault()) ?? ((object)new ComboBox()));
	}

	private static double Val(StackPanel f, double fallback = 0.0)
	{
		if (!double.TryParse(Box(f).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return fallback;
		}
		return result;
	}

	private static string Grade(int n)
	{
		if (n < 5)
		{
			if (n < 4)
			{
				if (n < 2)
				{
					return "C";
				}
				return "B";
			}
			return "A";
		}
		return "A+";
	}

	private UIElement AnalyticsPage()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		Grid val = new Grid();
		for (int i = 0; i < 2; i++)
		{
			val.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, (GridUnitType)2)
			});
		}
		val.ColumnDefinitions.Add(new ColumnDefinition());
		val.ColumnDefinitions.Add(new ColumnDefinition());
		val.ColumnDefinitions.Add(new ColumnDefinition());
		List<TradeRecord> t = (from x in JournalStore.Trades("Closed")
			where x.Account == CurrentAccount
			select x).ToList();
		List<(string, double)> list = (from x in t
			group x by x.Strategy into g
			select (string.IsNullOrWhiteSpace(g.Key) ? "Untagged" : g.Key, (double)g.Count((TradeRecord x) => x.Pnl > 0.0) * 100.0 / (double)Math.Max(1, g.Count()))).ToList();
		List<(string, double)> list2 = (from x in t
			group x by x.Session into g
			select (Key: g.Key, (double)g.Count((TradeRecord x) => x.Pnl > 0.0) * 100.0 / (double)Math.Max(1, g.Count()))).ToList();
		List<(string, string, double)> source = new string[4] { "A+", "A", "B", "C" }.Select(delegate(string x)
		{
			List<TradeRecord> list3 = t.Where((TradeRecord z) => z.Grade == x).ToList();
			return (x, x, (list3.Count == 0) ? 0.0 : ((double)list3.Count((TradeRecord z) => z.Pnl > 0.0) * 100.0 / (double)list3.Count));
		}).ToList();
		IEnumerable<(string, double)> data;
		if (list.Count != 0)
		{
			IEnumerable<(string, double)> enumerable = list;
			data = enumerable;
		}
		else
		{
			IEnumerable<(string, double)> enumerable = new(string, double)[5]
			{
				("Liquidity Sweep", 71.0),
				("Order Block", 64.0),
				("FVG", 58.0),
				("Breaker", 55.0),
				("CHoCH", 49.0)
			};
			data = enumerable;
		}
		Border val2 = BarCard("▥   Win rate by setup", data);
		IEnumerable<(string, double)> data2;
		if (list2.Count != 0)
		{
			IEnumerable<(string, double)> enumerable = list2;
			data2 = enumerable;
		}
		else
		{
			IEnumerable<(string, double)> enumerable = new(string, double)[3]
			{
				("Asia", 44.0),
				("London", 66.0),
				("New York", 57.0)
			};
			data2 = enumerable;
		}
		Border val3 = BarCard("▣   Win rate by session", data2);
		Border val4 = BarCard("✦   Win rate by grade", source.Select(((string, string, double) x) => (x.Item1, x.Item3)).ToList(), badges: true);
		Border val5 = RowCard("☺   Emotion vs result", (from x in t
			where !string.IsNullOrWhiteSpace(x.Emotion)
			group x by x.Emotion into g
			select (Key: g.Key, Money(g.Sum((TradeRecord x) => x.Pnl)))).ToList(), new(string, string)[4]
		{
			("Calm", "+$820.00"),
			("Confident", "+$410.00"),
			("FOMO", "−$236.00"),
			("Revenge", "−$318.00")
		});
		Border val6 = RowCard("⚠   Mistakes", (from x in t.Where((TradeRecord x) => !string.IsNullOrWhiteSpace(x.Mistakes)).SelectMany((TradeRecord x) => x.Mistakes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
			group x by x into g
			select (Key: g.Key, $"{g.Count()}×     {Money(t.Where((TradeRecord x) => x.Mistakes.Contains(g.Key)).Sum((TradeRecord x) => x.Pnl))}")).ToList(), new(string, string)[3]
		{
			("Moved stop loss", "5×     −$184.20"),
			("Entered early", "4×     −$132.00"),
			("Oversized", "2×     −$96.50")
		});
		Border val7 = HistogramCard("◔   R-multiple distribution");
		Border[] array = (Border[])(object)new Border[6] { val2, val3, val4, val5, val6, val7 };
		for (int num = 0; num < array.Length; num++)
		{
			Grid.SetColumn((UIElement)(object)array[num], num % 3);
			Grid.SetRow((UIElement)(object)array[num], num / 3);
			((FrameworkElement)array[num]).Margin = new Thickness(0.0, 0.0, (double)((num % 3 != 2) ? 14 : 0), (double)((num < 3) ? 14 : 0));
			((Panel)val).Children.Add((UIElement)(object)array[num]);
		}
		return (UIElement)(object)val;
	}

	private Border BarCard(string title, IEnumerable<(string, double)> data, bool badges = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		Border val = Card(title);
		StackPanel val2 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		foreach (var datum in data)
		{
			string item = datum.Item1;
			double item2 = datum.Item2;
			Grid val3 = new Grid
			{
				Margin = new Thickness(0.0, 8.0, 0.0, 8.0)
			};
			val3.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(105.0)
			});
			val3.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			});
			val3.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(44.0)
			});
			TextBlock val4 = new TextBlock
			{
				Text = item,
				FontSize = 12.0,
				VerticalAlignment = (VerticalAlignment)1
			};
			((Panel)val3).Children.Add((UIElement)(object)val4);
			ProgressBar val5 = new ProgressBar
			{
				Minimum = 0.0,
				Maximum = 100.0,
				Value = Math.Clamp(item2, 0.0, 100.0),
				Height = 10.0,
				VerticalAlignment = (VerticalAlignment)1,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush"),
				Background = (Brush)new SolidColorBrush(Color.FromRgb((byte)232, (byte)238, (byte)248)),
				BorderThickness = new Thickness(0.0)
			};
			Grid.SetColumn((UIElement)(object)val5, 1);
			((Panel)val3).Children.Add((UIElement)(object)val5);
			TextBlock val6 = new TextBlock
			{
				Text = $"{item2:0}%",
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold,
				HorizontalAlignment = (HorizontalAlignment)2
			};
			Grid.SetColumn((UIElement)(object)val6, 2);
			((Panel)val3).Children.Add((UIElement)(object)val6);
			((Panel)val2).Children.Add((UIElement)(object)val3);
		}
		Body(val, (UIElement)(object)val2);
		return val;
	}

	private Border RowCard(string title, List<(string, string)> rows, (string, string)[] fallback)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Border val = Card(title);
		StackPanel val2 = new StackPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		IEnumerable<(string, string)> enumerable2;
		if (rows.Count != 0)
		{
			IEnumerable<(string, string)> enumerable = rows;
			enumerable2 = enumerable;
		}
		else
		{
			IEnumerable<(string, string)> enumerable = fallback;
			enumerable2 = enumerable;
		}
		foreach (var item3 in enumerable2)
		{
			string item = item3.Item1;
			string item2 = item3.Item2;
			Border val3 = SummaryRow(item, item2);
			((FrameworkElement)val3).Margin = new Thickness(0.0, 0.0, 0.0, 7.0);
			((Panel)val2).Children.Add((UIElement)(object)val3);
		}
		Body(val, (UIElement)(object)val2);
		return val;
	}

	private Border HistogramCard(string title)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		//IL_01f1: Expected O, but got Unknown
		Border val = Card(title);
		Grid val2 = new Grid
		{
			Height = 185.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0),
			VerticalAlignment = (VerticalAlignment)2
		};
		string[] array = new string[7] { "-2R", "-1R", "0R", "+1R", "+2R", "+3R", "+4R" };
		double[] array2 = new double[7] { 18.0, 24.0, 34.0, 82.0, 58.0, 34.0, 18.0 };
		UniformGrid val3 = new UniformGrid
		{
			Rows = 1,
			Columns = 7,
			VerticalAlignment = (VerticalAlignment)2
		};
		for (int i = 0; i < 7; i++)
		{
			StackPanel val4 = new StackPanel
			{
				VerticalAlignment = (VerticalAlignment)2,
				Margin = new Thickness(3.0, 0.0, 3.0, 0.0)
			};
			((Panel)val4).Children.Add((UIElement)new Border
			{
				Height = array2[i] * 1.35,
				Background = (Brush)new SolidColorBrush(Color.FromRgb((byte)18, (byte)183, (byte)106)),
				CornerRadius = new CornerRadius(3.0, 3.0, 0.0, 0.0),
				VerticalAlignment = (VerticalAlignment)2
			});
			((Panel)val4).Children.Add((UIElement)new TextBlock
			{
				Text = array[i],
				FontSize = 10.0,
				HorizontalAlignment = (HorizontalAlignment)1,
				Margin = new Thickness(0.0, 7.0, 0.0, 0.0),
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
			});
			((Panel)val3).Children.Add((UIElement)(object)val4);
		}
		((Panel)val2).Children.Add((UIElement)(object)val3);
		Body(val, (UIElement)(object)val2);
		return val;
	}

	private UIElement CalendarPage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Expected O, but got Unknown
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Expected O, but got Unknown
		//IL_057f: Expected O, but got Unknown
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Expected O, but got Unknown
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected O, but got Unknown
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected O, but got Unknown
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected O, but got Unknown
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected O, but got Unknown
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Expected O, but got Unknown
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected O, but got Unknown
		Grid val = new Grid();
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(2.0, (GridUnitType)2)
		});
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		DateTime today = DateTime.Today;
		Border val2 = Card(today.ToString("MMMM yyyy"));
		((FrameworkElement)val2).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		Grid.SetColumn((UIElement)(object)val2, 0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		UniformGrid val3 = new UniformGrid
		{
			Rows = 6,
			Columns = 7,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		string[] array = new string[7] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
		foreach (string text in array)
		{
			((Panel)val3).Children.Add((UIElement)new TextBlock
			{
				Text = text,
				FontSize = 12.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
				HorizontalAlignment = (HorizontalAlignment)1,
				VerticalAlignment = (VerticalAlignment)1
			});
		}
		int num = (int)(new DateTime(today.Year, today.Month, 1).DayOfWeek + 6) % 7;
		for (int j = 0; j < 35; j++)
		{
			int num2 = j - num + 1;
			Border val4 = new Border
			{
				BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
				BorderThickness = new Thickness(0.5),
				Margin = new Thickness(1.0),
				Padding = new Thickness(7.0),
				CornerRadius = new CornerRadius(5.0),
				Background = (Brush)(object)Brushes.White
			};
			if (num2 >= 1 && num2 <= DateTime.DaysInMonth(today.Year, today.Month))
			{
				DateTime date = new DateTime(today.Year, today.Month, num2);
				List<TradeRecord> list = JournalStore.Trades("Closed").Where(delegate(TradeRecord t)
				{
					if (t.Account == CurrentAccount)
					{
						DateTime? closed = t.Closed;
						if (!closed.HasValue)
						{
							return false;
						}
						return closed.GetValueOrDefault().Date == date;
					}
					return false;
				}).ToList();
				if (list.Count > 0)
				{
					val4.Background = (Brush)new SolidColorBrush((list.Sum((TradeRecord x) => x.Pnl) >= 0.0) ? Color.FromRgb((byte)231, (byte)248, (byte)239) : Color.FromRgb((byte)254, (byte)236, (byte)235));
				}
				if (date == DateTime.Today)
				{
					val4.BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush");
					val4.BorderThickness = new Thickness(2.0);
				}
				StackPanel val5 = new StackPanel();
				((Panel)val5).Children.Add((UIElement)new TextBlock
				{
					Text = num2.ToString(),
					FontSize = 13.0,
					FontWeight = FontWeights.SemiBold
				});
				if (list.Count > 0)
				{
					((Panel)val5).Children.Add((UIElement)new TextBlock
					{
						Text = Money(list.Sum((TradeRecord x) => x.Pnl)),
						FontSize = 10.0,
						Foreground = (Brush)((FrameworkElement)this).FindResource((object)((list.Sum((TradeRecord x) => x.Pnl) >= 0.0) ? "ProfitBrush" : "LossBrush")),
						Margin = new Thickness(0.0, 9.0, 0.0, 0.0)
					});
				}
				((Decorator)val4).Child = (UIElement)(object)val5;
			}
			((Panel)val3).Children.Add((UIElement)(object)val4);
		}
		Body(val2, (UIElement)(object)val3);
		Border val6 = Card("Daily review");
		Grid.SetColumn((UIElement)(object)val6, 1);
		((Panel)val).Children.Add((UIElement)(object)val6);
		StackPanel val7 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		List<TradeRecord> list2 = (from x in JournalStore.Trades()
			where x.Closed?.Date == DateTime.Today && x.Account == CurrentAccount
			select x).ToList();
		((Panel)val7).Children.Add((UIElement)new TextBlock
		{
			Text = DateTime.Today.ToString("ddd, d MMM yyyy"),
			FontSize = 13.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		((Panel)val7).Children.Add((UIElement)new TextBlock
		{
			Text = $"Trades today: {list2.Count} · P&L {Money(list2.Sum((TradeRecord x) => x.Pnl))}",
			Margin = new Thickness(0.0, 8.0, 0.0, 12.0),
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold
		});
		ReviewText(val7, "What went well", "well");
		ReviewText(val7, "Biggest mistake", "mistake");
		ReviewText(val7, "Tomorrow's focus", "focus");
		Button val8 = Primary("Save review");
		((FrameworkElement)val8).Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		((ButtonBase)val8).Click += (RoutedEventHandler)delegate
		{
			SaveReview("", "", "");
		};
		((Panel)val7).Children.Add((UIElement)(object)val8);
		Body(val6, (UIElement)(object)val7);
		return (UIElement)(object)val;
	}

	private RichTextBox ReviewText(StackPanel parent, string label, string key)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e1: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		RichTextBox val = new RichTextBox
		{
			Height = 87.0,
			Margin = new Thickness(0.0, 5.0, 0.0, 8.0),
			FontSize = 13.0,
			BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(9.0),
			Tag = key,
			VerticalScrollBarVisibility = (ScrollBarVisibility)1
		};
		StackPanel val2 = new StackPanel();
		((Panel)val2).Children.Add((UIElement)new TextBlock
		{
			Text = label,
			FontSize = 12.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		((Panel)val2).Children.Add((UIElement)(object)val);
		((Panel)parent).Children.Add((UIElement)(object)val2);
		using SqliteConnection sqliteConnection = JournalStore.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "SELECT " + key + " FROM reviews WHERE day=$d";
		sqliteCommand.Parameters.AddWithValue("$d", DateTime.Today.ToString("yyyy-MM-dd"));
		string text = sqliteCommand.ExecuteScalar()?.ToString();
		if (!string.IsNullOrWhiteSpace(text))
		{
			((TextElementCollection<Block>)(object)val.Document.Blocks).Add((Block)new Paragraph((Inline)new Run(text)));
		}
		return val;
	}

	private void SaveReview(string well, string mistake, string focus)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		foreach (RichTextBox item in FindVisualChildren<RichTextBox>((DependencyObject)(object)PageContent))
		{
			if (((FrameworkElement)item).Tag?.ToString() == "well")
			{
				well = new TextRange(item.Document.ContentStart, item.Document.ContentEnd).Text.Trim();
			}
			if (((FrameworkElement)item).Tag?.ToString() == "mistake")
			{
				mistake = new TextRange(item.Document.ContentStart, item.Document.ContentEnd).Text.Trim();
			}
			if (((FrameworkElement)item).Tag?.ToString() == "focus")
			{
				focus = new TextRange(item.Document.ContentStart, item.Document.ContentEnd).Text.Trim();
			}
		}
		using SqliteConnection sqliteConnection = JournalStore.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "INSERT INTO reviews(day,well,mistake,focus) VALUES($d,$w,$m,$f) ON CONFLICT(day) DO UPDATE SET well=$w,mistake=$m,focus=$f";
		sqliteCommand.Parameters.AddWithValue("$d", DateTime.Today.ToString("yyyy-MM-dd"));
		sqliteCommand.Parameters.AddWithValue("$w", well);
		sqliteCommand.Parameters.AddWithValue("$m", mistake);
		sqliteCommand.Parameters.AddWithValue("$f", focus);
		sqliteCommand.ExecuteNonQuery();
		MessageBox.Show("Daily review saved.", "Saved");
	}

	private UIElement StrategiesPage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected O, but got Unknown
		Grid val = new Grid();
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(330.0)
		});
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		Border val2 = Card("Strategies");
		((FrameworkElement)val2).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		Grid.SetColumn((UIElement)(object)val2, 0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		StackPanel val3 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		foreach (string n in JournalStore.Names("strategies", "name"))
		{
			Button val4 = Outline(n);
			((Control)val4).HorizontalContentAlignment = (HorizontalAlignment)0;
			((FrameworkElement)val4).Margin = new Thickness(0.0, 0.0, 0.0, 9.0);
			((FrameworkElement)val4).Height = 52.0;
			((ButtonBase)val4).Click += (RoutedEventHandler)delegate
			{
				ShowStrategy(n);
			};
			((Panel)val3).Children.Add((UIElement)(object)val4);
		}
		Button val5 = Primary("＋ New strategy");
		((FrameworkElement)val5).Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		((ButtonBase)val5).Click += (RoutedEventHandler)delegate
		{
			string text = PromptWindow("New strategy", "Strategy name");
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			using SqliteConnection sqliteConnection = JournalStore.Open();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "INSERT OR IGNORE INTO strategies(name,state,rules,notes) VALUES($n,'Active','','')";
			sqliteCommand.Parameters.AddWithValue("$n", text.Trim());
			sqliteCommand.ExecuteNonQuery();
			ShowPage("Strategies");
		};
		((Panel)val3).Children.Add((UIElement)(object)val5);
		Body(val2, (UIElement)(object)val3);
		Border val6 = Card("London Sweep");
		Grid.SetColumn((UIElement)(object)val6, 1);
		((Panel)val).Children.Add((UIElement)(object)val6);
		StackPanel val7 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Body(val6, (UIElement)(object)val7);
		PopulateStrategyDetail(val7, "London Sweep");
		return (UIElement)(object)val;
	}

	private void ShowStrategy(string name)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		if (((Panel)PageContent).Children.Count != 0)
		{
			Border obj = ((IEnumerable)((Panel)(Grid)((Panel)PageContent).Children[0]).Children).OfType<Border>().First((Border x) => Grid.GetColumn((UIElement)(object)x) == 1);
			Grid val = new Grid();
			val.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			val.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, (GridUnitType)2)
			});
			((Panel)val).Children.Add((UIElement)new TextBlock
			{
				Text = name,
				FontSize = 17.0,
				FontWeight = FontWeights.SemiBold
			});
			StackPanel val2 = new StackPanel
			{
				Margin = new Thickness(0.0, 42.0, 0.0, 0.0)
			};
			Grid.SetRow((UIElement)(object)val2, 1);
			((Panel)val).Children.Add((UIElement)(object)val2);
			((Decorator)obj).Child = (UIElement)(object)val;
			PopulateStrategyDetail(val2, name);
		}
	}

	private void PopulateStrategyDetail(StackPanel host, string name)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Expected O, but got Unknown
		//IL_0314: Expected O, but got Unknown
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected O, but got Unknown
		//IL_0366: Expected O, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Expected O, but got Unknown
		//IL_03da: Expected O, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Expected O, but got Unknown
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Expected O, but got Unknown
		((Panel)host).Children.Clear();
		string text = "";
		string text2 = "";
		using (SqliteConnection sqliteConnection = JournalStore.Open())
		{
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "SELECT state,rules,notes FROM strategies WHERE name=$n";
			sqliteCommand.Parameters.AddWithValue("$n", name);
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			if (sqliteDataReader.Read())
			{
				sqliteDataReader.GetString(0);
				text = sqliteDataReader.GetString(1);
				text2 = sqliteDataReader.GetString(2);
			}
		}
		List<TradeRecord> list = (from x in JournalStore.Trades("Closed")
			where x.Strategy == name
			select x).ToList();
		UniformGrid val = new UniformGrid
		{
			Columns = 4,
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
		};
		(string, string)[] array = new(string, string)[4]
		{
			("Trades", list.Count.ToString()),
			("Win rate", ((list.Count == 0) ? 0.0 : ((double)list.Count((TradeRecord x) => x.Pnl > 0.0) * 100.0 / (double)list.Count)).ToString("0") + "%"),
			("Average R", AvgR(list)),
			("Expectancy", (list.Count == 0) ? "—" : Money(list.Average((TradeRecord x) => x.Pnl)))
		};
		for (int num = 0; num < array.Length; num++)
		{
			var (title, value) = array[num];
			((Panel)val).Children.Add((UIElement)(object)Kpi(title, value, "", null));
		}
		((Panel)host).Children.Add((UIElement)(object)val);
		((Panel)host).Children.Add((UIElement)new TextBlock
		{
			Text = "Rules checklist",
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold
		});
		TextBox rulesBox = new TextBox
		{
			Text = text,
			AcceptsReturn = true,
			Height = 130.0,
			Margin = new Thickness(0.0, 8.0, 0.0, 14.0),
			Padding = new Thickness(10.0),
			BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush")
		};
		((Panel)host).Children.Add((UIElement)(object)rulesBox);
		((Panel)host).Children.Add((UIElement)new TextBlock
		{
			Text = "Notes",
			FontSize = 13.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		RichTextBox notesBox = new RichTextBox
		{
			Height = 100.0,
			Margin = new Thickness(0.0, 6.0, 0.0, 12.0),
			Padding = new Thickness(8.0),
			BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush")
		};
		if (!string.IsNullOrWhiteSpace(text2))
		{
			((TextElementCollection<Block>)(object)notesBox.Document.Blocks).Add((Block)new Paragraph((Inline)new Run(text2)));
		}
		((Panel)host).Children.Add((UIElement)(object)notesBox);
		Button val2 = Primary("Save strategy");
		((FrameworkElement)val2).HorizontalAlignment = (HorizontalAlignment)0;
		((ButtonBase)val2).Click += (RoutedEventHandler)delegate
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			using SqliteConnection sqliteConnection2 = JournalStore.Open();
			using SqliteCommand sqliteCommand2 = sqliteConnection2.CreateCommand();
			sqliteCommand2.CommandText = "UPDATE strategies SET state='Active',rules=$r,notes=$n WHERE name=$name";
			sqliteCommand2.Parameters.AddWithValue("$r", rulesBox.Text);
			sqliteCommand2.Parameters.AddWithValue("$n", new TextRange(notesBox.Document.ContentStart, notesBox.Document.ContentEnd).Text.Trim());
			sqliteCommand2.Parameters.AddWithValue("$name", name);
			sqliteCommand2.ExecuteNonQuery();
			MessageBox.Show("Strategy saved.");
		};
		((Panel)host).Children.Add((UIElement)(object)val2);
	}

	private UIElement LegacyWatchlistPage()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected O, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Expected O, but got Unknown
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Expected O, but got Unknown
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Expected O, but got Unknown
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Expected O, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Expected O, but got Unknown
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Expected O, but got Unknown
		//IL_0564: Expected O, but got Unknown
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Expected O, but got Unknown
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected O, but got Unknown
		Grid val = new Grid();
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(2.0, (GridUnitType)2)
		});
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		Border val2 = Card("Watchlist");
		((FrameworkElement)val2).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		Grid.SetColumn((UIElement)(object)val2, 0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		StackPanel val3 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Grid val4 = new Grid();
		val4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		val4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(90.0)
		});
		TextBox field = Field("Add symbol, e.g. XAUUSD, NVDA, OGDC", 360.0);
		((Panel)val4).Children.Add((UIElement)(object)field);
		Button val5 = Primary("Add");
		Grid.SetColumn((UIElement)(object)val5, 1);
		((Panel)val4).Children.Add((UIElement)(object)val5);
		((Panel)val3).Children.Add((UIElement)(object)val4);
		((Panel)val3).Children.Add((UIElement)new TextBlock
		{
			Text = "Symbol                         Price                           Change",
			FontSize = 12.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
			Margin = new Thickness(0.0, 18.0, 0.0, 8.0)
		});
		StackPanel val6 = new StackPanel();
		foreach (string s in JournalStore.Names("watchlist", "symbol"))
		{
			MarketQuote marketQuote = MarketData.Get(s);
			Border val7 = SummaryRow(s, (marketQuote == null) ? "Connecting…" : (marketQuote.Mid.ToString("N2", CultureInfo.InvariantCulture) + "     " + ((marketQuote.ChangePercent >= 0.0) ? "+" : "") + marketQuote.ChangePercent.ToString("0.00") + "%"));
			((FrameworkElement)val7).Tag = s;
			((FrameworkElement)val7).ToolTip = ((marketQuote == null) ? "Waiting for the live quote feed" : $"{marketQuote.Source} · {marketQuote.Timestamp.ToLocalTime():g} · {(marketQuote.Stale ? "Last known quote" : marketQuote.MarketState)}");
			((UIElement)val7).MouseRightButtonUp += (MouseButtonEventHandler)delegate
			{
				using SqliteConnection sqliteConnection = JournalStore.Open();
				using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
				sqliteCommand.CommandText = "DELETE FROM watchlist WHERE symbol=$s";
				sqliteCommand.Parameters.AddWithValue("$s", s);
				sqliteCommand.ExecuteNonQuery();
				ShowPage("Watchlist");
			};
			((Panel)val6).Children.Add((UIElement)(object)val7);
		}
		((Panel)val3).Children.Add((UIElement)(object)val6);
		Body(val2, (UIElement)(object)val3);
		((ButtonBase)val5).Click += (RoutedEventHandler)delegate
		{
			string text = field.Text.Trim().ToUpperInvariant();
			if (text.Length == 0)
			{
				return;
			}
			using SqliteConnection sqliteConnection = JournalStore.Open();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "INSERT OR IGNORE INTO watchlist(symbol) VALUES($s)";
			sqliteCommand.Parameters.AddWithValue("$s", text);
			sqliteCommand.ExecuteNonQuery();
			quoteLabels.Clear();
			((Panel)Ticker).Children.Clear();
			BuildTicker();
			RefreshQuotes();
			ShowPage("Watchlist");
		};
		StackPanel val8 = new StackPanel();
		Grid.SetColumn((UIElement)(object)val8, 1);
		((Panel)val).Children.Add((UIElement)(object)val8);
		Border val9 = Card("XAUUSD");
		((FrameworkElement)val9).Margin = new Thickness(0.0, 0.0, 0.0, 14.0);
		Grid val10 = new Grid
		{
			Height = 225.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		((Panel)val10).Children.Add((UIElement)new TextBlock
		{
			Text = "Quote provider not connected",
			FontSize = 13.0,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
			HorizontalAlignment = (HorizontalAlignment)1,
			VerticalAlignment = (VerticalAlignment)1
		});
		Body(val9, (UIElement)(object)val10);
		((Panel)val8).Children.Add((UIElement)(object)val9);
		Border val11 = Card("Price alerts");
		StackPanel val12 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		((Panel)val12).Children.Add((UIElement)new TextBlock
		{
			Text = "Quotes unavailable until a data provider is connected.",
			TextWrapping = (TextWrapping)2,
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		Button val13 = Outline("＋ New alert");
		((FrameworkElement)val13).Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
		object obj = _003C_003Ec._003C_003E9__87_1;
		if (obj == null)
		{
			RoutedEventHandler val14 = delegate
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				MessageBox.Show("Price alert thresholds can be saved once a live price source is connected.", "Price alerts");
			};
			_003C_003Ec._003C_003E9__87_1 = val14;
			obj = (object)val14;
		}
		((ButtonBase)val13).Click += (RoutedEventHandler)obj;
		((Panel)val12).Children.Add((UIElement)(object)val13);
		Body(val11, (UIElement)(object)val12);
		((Panel)val8).Children.Add((UIElement)(object)val11);
		return (UIElement)(object)val;
	}

	private UIElement RiskPage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected O, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected O, but got Unknown
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Expected O, but got Unknown
		//IL_042f: Expected O, but got Unknown
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Expected O, but got Unknown
		//IL_0598: Expected O, but got Unknown
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Expected O, but got Unknown
		Grid val = new Grid();
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		UniformGrid val2 = new UniformGrid
		{
			Rows = 1,
			Columns = 3,
			Margin = new Thickness(0.0, 0.0, 0.0, 16.0)
		};
		List<TradeRecord> list = (from x in JournalStore.Trades()
			where x.Account == CurrentAccount && x.Closed?.Date == DateTime.Today
			select x).ToList();
		double num = list.Where((TradeRecord x) => x.Pnl < 0.0).Sum((TradeRecord x) => Math.Abs(x.Pnl));
		double result;
		double num2 = (double.TryParse(JournalStore.Get("dailyLimit", "600"), out result) ? result : 600.0);
		int result2;
		int value = (int.TryParse(JournalStore.Get("maxTrades", "5"), out result2) ? result2 : 5);
		((Panel)val2).Children.Add((UIElement)(object)Kpi("Daily loss limit", $"${num:N2} of ${num2:N2} used", $"{((num2 == 0.0) ? 0.0 : (num / num2 * 100.0)):0}%", null));
		((Panel)val2).Children.Add((UIElement)(object)Kpi("Trades today", $"{list.Count} of {value}", "Max trades", null));
		((Panel)val2).Children.Add((UIElement)(object)Kpi("Tilt status", (list.TakeLast(3).All((TradeRecord x) => x.Pnl < 0.0) && list.Count >= 3) ? "Pause" : "Calm", $"{list.AsEnumerable().Reverse().TakeWhile((TradeRecord x) => x.Pnl < 0.0).Count()} losses in a row", (Brush)((FrameworkElement)this).FindResource((object)"ProfitBrush")));
		((Panel)val).Children.Add((UIElement)(object)val2);
		Grid val3 = new Grid();
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		val3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		Grid.SetRow((UIElement)(object)val3, 1);
		((Panel)val).Children.Add((UIElement)(object)val3);
		Border val4 = Card("Prop challenge");
		((FrameworkElement)val4).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		Grid.SetColumn((UIElement)(object)val4, 0);
		((Panel)val3).Children.Add((UIElement)(object)val4);
		StackPanel val5 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		((Panel)val5).Children.Add((UIElement)new TextBlock
		{
			Text = "50K Phase 1",
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
		});
		(string, string, double)[] array = new(string, string, double)[5]
		{
			("Profit target", "5.2% of 8%", 65.0),
			("Daily drawdown", "1.2% of 5%", 24.0),
			("Max drawdown", "3.1% of 10%", 31.0),
			("Trading days", "6 of 5 minimum", 80.0),
			("Consistency", "31% of 40% limit", 78.0)
		};
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			(string, string, double) tuple = array[num3];
			((Panel)val5).Children.Add((UIElement)(object)SummaryRow(tuple.Item1, tuple.Item2));
			((Panel)val5).Children.Add((UIElement)new ProgressBar
			{
				Minimum = 0.0,
				Maximum = 100.0,
				Value = tuple.Item3,
				Height = 8.0,
				Margin = new Thickness(0.0, 5.0, 0.0, 9.0),
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush")
			});
		}
		Button val6 = Outline("＋ Edit rules");
		((FrameworkElement)val6).HorizontalAlignment = (HorizontalAlignment)0;
		((ButtonBase)val6).Click += (RoutedEventHandler)delegate
		{
			EditRiskRules();
		};
		((Panel)val5).Children.Add((UIElement)(object)val6);
		Body(val4, (UIElement)(object)val5);
		Border val7 = Card("Equity vs drawdown floor");
		Grid.SetColumn((UIElement)(object)val7, 1);
		((Panel)val3).Children.Add((UIElement)(object)val7);
		Body(val7, EquityChart((from x in JournalStore.Trades("Closed")
			where x.Account == CurrentAccount
			select x).ToList()));
		return (UIElement)(object)val;
	}

	private void EditRiskRules()
	{
		if (double.TryParse(PromptWindow("Daily loss limit", "USD limit"), out var result))
		{
			JournalStore.Set("dailyLimit", result.ToString(CultureInfo.InvariantCulture));
		}
		if (int.TryParse(PromptWindow("Maximum trades per day", "Trade limit"), out var result2))
		{
			JournalStore.Set("maxTrades", result2.ToString());
		}
		ShowPage("Risk & Prop");
	}

	private UIElement AccountsPage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Expected O, but got Unknown
		Grid val = new Grid();
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		List<string> list = JournalStore.Names("accounts", "name");
		UniformGrid val2 = new UniformGrid
		{
			Rows = 1,
			Columns = Math.Max(1, list.Count),
			Margin = new Thickness(0.0, 0.0, 0.0, 16.0)
		};
		foreach (string n in list)
		{
			double v = (from x in JournalStore.Trades("Closed")
				where x.Account == n
				select x).Sum((TradeRecord x) => x.Pnl);
			((Panel)val2).Children.Add((UIElement)(object)Kpi(n + " account", Amount(JournalStore.Equity(n)), "P&L  " + Money(v), (n == CurrentAccount) ? ((Brush)((FrameworkElement)this).FindResource((object)"BlueBrush")) : ((Brush)null)));
		}
		((Panel)val).Children.Add((UIElement)(object)val2);
		Grid val3 = new Grid();
		val3.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		val3.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		Grid.SetRow((UIElement)(object)val3, 1);
		((Panel)val).Children.Add((UIElement)(object)val3);
		Border val4 = Card("Balance curve");
		Grid.SetRow((UIElement)(object)val4, 0);
		((Panel)val3).Children.Add((UIElement)(object)val4);
		Body(val4, EquityChart((from x in JournalStore.Trades("Closed")
			where x.Account == CurrentAccount
			select x).ToList()));
		Border val5 = Card("Deposits and withdrawals");
		Grid.SetRow((UIElement)(object)val5, 1);
		((Panel)val3).Children.Add((UIElement)(object)val5);
		StackPanel val6 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		using (SqliteConnection sqliteConnection = JournalStore.Open())
		{
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "SELECT day,type,amount,note FROM flows WHERE account=$a ORDER BY day DESC LIMIT 10";
			sqliteCommand.Parameters.AddWithValue("$a", CurrentAccount);
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				((Panel)val6).Children.Add((UIElement)(object)SummaryRow(sqliteDataReader.GetString(0) + "   " + sqliteDataReader.GetString(1), Money(sqliteDataReader.GetDouble(2)) + "   " + sqliteDataReader.GetString(3)));
			}
		}
		Button val7 = Primary("＋ Add deposit or withdrawal");
		((FrameworkElement)val7).Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		((FrameworkElement)val7).HorizontalAlignment = (HorizontalAlignment)0;
		((ButtonBase)val7).Click += (RoutedEventHandler)delegate
		{
			if (double.TryParse(PromptWindow("Amount (positive deposit, negative withdrawal)", "USD amount"), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				string note = PromptWindow("Note", "Optional note") ?? "";
				JournalStore.SaveFlow(CurrentAccount, result, note);
				ShowPage("Accounts");
			}
		};
		((Panel)val6).Children.Add((UIElement)(object)val7);
		Body(val5, (UIElement)(object)val6);
		return (UIElement)(object)val;
	}

	private UIElement MarketPage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected O, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected O, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected O, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected O, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected O, but got Unknown
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected O, but got Unknown
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected O, but got Unknown
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Expected O, but got Unknown
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Expected O, but got Unknown
		Grid val = new Grid();
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)0)
		});
		val.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		Border val2 = Card("Session clock (PKT)");
		((FrameworkElement)val2).Margin = new Thickness(0.0, 0.0, 0.0, 16.0);
		Grid val3 = new Grid
		{
			Height = 210.0,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		val3.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, (GridUnitType)2)
		});
		val3.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		Grid val4 = new Grid
		{
			Margin = new Thickness(0.0, 15.0, 0.0, 4.0)
		};
		for (int i = 0; i <= 12; i++)
		{
			val4.ColumnDefinitions.Add(new ColumnDefinition());
		}
		for (int j = 0; j < 24; j += 2)
		{
			TextBlock val5 = new TextBlock
			{
				Text = DateTime.Today.AddHours(j).ToString("h tt"),
				FontSize = 10.0,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
				HorizontalAlignment = (HorizontalAlignment)0
			};
			Grid.SetColumn((UIElement)(object)val5, j / 2);
			((Panel)val4).Children.Add((UIElement)(object)val5);
		}
		Grid.SetRow((UIElement)(object)val4, 0);
		((Panel)val3).Children.Add((UIElement)(object)val4);
		StackPanel val6 = new StackPanel
		{
			Margin = new Thickness(0.0, 30.0, 0.0, 0.0)
		};
		(string, int, int, string)[] array = new(string, int, int, string)[3]
		{
			("Asia", 0, 8, "#E7F8EF"),
			("London", 6, 9, "#FEECEB"),
			("New York", 12, 9, "#EAF1FF")
		};
		for (int k = 0; k < array.Length; k++)
		{
			(string, int, int, string) tuple = array[k];
			Grid val7 = new Grid
			{
				Height = 28.0,
				Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
			};
			val7.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength((double)tuple.Item2, (GridUnitType)2)
			});
			val7.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength((double)tuple.Item3, (GridUnitType)2)
			});
			val7.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength((double)(24 - tuple.Item2 - tuple.Item3), (GridUnitType)2)
			});
			Border val8 = new Border
			{
				Background = (Brush)((TypeConverter)new BrushConverter()).ConvertFromString(tuple.Item4),
				CornerRadius = new CornerRadius(6.0)
			};
			Grid.SetColumn((UIElement)(object)val8, 1);
			((Panel)val7).Children.Add((UIElement)(object)val8);
			TextBlock val9 = new TextBlock
			{
				Text = tuple.Item1,
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = (VerticalAlignment)1,
				Margin = new Thickness(10.0, 0.0, 0.0, 0.0)
			};
			Grid.SetColumn((UIElement)(object)val9, 1);
			((Panel)val7).Children.Add((UIElement)(object)val9);
			((Panel)val6).Children.Add((UIElement)(object)val7);
		}
		Grid.SetRow((UIElement)(object)val6, 0);
		((Panel)val3).Children.Add((UIElement)(object)val6);
		TextBlock val10 = new TextBlock
		{
			Text = "now  ·  " + DateTime.Now.ToString("h:mm tt"),
			Foreground = (Brush)((FrameworkElement)this).FindResource((object)"BlueBrush"),
			FontSize = 12.0,
			HorizontalAlignment = (HorizontalAlignment)1
		};
		Grid.SetRow((UIElement)(object)val10, 1);
		((Panel)val3).Children.Add((UIElement)(object)val10);
		Body(val2, (UIElement)(object)val3);
		((Panel)val).Children.Add((UIElement)(object)val2);
		Border val11 = Card("Economic calendar");
		Grid.SetRow((UIElement)(object)val11, 1);
		((Panel)val).Children.Add((UIElement)(object)val11);
		StackPanel val12 = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		((Panel)val12).Children.Add((UIElement)(object)Empty("Loading upcoming economic releases…"));
		Body(val11, (UIElement)(object)val12);
		LoadEconomicCalendar(val12);
		return (UIElement)(object)val;
	}

	private async Task LoadEconomicCalendar(StackPanel host)
	{
		List<EconomicRelease> releases = await MarketData.UpcomingEvents();
		await ((DispatcherObject)this).Dispatcher.InvokeAsync((Action)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected O, but got Unknown
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected O, but got Unknown
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected O, but got Unknown
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Expected O, but got Unknown
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Expected O, but got Unknown
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Expected O, but got Unknown
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Expected O, but got Unknown
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Expected O, but got Unknown
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Expected O, but got Unknown
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Expected O, but got Unknown
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Expected O, but got Unknown
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Expected O, but got Unknown
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Expected O, but got Unknown
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Expected O, but got Unknown
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0412: Expected O, but got Unknown
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_042f: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Expected O, but got Unknown
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			//IL_0476: Unknown result type (might be due to invalid IL or missing references)
			//IL_0485: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Expected O, but got Unknown
			((Panel)host).Children.Clear();
			Grid val = new Grid
			{
				Margin = new Thickness(0.0, 0.0, 0.0, 7.0)
			};
			val.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(100.0)
			});
			val.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(110.0)
			});
			val.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(70.0)
			});
			val.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			});
			string[] array = new string[4] { "Time (PKT)", "Impact", "Currency", "Event" };
			for (int i = 0; i < 4; i++)
			{
				TextBlock val2 = new TextBlock
				{
					Text = array[i],
					FontSize = 12.0,
					Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush"),
					FontWeight = FontWeights.SemiBold
				};
				Grid.SetColumn((UIElement)(object)val2, i);
				((Panel)val).Children.Add((UIElement)(object)val2);
			}
			((Panel)host).Children.Add((UIElement)(object)val);
			List<EconomicRelease> list = releases.Where((EconomicRelease x) => x.Time >= DateTimeOffset.UtcNow.AddHours(-1.0)).Take(12).ToList();
			if (list.Count == 0)
			{
				((Panel)host).Children.Add((UIElement)(object)Empty("No upcoming releases are available right now."));
				return;
			}
			foreach (EconomicRelease item in list)
			{
				Grid val3 = new Grid
				{
					Margin = new Thickness(0.0, 7.0, 0.0, 7.0)
				};
				val3.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(100.0)
				});
				val3.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(110.0)
				});
				val3.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(70.0)
				});
				val3.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, (GridUnitType)2)
				});
				TextBlock val4 = new TextBlock
				{
					Text = item.Time.ToLocalTime().ToString("h:mm tt"),
					FontSize = 13.0
				};
				Grid.SetColumn((UIElement)(object)val4, 0);
				((Panel)val3).Children.Add((UIElement)(object)val4);
				StackPanel val5 = new StackPanel
				{
					Orientation = (Orientation)0
				};
				((Panel)val5).Children.Add((UIElement)new Ellipse
				{
					Width = 8.0,
					Height = 8.0,
					Fill = (Brush)((FrameworkElement)this).FindResource((object)((item.Impact.ToLowerInvariant() == "high") ? "LossBrush" : ((item.Impact.ToLowerInvariant() == "medium") ? "AmberBrush" : "MutedBrush"))),
					VerticalAlignment = (VerticalAlignment)1,
					Margin = new Thickness(0.0, 0.0, 7.0, 0.0)
				});
				((Panel)val5).Children.Add((UIElement)new TextBlock
				{
					Text = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(item.Impact),
					FontSize = 13.0
				});
				Grid.SetColumn((UIElement)(object)val5, 1);
				((Panel)val3).Children.Add((UIElement)(object)val5);
				TextBlock val6 = new TextBlock
				{
					Text = item.Currency,
					FontSize = 13.0
				};
				Grid.SetColumn((UIElement)(object)val6, 2);
				((Panel)val3).Children.Add((UIElement)(object)val6);
				TextBlock val7 = new TextBlock
				{
					Text = item.Name,
					FontSize = 13.0,
					TextTrimming = (TextTrimming)1
				};
				Grid.SetColumn((UIElement)(object)val7, 3);
				((Panel)val3).Children.Add((UIElement)(object)val7);
				((Panel)host).Children.Add((UIElement)(object)val3);
			}
		});
	}

	private void PrintReport(string month, bool curve, bool list, bool mistakes)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected O, but got Unknown
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		if (!DateTime.TryParseExact(month, "MMMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
		{
			return;
		}
		List<TradeRecord> list2 = (from t in JournalStore.Trades("Closed")
			where (t.Closed ?? t.Opened).Year == date.Year && (t.Closed ?? t.Opened).Month == date.Month && t.Account == CurrentAccount
			orderby t.Closed ?? t.Opened
			select t).ToList();
		FlowDocument doc = new FlowDocument
		{
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 12.0,
			PagePadding = new Thickness(48.0),
			ColumnWidth = 800.0
		};
		Line("Daemon Journal", 25.0, bold: true);
		Line(month + " · " + CurrentAccount, 17.0, bold: true);
		Line($"Closed trades: {list2.Count}");
		Line("Net P&L: " + Money(list2.Sum((TradeRecord t) => t.Pnl)));
		Line("Win rate: " + ((list2.Count == 0) ? "—" : ((100.0 * (double)list2.Count((TradeRecord t) => t.Pnl > 0.0) / (double)list2.Count).ToString("0.0") + "%")));
		if (curve)
		{
			Line("Balance history", 16.0, bold: true);
			double num = JournalStore.Equity(CurrentAccount) - list2.Sum((TradeRecord t) => t.Pnl);
			foreach (TradeRecord item in list2)
			{
				num += item.Pnl;
				Line((item.Closed ?? item.Opened).ToString("MMM d") + "  ·  " + Money(num));
			}
		}
		if (list)
		{
			Line("Trade list", 16.0, bold: true);
			foreach (TradeRecord item2 in list2)
			{
				Line($"{item2.Closed ?? item2.Opened:MMM d}  ·  {item2.Symbol}  ·  {item2.Direction}  ·  {item2.Strategy}  ·  {Money(item2.Pnl)}");
			}
		}
		if (mistakes)
		{
			Line("Mistakes summary", 16.0, bold: true);
			foreach (IGrouping<string, TradeRecord> item3 in from t in list2
				where !string.IsNullOrWhiteSpace(t.Mistakes)
				group t by t.Mistakes)
			{
				Line(item3.Key + "  ·  " + item3.Count());
			}
		}
		PrintDialog val = new PrintDialog();
		if (val.ShowDialog() == true)
		{
			DocumentPaginator documentPaginator = ((IDocumentPaginatorSource)doc).DocumentPaginator;
			documentPaginator.PageSize = new Size(val.PrintableAreaWidth, val.PrintableAreaHeight);
			val.PrintDocument(documentPaginator, "Daemon Journal " + month);
		}
		void Line(string text, double size = 12.0, bool bold = false)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			((TextElementCollection<Block>)(object)doc.Blocks).Add((Block)new Paragraph((Inline)new Run(text))
			{
				FontSize = size,
				FontWeight = (bold ? FontWeights.Bold : FontWeights.Normal),
				Margin = new Thickness(0.0, 3.0, 0.0, 5.0)
			});
		}
	}

	private UIElement WatchlistPage()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected O, but got Unknown
		//IL_02a7: Expected O, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected O, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected O, but got Unknown
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected O, but got Unknown
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Expected O, but got Unknown
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Expected O, but got Unknown
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Expected O, but got Unknown
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Expected O, but got Unknown
		watchValues.Clear();
		Grid val = new Grid();
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(2.0, (GridUnitType)2)
		});
		val.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, (GridUnitType)2)
		});
		Border val2 = Card("Watchlist");
		((FrameworkElement)val2).Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		StackPanel val3 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		Body(val2, (UIElement)(object)val3);
		TextBox input = Field("Symbol, e.g. XAUUSD or NVDA", 300.0);
		Button val4 = Primary("Add symbol");
		DockPanel val5 = new DockPanel();
		DockPanel.SetDock((UIElement)(object)val4, (Dock)2);
		((Panel)val5).Children.Add((UIElement)(object)val4);
		((Panel)val5).Children.Add((UIElement)(object)input);
		((Panel)val3).Children.Add((UIElement)(object)val5);
		foreach (string symbol in JournalStore.Names("watchlist", "symbol"))
		{
			Grid val6 = new Grid
			{
				Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
			};
			val6.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, (GridUnitType)2)
			});
			val6.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(2.0, (GridUnitType)2)
			});
			val6.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			((Panel)val6).Children.Add((UIElement)new TextBlock
			{
				Text = symbol,
				FontSize = 15.0,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = (VerticalAlignment)1
			});
			TextBlock val7 = new TextBlock
			{
				Text = "Waiting for quote",
				FontSize = 14.0,
				VerticalAlignment = (VerticalAlignment)1,
				Foreground = (Brush)((FrameworkElement)this).FindResource((object)"SecondaryBrush")
			};
			Grid.SetColumn((UIElement)(object)val7, 1);
			((Panel)val6).Children.Add((UIElement)(object)val7);
			watchValues[symbol] = val7;
			UpdateWatchValue(symbol);
			Button val8 = Outline("Remove");
			Grid.SetColumn((UIElement)(object)val8, 2);
			((ButtonBase)val8).Click += (RoutedEventHandler)delegate
			{
				using SqliteConnection sqliteConnection2 = JournalStore.Open();
				using SqliteCommand sqliteCommand2 = sqliteConnection2.CreateCommand();
				sqliteCommand2.CommandText = "DELETE FROM watchlist WHERE symbol=$s";
				sqliteCommand2.Parameters.AddWithValue("$s", symbol);
				sqliteCommand2.ExecuteNonQuery();
				quoteLabels.Clear();
				((Panel)Ticker).Children.Clear();
				BuildTicker();
				ShowPage("Watchlist");
			};
			((Panel)val6).Children.Add((UIElement)(object)val8);
			((Panel)val3).Children.Add((UIElement)(object)val6);
		}
		((ButtonBase)val4).Click += (RoutedEventHandler)delegate
		{
			string text = input.Text.Trim().ToUpperInvariant();
			if (text.Length == 0)
			{
				return;
			}
			using SqliteConnection sqliteConnection2 = JournalStore.Open();
			using SqliteCommand sqliteCommand2 = sqliteConnection2.CreateCommand();
			sqliteCommand2.CommandText = "INSERT OR IGNORE INTO watchlist(symbol) VALUES($s)";
			sqliteCommand2.Parameters.AddWithValue("$s", text);
			sqliteCommand2.ExecuteNonQuery();
			quoteLabels.Clear();
			((Panel)Ticker).Children.Clear();
			BuildTicker();
			ShowPage("Watchlist");
			RefreshQuotes();
		};
		Border val9 = Card("Price alerts");
		Grid.SetColumn((UIElement)(object)val9, 1);
		((Panel)val).Children.Add((UIElement)(object)val9);
		StackPanel val10 = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		Body(val9, (UIElement)(object)val10);
		using (SqliteConnection sqliteConnection = JournalStore.Open())
		{
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "SELECT id,symbol,condition,price,enabled FROM alerts";
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				long id = sqliteDataReader.GetInt64(0);
				string content = sqliteDataReader.GetString(1) + " " + sqliteDataReader.GetString(2) + " " + sqliteDataReader.GetDouble(3).ToString(CultureInfo.InvariantCulture);
				CheckBox check = new CheckBox
				{
					Content = content,
					IsChecked = (sqliteDataReader.GetDouble(4) != 0.0),
					Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
				};
				((ToggleButton)check).Checked += (RoutedEventHandler)delegate
				{
					Toggle();
				};
				((ToggleButton)check).Unchecked += (RoutedEventHandler)delegate
				{
					Toggle();
				};
				((Panel)val10).Children.Add((UIElement)(object)check);
				void Toggle()
				{
					using SqliteConnection sqliteConnection2 = JournalStore.Open();
					using SqliteCommand sqliteCommand2 = sqliteConnection2.CreateCommand();
					sqliteCommand2.CommandText = "UPDATE alerts SET enabled=$e WHERE id=$id";
					sqliteCommand2.Parameters.AddWithValue("$e", (((ToggleButton)check).IsChecked == true) ? 1 : 0);
					sqliteCommand2.Parameters.AddWithValue("$id", id);
					sqliteCommand2.ExecuteNonQuery();
					triggeredAlerts.Remove(id);
				}
			}
		}
		TextBox sym = Field("Symbol", 150.0);
		ComboBox val11 = new ComboBox();
		((ItemsControl)val11).ItemsSource = new string[2] { "≥", "≤" };
		((Selector)val11).SelectedIndex = 0;
		((FrameworkElement)val11).Height = 36.0;
		((FrameworkElement)val11).Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		ComboBox condition = val11;
		TextBox price = Field("Threshold price", 150.0);
		((FrameworkElement)price).Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		((Panel)val10).Children.Add((UIElement)(object)sym);
		((Panel)val10).Children.Add((UIElement)(object)condition);
		((Panel)val10).Children.Add((UIElement)(object)price);
		Button val12 = Primary("Save alert");
		((FrameworkElement)val12).Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		((ButtonBase)val12).Click += (RoutedEventHandler)delegate
		{
			if (string.IsNullOrWhiteSpace(sym.Text) || !double.TryParse(price.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || result <= 0.0)
			{
				return;
			}
			using SqliteConnection sqliteConnection2 = JournalStore.Open();
			using SqliteCommand sqliteCommand2 = sqliteConnection2.CreateCommand();
			sqliteCommand2.CommandText = "INSERT INTO alerts(symbol,condition,price,enabled) VALUES($s,$c,$p,1)";
			sqliteCommand2.Parameters.AddWithValue("$s", sym.Text.Trim().ToUpperInvariant());
			sqliteCommand2.Parameters.AddWithValue("$c", ((Selector)condition).SelectedItem?.ToString() ?? "≥");
			sqliteCommand2.Parameters.AddWithValue("$p", result);
			sqliteCommand2.ExecuteNonQuery();
			ShowPage("Watchlist");
		};
		((Panel)val10).Children.Add((UIElement)(object)val12);
		return (UIElement)(object)val;
	}

	private void UpdateWatchValue(string symbol)
	{
		if (watchValues.TryGetValue(symbol, out TextBlock value))
		{
			MarketQuote marketQuote = MarketData.Get(symbol);
			value.Text = ((marketQuote == null) ? "Unavailable" : (marketQuote.Mid.ToString("0.#####", CultureInfo.InvariantCulture) + "   " + marketQuote.ChangePercent.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture) + "%" + (marketQuote.Stale ? " · delayed" : "")));
		}
	}

	private void CheckPriceAlerts()
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected O, but got Unknown
		//IL_0203: Expected O, but got Unknown
		//IL_0208: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		using SqliteConnection sqliteConnection = JournalStore.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "SELECT id,symbol,condition,price FROM alerts WHERE enabled=1";
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read())
		{
			long @int = sqliteDataReader.GetInt64(0);
			string text = sqliteDataReader.GetString(1);
			string text2 = sqliteDataReader.GetString(2);
			double num = sqliteDataReader.GetDouble(3);
			MarketQuote marketQuote = MarketData.Get(text);
			if (marketQuote == null || marketQuote.Stale)
			{
				continue;
			}
			if (!((text2 == "≥") ? (marketQuote.Mid >= num) : (marketQuote.Mid <= num)))
			{
				triggeredAlerts.Remove(@int);
			}
			else if (triggeredAlerts.Add(@int))
			{
				string text3 = $"{text} reached {marketQuote.Mid:0.#####} ({text2} {num:0.#####})";
				notices.Insert(0, text3);
				SystemSounds.Exclamation.Play();
				Popup tip = new Popup
				{
					PlacementTarget = (UIElement)(object)this,
					Placement = (PlacementMode)2,
					AllowsTransparency = true,
					StaysOpen = true,
					Child = (UIElement)new Border
					{
						Background = (Brush)(object)Brushes.White,
						BorderBrush = (Brush)((FrameworkElement)this).FindResource((object)"LineBrush"),
						BorderThickness = new Thickness(1.0),
						CornerRadius = new CornerRadius(6.0),
						Padding = new Thickness(16.0),
						Child = (UIElement)new TextBlock
						{
							Text = "Price alert · " + text3,
							Foreground = (Brush)(object)Brushes.Black
						}
					}
				};
				tip.IsOpen = true;
				DispatcherTimer timer = new DispatcherTimer
				{
					Interval = TimeSpan.FromSeconds(5.0)
				};
				timer.Tick += delegate
				{
					tip.IsOpen = false;
					timer.Stop();
				};
				timer.Start();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.33.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/DaemonJournal;component/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.33.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			AccountSelector = (ComboBox)target;
			((Selector)AccountSelector).SelectionChanged += new SelectionChangedEventHandler(AccountSelector_SelectionChanged);
			break;
		case 2:
			AccountBalance = (TextBlock)target;
			break;
		case 3:
			Navigation = (StackPanel)target;
			break;
		case 4:
			SettingsNav = (Button)target;
			((ButtonBase)SettingsNav).Click += new RoutedEventHandler(SettingsNav_Click);
			break;
		case 5:
			PageHeading = (TextBlock)target;
			break;
		case 6:
			SessionLabel = (TextBlock)target;
			break;
		case 7:
			UsdButton = (Button)target;
			((ButtonBase)UsdButton).Click += new RoutedEventHandler(Currency_Click);
			break;
		case 8:
			PkrButton = (Button)target;
			((ButtonBase)PkrButton).Click += new RoutedEventHandler(Currency_Click);
			break;
		case 9:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Notification_Click);
			break;
		case 10:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(NewTrade_Click);
			break;
		case 11:
			TickerScroll = (ScrollViewer)target;
			break;
		case 12:
			Ticker = (StackPanel)target;
			break;
		case 13:
			ContentScroll = (ScrollViewer)target;
			break;
		case 14:
			PageContent = (Grid)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
