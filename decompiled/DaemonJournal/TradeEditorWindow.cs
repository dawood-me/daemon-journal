using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;

namespace DaemonJournal;

internal sealed class TradeEditorWindow : Window
{
	private readonly TradeRecord trade;

	private readonly Dictionary<string, TextBox> fields = new Dictionary<string, TextBox>();

	private readonly Dictionary<string, RichTextBox> notes = new Dictionary<string, RichTextBox>();

	private readonly List<CheckBox> checklist = new List<CheckBox>();

	private Dictionary<string, string> ReadNotes()
	{
		try
		{
			return JsonSerializer.Deserialize<Dictionary<string, string>>(trade.NotesRtf) ?? new Dictionary<string, string>();
		}
		catch
		{
			return new Dictionary<string, string> { { "Trade thesis", trade.NotesRtf } };
		}
	}

	public TradeEditorWindow(TradeRecord model)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		trade = model;
		((Window)this).Title = "New trade";
		((FrameworkElement)this).Width = 780.0;
		((FrameworkElement)this).Height = 780.0;
		((FrameworkElement)this).MinHeight = 650.0;
		((Window)this).WindowStartupLocation = (WindowStartupLocation)2;
		((Control)this).Background = (Brush)new SolidColorBrush(Color.FromRgb((byte)244, (byte)247, (byte)252));
		Build();
	}

	private void Build()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected O, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected O, but got Unknown
		DockPanel val = new DockPanel
		{
			Margin = new Thickness(20.0)
		};
		TextBlock val2 = new TextBlock
		{
			Text = ((trade.Id == 0L) ? "New trade" : "Edit trade"),
			FontSize = 24.0,
			FontWeight = FontWeights.Bold,
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
		};
		DockPanel.SetDock((UIElement)(object)val2, (Dock)1);
		((Panel)val).Children.Add((UIElement)(object)val2);
		StackPanel val3 = new StackPanel
		{
			Orientation = (Orientation)0,
			HorizontalAlignment = (HorizontalAlignment)2,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		DockPanel.SetDock((UIElement)(object)val3, (Dock)3);
		Button val4 = new Button
		{
			Content = "Cancel",
			Padding = new Thickness(18.0, 9.0, 18.0, 9.0),
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
		};
		((ButtonBase)val4).Click += (RoutedEventHandler)delegate
		{
			((Window)this).DialogResult = false;
		};
		((Panel)val3).Children.Add((UIElement)(object)val4);
		Button val5 = new Button
		{
			Content = "Save trade",
			Padding = new Thickness(18.0, 9.0, 18.0, 9.0),
			Background = (Brush)new SolidColorBrush(Color.FromRgb((byte)15, (byte)94, byte.MaxValue)),
			Foreground = (Brush)(object)Brushes.White
		};
		((ButtonBase)val5).Click += (RoutedEventHandler)delegate
		{
			Save();
		};
		((Panel)val3).Children.Add((UIElement)(object)val5);
		((Panel)val).Children.Add((UIElement)(object)val3);
		TabControl val6 = new TabControl();
		((ItemsControl)val6).Items.Add((object)new TabItem
		{
			Header = "Plan",
			Content = Plan()
		});
		((ItemsControl)val6).Items.Add((object)new TabItem
		{
			Header = "Execution",
			Content = Execution()
		});
		((ItemsControl)val6).Items.Add((object)new TabItem
		{
			Header = "Psychology",
			Content = Psychology()
		});
		((ItemsControl)val6).Items.Add((object)new TabItem
		{
			Header = "Notes",
			Content = Notes()
		});
		((Panel)val).Children.Add((UIElement)(object)val6);
		((ContentControl)this).Content = val;
	}

	private UIElement Plan()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected O, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected O, but got Unknown
		UniformGrid val = new UniformGrid
		{
			Columns = 2,
			Margin = new Thickness(4.0, 12.0, 4.0, 4.0)
		};
		AddField((Panel)(object)val, "Symbol", trade.Symbol);
		AddCombo((Panel)(object)val, "Direction", new string[2] { "Buy", "Sell" }, trade.Direction);
		AddCombo((Panel)(object)val, "State", new string[3] { "Planned", "Open", "Closed" }, trade.State);
		AddCombo((Panel)(object)val, "Account", JournalStore.Names("accounts", "name"), trade.Account);
		AddCombo((Panel)(object)val, "Strategy", new string[1] { "" }.Concat(JournalStore.Names("strategies", "name")).ToArray(), trade.Strategy);
		AddCombo((Panel)(object)val, "Session", new string[3] { "Asia", "London", "New York" }, trade.Session);
		AddField((Panel)(object)val, "Entry price", N(trade.Entry));
		AddField((Panel)(object)val, "Stop loss", N(trade.Stop));
		AddField((Panel)(object)val, "Take profit", N(trade.Target));
		AddField((Panel)(object)val, "Lot size", N(trade.Lots));
		AddField((Panel)(object)val, "Risk %", N(trade.RiskPercent));
		WrapPanel val2 = new WrapPanel
		{
			Margin = new Thickness(8.0)
		};
		string[] array = new string[5] { "HTF bias aligned", "Liquidity swept", "CHoCH confirmed", "FVG at entry", "Inside killzone" };
		for (int i = 0; i < array.Length; i++)
		{
			CheckBox val3 = new CheckBox
			{
				Content = array[i],
				IsChecked = ((trade.Checklist & (1 << i)) != 0),
				Tag = i,
				Margin = new Thickness(0.0, 0.0, 12.0, 8.0)
			};
			checklist.Add(val3);
			((Panel)val2).Children.Add((UIElement)(object)val3);
		}
		((Panel)val).Children.Add((UIElement)(object)val2);
		return (UIElement)new ScrollViewer
		{
			Content = val,
			VerticalScrollBarVisibility = (ScrollBarVisibility)1
		};
	}

	private UIElement Execution()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		UniformGrid val = new UniformGrid
		{
			Columns = 2,
			Margin = new Thickness(4.0, 12.0, 4.0, 4.0)
		};
		AddField((Panel)(object)val, "Opened at", trade.Opened.ToString("g"));
		AddField((Panel)(object)val, "Closed at", trade.Closed?.ToString("g") ?? "");
		AddField((Panel)(object)val, "Exit price", N(trade.Exit));
		AddField((Panel)(object)val, "Spread", N(trade.Spread));
		AddField((Panel)(object)val, "Swap", N(trade.Swap));
		AddField((Panel)(object)val, "Commission", N(trade.Commission));
		AddField((Panel)(object)val, "P&L", N(trade.Pnl));
		return (UIElement)new ScrollViewer
		{
			Content = val
		};
	}

	private UIElement Psychology()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		UniformGrid val = new UniformGrid
		{
			Columns = 2,
			Margin = new Thickness(4.0, 12.0, 4.0, 4.0)
		};
		AddField((Panel)(object)val, "Mood (1-5)", N(trade.Mood));
		AddField((Panel)(object)val, "Confidence (1-5)", N(trade.Confidence));
		AddField((Panel)(object)val, "Sleep (1-5)", N(trade.Sleep));
		AddField((Panel)(object)val, "Stress (1-5)", N(trade.Stress));
		AddCombo((Panel)(object)val, "Emotion", new string[7] { "Calm", "Confident", "FOMO", "Fearful", "Greedy", "Hesitant", "Revenge" }, trade.Emotion);
		AddCombo((Panel)(object)val, "Mistake", new string[6] { "", "Moved stop loss", "Entered early", "Oversized", "Ignored bias", "Exited early" }, trade.Mistakes);
		return (UIElement)(object)val;
	}

	private UIElement Notes()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		StackPanel val = new StackPanel
		{
			Margin = new Thickness(4.0, 12.0, 4.0, 4.0)
		};
		string[] array = new string[3] { "Trade thesis", "Doubts before entry", "Lessons learned" };
		foreach (string text in array)
		{
			((Panel)val).Children.Add((UIElement)new TextBlock
			{
				Text = text,
				FontWeight = FontWeights.SemiBold,
				Margin = new Thickness(0.0, 8.0, 0.0, 4.0)
			});
			RichTextBox val2 = new RichTextBox
			{
				Height = ((text == "Trade thesis") ? 125 : 80),
				Padding = new Thickness(8.0),
				BorderBrush = (Brush)new SolidColorBrush(Color.FromRgb((byte)216, (byte)226, (byte)243)),
				Tag = text
			};
			if (ReadNotes().TryGetValue(text, out string value) && value.Length > 0)
			{
				try
				{
					TextRange val3 = new TextRange(val2.Document.ContentStart, val2.Document.ContentEnd);
					using MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(value));
					val3.Load((Stream)memoryStream, DataFormats.Rtf);
				}
				catch
				{
				}
			}
			notes[text] = val2;
			((Panel)val).Children.Add((UIElement)(object)val2);
		}
		TextBlock val4 = new TextBlock
		{
			Text = "Formatting: Ctrl+B bold · Ctrl+I italic · lists via editor shortcuts",
			Foreground = (Brush)(object)Brushes.SlateGray,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		((Panel)val).Children.Insert(0, (UIElement)(object)val4);
		return (UIElement)new ScrollViewer
		{
			Content = val
		};
	}

	private void AddField(Panel p, string key, string val)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		StackPanel val2 = new StackPanel
		{
			Margin = new Thickness(8.0)
		};
		((Panel)val2).Children.Add((UIElement)new TextBlock
		{
			Text = key,
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0),
			Foreground = (Brush)(object)Brushes.SlateGray
		});
		TextBox val3 = new TextBox
		{
			Text = val,
			Height = 36.0,
			Padding = new Thickness(8.0, 6.0, 8.0, 6.0)
		};
		fields[key] = val3;
		((Panel)val2).Children.Add((UIElement)(object)val3);
		p.Children.Add((UIElement)(object)val2);
	}

	private void AddCombo(Panel p, string key, IEnumerable<string> values, string selected)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		StackPanel val = new StackPanel
		{
			Margin = new Thickness(8.0)
		};
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = key,
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0),
			Foreground = (Brush)(object)Brushes.SlateGray
		});
		ComboBox val2 = new ComboBox
		{
			ItemsSource = values,
			SelectedItem = selected,
			Height = 36.0,
			Padding = new Thickness(6.0)
		};
		fields[key] = new TextBox
		{
			Tag = val2
		};
		((Panel)val).Children.Add((UIElement)(object)val2);
		p.Children.Add((UIElement)(object)val);
	}

	private string V(string key, string fallback = "")
	{
		if (!fields.TryGetValue(key, out TextBox value))
		{
			return fallback;
		}
		object tag = ((FrameworkElement)value).Tag;
		ComboBox val = (ComboBox)((tag is ComboBox) ? tag : null);
		if (val == null)
		{
			return value.Text;
		}
		return ((Selector)val).SelectedItem?.ToString() ?? fallback;
	}

	private double D(string key, double fallback = 0.0)
	{
		if (!double.TryParse(V(key), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return fallback;
		}
		return result;
	}

	private static string N(double n)
	{
		return n.ToString("0.#####", CultureInfo.InvariantCulture);
	}

	private void Save()
	{
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Expected O, but got Unknown
		trade.Symbol = V("Symbol", "XAUUSD").Trim().ToUpperInvariant();
		trade.Direction = V("Direction", "Buy");
		trade.State = V("State", "Planned");
		trade.Account = V("Account", "Live");
		trade.Strategy = V("Strategy");
		trade.Session = V("Session", "London");
		trade.Entry = D("Entry price");
		trade.Stop = D("Stop loss");
		trade.Target = D("Take profit");
		trade.Lots = D("Lot size");
		trade.RiskPercent = D("Risk %", 1.0);
		if (DateTime.TryParse(V("Opened at"), out var result))
		{
			trade.Opened = result;
		}
		if (DateTime.TryParse(V("Closed at"), out var result2))
		{
			trade.Closed = result2;
		}
		trade.Exit = D("Exit price");
		trade.Spread = D("Spread");
		trade.Swap = D("Swap");
		trade.Commission = D("Commission");
		trade.Pnl = D("P&L");
		trade.Mood = D("Mood (1-5)", 3.0);
		trade.Confidence = D("Confidence (1-5)", 3.0);
		trade.Sleep = D("Sleep (1-5)", 3.0);
		trade.Stress = D("Stress (1-5)", 2.0);
		trade.Emotion = V("Emotion", "Calm");
		trade.Mistakes = V("Mistake");
		trade.Checklist = 0;
		foreach (CheckBox item in checklist)
		{
			if (((ToggleButton)item).IsChecked == true)
			{
				trade.Checklist |= 1 << (int)((FrameworkElement)item).Tag;
			}
		}
		int num = BitOperations.PopCount((uint)trade.Checklist);
		trade.Grade = ((num >= 5) ? "A+" : ((num >= 4) ? "A" : ((num >= 2) ? "B" : "C")));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, RichTextBox> note in notes)
		{
			TextRange val = new TextRange(note.Value.Document.ContentStart, note.Value.Document.ContentEnd);
			using MemoryStream memoryStream = new MemoryStream();
			val.Save((Stream)memoryStream, DataFormats.Rtf);
			dictionary[note.Key] = Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		trade.NotesRtf = JsonSerializer.Serialize(dictionary);
		if (trade.State == "Closed" && !trade.Closed.HasValue)
		{
			trade.Closed = DateTime.Now;
		}
		if (trade.State != "Closed")
		{
			trade.Closed = null;
		}
		JournalStore.Save(trade);
		((Window)this).DialogResult = true;
	}

	private static IEnumerable<T> FindBoxes<T>(DependencyObject p) where T : DependencyObject
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(p); i++)
		{
			DependencyObject c = VisualTreeHelper.GetChild(p, i);
			T val = (T)(object)((c is T) ? c : null);
			if (val != null)
			{
				yield return val;
			}
			foreach (T item in FindBoxes<T>(c))
			{
				yield return item;
			}
		}
	}
}
