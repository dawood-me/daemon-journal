using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace DaemonJournal;

internal sealed class PinWindow : Window
{
	public PinWindow(string pin)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected O, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Expected O, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected O, but got Unknown
		PinWindow pinWindow = this;
		((Window)this).Title = "Daemon Journal PIN";
		((FrameworkElement)this).Width = 370.0;
		((FrameworkElement)this).Height = 470.0;
		((Window)this).WindowStartupLocation = (WindowStartupLocation)2;
		((Window)this).ResizeMode = (ResizeMode)0;
		StackPanel val = new StackPanel
		{
			Margin = new Thickness(24.0),
			VerticalAlignment = (VerticalAlignment)1
		};
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = "D  Daemon Journal",
			FontSize = 23.0,
			FontWeight = FontWeights.Bold,
			HorizontalAlignment = (HorizontalAlignment)1,
			Margin = new Thickness(0.0, 0.0, 0.0, 20.0)
		});
		((Panel)val).Children.Add((UIElement)new TextBlock
		{
			Text = "Enter your PIN",
			FontSize = 16.0,
			HorizontalAlignment = (HorizontalAlignment)1
		});
		PasswordBox input = new PasswordBox
		{
			MaxLength = 4,
			Height = 42.0,
			Margin = new Thickness(10.0, 16.0, 10.0, 16.0),
			FontSize = 20.0
		};
		((Panel)val).Children.Add((UIElement)(object)input);
		UniformGrid val2 = new UniformGrid
		{
			Columns = 3
		};
		string[] array = new string[12]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "",
			"0", "⌫"
		};
		foreach (string n in array)
		{
			Button val3 = new Button
			{
				Content = n,
				FontSize = 20.0,
				Margin = new Thickness(3.0),
				Height = 46.0
			};
			((ButtonBase)val3).Click += (RoutedEventHandler)delegate
			{
				if (n == "⌫")
				{
					if (input.Password.Length > 0)
					{
						PasswordBox obj = input;
						string password = input.Password;
						obj.Password = password.Substring(0, password.Length - 1);
					}
				}
				else if (n.Length > 0 && input.Password.Length < 4)
				{
					PasswordBox obj2 = input;
					obj2.Password += n;
				}
			};
			((Panel)val2).Children.Add((UIElement)(object)val3);
		}
		((Panel)val).Children.Add((UIElement)(object)val2);
		Button val4 = new Button
		{
			Content = "Unlock",
			Height = 40.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0),
			Background = (Brush)new SolidColorBrush(Color.FromRgb((byte)15, (byte)94, byte.MaxValue)),
			Foreground = (Brush)(object)Brushes.White
		};
		((ButtonBase)val4).Click += (RoutedEventHandler)delegate
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (input.Password == pin)
			{
				((Window)pinWindow).DialogResult = true;
			}
			else
			{
				MessageBox.Show("That PIN is not correct.");
			}
		};
		((Panel)val).Children.Add((UIElement)(object)val4);
		((ContentControl)this).Content = val;
	}
}
