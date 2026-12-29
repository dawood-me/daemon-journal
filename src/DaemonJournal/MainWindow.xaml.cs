// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DaemonJournal.Core;
using DaemonJournal.Models;
using DaemonJournal.UI.Navigation;
namespace DaemonJournal;
public partial class MainWindow : Window
{
private string _currentPage = "Dashboard";
public MainWindow()

{
InitializeComponent();
Loaded += MainWindow_Loaded;
}
private void MainWindow_Loaded(
object sender,
RoutedEventArgs e)
{
BuildNavigation();
BuildTicker();
ShowPage("Dashboard");
}
private void BuildNavigation()
{
NavigationHost.Children.Clear();
NavigationBuilder.BuildNavigation(
NavigationHost,
ShowPage);
}
public void ShowPage(string pageKey)
{
_currentPage = pageKey;
PageTitleText.Text = pageKey;
PageSubtitleText.Text =
GetPageSubtitle(pageKey);
PageContent.Content =
PageFactory.CreatePage(pageKey);
UpdateNavigationSelection();
}
private string GetPageSubtitle(string page)
{
return page switch
{
"Dashboard" =>
"Your trading performance at a glanc
"Trades" =>
"Manage and review your trades",
"Analytics" =>
"Understand your trading performance

"Watchlist" =>
"Monitor your favourite instruments"
"Market" =>
"Explore live market information",
"Trade Planner" =>
"Prepare and calculate your next tra
"Calculator" =>
"Calculate position size and risk",
"Strategies" =>
"Manage your trading strategies",
"Calendar" =>
"Review your trading activity",
"Accounts" =>
"Manage Live, Demo and Prop accounts
"Risk & Prop" =>
"Monitor your trading risk",
"Reports" =>
"Generate and export trading reports
"Settings" =>
"Manage application preferences",
_ => "Daemon Journal"
};
}
private void UpdateNavigationSelection()
{
foreach (var child in NavigationHost.Childre
{
if (child is Button button)
{
bool selected =
string.Equals(
button.Tag?.ToString(),
_currentPage,
StringComparison.OrdinalIgno
button.Background = selected
? new SolidColorBrush(
Color.FromRgb(234, 241, 255)
: Brushes.Transparent;
button.Foreground = selected

? new SolidColorBrush(
Color.FromRgb(26, 92, 255))
: new SolidColorBrush(
Color.FromRgb(91, 107, 134))
button.FontWeight = selected
? FontWeights.SemiBold
: FontWeights.Normal;
}
}
}
private void BuildTicker()
{
TickerHost.Children.Clear();
string[] symbols =
{
"XAUUSD",
"EURUSD",
"GBPUSD",
"US30",
"NAS100",
"BTCUSD",
"NVDA",
"OGDC"
};
foreach (string symbol in symbols)
{
var item = new StackPanel
{
Orientation = Orientation.Horizontal
Margin = new Thickness(12, 0, 24, 0)
};
var symbolText = new TextBlock
{
Text = symbol,
Foreground = new SolidColorBrush(
Color.FromRgb(11, 26, 51)),
FontWeight = FontWeights.SemiBold,
FontSize = 12
};
var priceText = new TextBlock
{
Text = "

--",

Foreground = new SolidColorBrush(
Color.FromRgb(91, 107, 134)),
FontSize = 12
};

item.Children.Add(symbolText);
item.Children.Add(priceText);
TickerHost.Children.Add(item);
}
}
public void UpdateTicker(
IEnumerable<MarketQuote> quotes)
{
Dispatcher.Invoke(() =>
{
TickerHost.Children.Clear();
foreach (MarketQuote quote in quotes)
{
var item = new StackPanel
{
Orientation = Orientation.Horizo
Margin = new Thickness(12, 0, 24
};
item.Children.Add(new TextBlock
{
Text = quote.Symbol,
Foreground = new SolidColorBrush
Color.FromRgb(11, 26, 51)),
FontWeight = FontWeights.SemiBol
FontSize = 12
});
item.Children.Add(new TextBlock
{
Text = $"

{quote.LastPrice:N2}

Foreground = new SolidColorBrush
Color.FromRgb(91, 107, 134))
FontSize = 12
});
item.Children.Add(new TextBlock
{
Text =
$"{(quote.ChangePercent >= 0
" +
$"{Math.Abs(quote.ChangePerc
Foreground = quote.ChangePercent
? new SolidColorBrush(
Color.FromRgb(18, 183, 1
: new SolidColorBrush(
Color.FromRgb(240, 68, 5
FontSize = 12
});

TickerHost.Children.Add(item);
}
});
}
public void UpdateAccountDisplay(Account account
{
AccountNameText.Text =
$"{account.AccountType} Account";
AccountBalanceText.Text =
AppState.Currency == "PKR"
? $"Rs. {account.CurrentBalance:N2}"
: $"${account.CurrentBalance:N2}";
}
private void SettingsButton_Click(
object sender,
RoutedEventArgs e)
{
ShowPage("Settings");
}
private void UsdButton_Click(
object sender,
RoutedEventArgs e)
{
AppState.Currency = "USD";
UsdButton.Background =
new SolidColorBrush(
Color.FromRgb(26, 92, 255));
UsdButton.Foreground = Brushes.White;
PkrButton.Background =
new SolidColorBrush(
Color.FromRgb(234, 241, 255));
PkrButton.Foreground =
new SolidColorBrush(
Color.FromRgb(26, 92, 255));
ShowPage(_currentPage);
}
private void PkrButton_Click(
object sender,
RoutedEventArgs e)
{
AppState.Currency = "PKR";
PkrButton.Background =

new SolidColorBrush(
Color.FromRgb(26, 92, 255));
PkrButton.Foreground = Brushes.White;
UsdButton.Background =
new SolidColorBrush(
Color.FromRgb(234, 241, 255));
UsdButton.Foreground =
new SolidColorBrush(
Color.FromRgb(26, 92, 255));
ShowPage(_currentPage);
}
private void NewTradeButton_Click(
object sender,
RoutedEventArgs e)
{
ShowPage("Trade Planner");
}
}
