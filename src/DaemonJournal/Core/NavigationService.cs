// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Core;
public sealed class NavigationService
{
private readonly Stack<string> _history = new();
public string CurrentPage { get; private set; }

= "Dashboard";
public event Action<string>? PageChanged;
public void NavigateTo(string page)
{
if (string.IsNullOrWhiteSpace(page))
{
throw new ArgumentException(
"Page name cannot be empty.");
}
if (page == CurrentPage)
return;
_history.Push(CurrentPage);
CurrentPage = page;
AppState.CurrentPage = page;
PageChanged?.Invoke(page);
}
public bool CanGoBack => _history.Count > 0;
public void GoBack()
{
if (!CanGoBack)
return;
CurrentPage = _history.Pop();
AppState.CurrentPage = CurrentPage;
PageChanged?.Invoke(CurrentPage);
}
public void Reset()
{
_history.Clear();
CurrentPage = "Dashboard";
AppState.CurrentPage = CurrentPage;
PageChanged?.Invoke(CurrentPage);
}
}
