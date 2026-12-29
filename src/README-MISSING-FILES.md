# Daemon Journal — reconstructed source (incomplete)

Extracted 2026-12-30 from the ChatGPT reconstruction chat (Parts 1–5,
64 code blocks) saved as a browser PDF. 46 files reconstructed under
`DaemonJournal/` using Part 5 versions where they supersede earlier
parts (csproj with Microsoft.Data.Sqlite 8.0.11, App.xaml v2,
Resources/Styles.xaml, MainWindow.xaml v2, App.xaml.cs v3), otherwise
Parts 2–4. `MainWindow.xaml.cs` is the Part 2 version because Part 5
described that file but contained no code for it.

## Honest status

- This is a **starter reconstruction, not the original source** and
  **not buildable yet** (ChatGPT said so itself in Part 5).
- The source PDF print clipped some long lines at the right edge.
  Obvious truncations were repaired; others remain and are flagged in
  each file header. Expect compile errors until lines are restored.
- Its database schema (12 tables) does **not** match the original
  app's schema (8 tables, see `../docs/schema.sql`), so it will not
  open an existing `journal.db` unchanged.

## Missing files (not in the chat — not invented)

- `Pages/` — all 13 pages (Dashboard, Trades, Analytics, Watchlist,
  Market, Trade Planner, Calculator, Strategies, Calendar, Accounts,
  Risk & Prop, Reports, Settings)
- `Helpers/` and `UI/` (NavigationBuilder, PageFactory, UiFactory and
  other helpers referenced by MainWindow.xaml.cs)
- `MainWindow.xaml.cs` Part 5 version (only described, no code)
- `Config/appsettings.json`, `Config/instruments.json`
  (referenced by the Part 2 csproj; dropped in Part 5 csproj)
- Report/export services (CSV/JSON/PDF), PIN-lock screen wiring,
  BiQuote endpoint adapter (endpoint deliberately not invented)

## Next steps

1. Restore clipped lines / get the code as files instead of PDF.
2. Decide: adapt this WPF reconstruction to the original 8-table
   schema, or rebuild UI in Tauri+Rust per the design plan.
3. Implement Pages + Helpers, wire repositories, then build/test.
