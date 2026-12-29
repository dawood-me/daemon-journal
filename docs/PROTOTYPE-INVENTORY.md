# Daemon Journal — Prototype Inventory (audit, 2026-12-30)

Source: `DaemonJournal-Windows.zip` from Google Drive (69 MB, 478 files).
Contents: `DaemonJournal.exe` (4.6 KB launcher), `app/DaemonJournal.dll`
(169 KB, the whole app), `app/*.json`, `Readme.txt`, and a bundled .NET 8
runtime (win-x64). **No source code, no XAML files, no screenshots.**
Nothing was executed; this inventory is from package metadata and the
DLL's string/metadata tables.

## Stack

- **WPF on .NET 8** — `Microsoft.WindowsDesktop.App 8.0`, `net8.0`,
  single window (`MainWindow.xaml`, compiled BAML), `App.xaml` resources
  (brushes: Canvas/Card/Ink/Muted/Line, Primary/Outline buttons,
  Profit/Loss, SoftBlueNav).
- Pages are **built in code** (`BuildNavigation`, `ShowPage`,
  `NavigationButton`, `navButtons`) rather than declared per-screen XAML.
- **SQLite** via `winsqlite3.dll`, WAL mode,
  `LocalAppData\Daemon Journal\journal.db` — schema in `schema.sql`.
- **Quotes:** BiQuote free API (`https://biquote.io/api/latest?symbols=…`),
  fields incl. `dayDiffPercent`, `marketState`, `stale`.
- **Calendar:** economic releases fetched online.
- **Reports:** print dialog (Microsoft Print to PDF), CSV/JSON export/import,
  DB backup/restore.
- Fonts: Segoe UI. Accent colours in code: `#1764F5` blue, `#00A85A`
  profit green, `#F28A00` orange, `#667085` muted.

## Screens (13)

| Screen | What it does |
|---|---|
| Dashboard | KPI cards (net P&L, profit factor, avg R, expectancy, max DD), equity curve, today card, open/recent trades, session clock |
| Trades | Trade cards/table, filters, new/edit trade (plan, execution, psychology) |
| Analytics | Closed-trade stats, gross P&L, R histogram, mistakes summary |
| Watchlist | Symbols + quotes, add/remove, price alerts (stored, not yet notified) |
| Market | Quote board, ticker scroll, session times (Asia/London/NY) |
| Trade Planner | Planned trades from calculator, setup checklist + grade |
| Calculator | Lot size, pip value, SL/TP distance, margin, potential P&L |
| Strategies | Strategy list, rules checklist, notes, state (Active/Testing/Retired) |
| Calendar | Upcoming economic releases |
| Accounts | Live/Demo/Prop balances, deposits/withdrawals (flows) |
| Risk & Prop | Daily loss limit, max trades, prop guardrails |
| Reports | PDF report options, equity curve + trade list + mistakes, CSV/JSON |
| Settings | Theme, currency USD/PKR + rate, timezone, PIN, backup |

Seed data: accounts Live/Demo/Prop; strategies London Sweep, NY Reversal,
Asia Range Break, Old Breaker Model; watchlist XAUUSD, EURUSD, GBPUSD,
US30, NAS100, BTCUSD, NVDA, OGDC. Checklist: HTF bias aligned, liquidity
swept, CHoCH confirmed, FVG at entry, inside killzone.

## Overflow / button / scroll issues (root causes)

Evidence is structural (no source, no runtime screenshots), matching the
reported broken bars/buttons/scrolls:

1. **Code-built fixed-width layout.** The DLL sets `Width`/`MinWidth`/
   `Height`/`MinHeight`/`ColumnWidth` programmatically across pages.
   Fixed pixel widths + WPF's default no-reflow = cards, button rows and
   the top bar clip or overflow when the window shrinks or Windows
   scaling is 125–150%.
2. **One shared scroll region.** A single `ContentScroll` wraps every page
   while `TickerScroll` scrolls the market ticker horizontally; pages
   with their own lists (trades, watchlist, calendar) nest inside it, so
   wheel scrolling is captured by the wrong region and horizontal
   overflow hides behind the vertical scrollbar.
3. **UniformGrid KPI rows** force equal-width cards; long values
   (PKR amounts, 6-figure balances) squeeze or truncate instead of the
   grid reflowing to fewer columns.
4. **WrapPanel toolbars** wrap unpredictably mid-button-row; nav is a
   fixed button stack (`SoftBlueNav`) with 13 destinations — at small
   heights the lower items (Reports/Settings) fall off with no nav scroll.
5. **No responsive breakpoints** — nothing in the metadata suggests
   size-class handling; the design assumes one window size.
6. **Light-first soft theme** (soft-blue nav, rounded cards) reads
   consumer-app, not terminal; proportional Segoe UI numerals make
   P&L/R columns jitter and misalign.
7. **Half-connected features:** alerts saved but Windows notifications
   "will appear when alert rules are connected"; free-feed coverage gaps
   (OGDC, NAS100 may show "Unavailable"/"No quote"); PDF = print dialog
   only; PIN stored as a settings value (hashing unverifiable from strings).

## Verdict

The **domain model is right** — schema, checklist, psychology fields,
accounts/prop, calculator→planner flow are exactly what a serious journal
needs, and they carry over unchanged. The **UI layer must be rebuilt**:
declared layout with grid tracks and min/max constraints (or a web-grid UI
in Tauri/Rust), dark terminal theme, tabular numerals, one scroll region
per panel. See the design PDF for per-screen proposals.
