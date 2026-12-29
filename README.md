# Daemon Journal

A mature, terminal-style trading journal for Windows — built for serious
XAUUSD/forex traders who want Bloomberg-grade density without Bloomberg prices.

> **Status (2026-12-30):** Prototype audited; ChatGPT starter source
> reconstruction extracted into `src/` (v0.2.0-source-reconstruction).
> It is **not the original source and not buildable yet** — the 13 Pages,
> Helpers/UI and config JSON are missing, some lines were clipped in the
> source PDF, and its 12-table schema differs from the original app's
> 8-table schema. See `src/README-MISSING-FILES.md` and the verification
> PDF. Daemon is the journal we continue — it replaces the DCT experiment.
>
> **v0.3.0-recovery-notes:** DLL string-extraction artifacts integrated
> under `docs/recovery/` (recovery notes + 2,921-line strings dump).
> `docs/schema.sql` now carries the **exact recovered 8-table schema**
> verbatim (accounts, alerts, flows, reviews, settings, strategies,
> trades, watchlist) with recovered seeds, BiQuote endpoints and colour
> literals. This is reference data recovered from the compiled DLL —
> **still no original source code**; method bodies/signatures were not
> recoverable by string extraction.

## What the prototype already does

- **13 screens:** Dashboard, Trades, Analytics, Watchlist, Market,
  Trade Planner, Calculator, Strategies, Calendar, Accounts, Risk & Prop,
  Reports, Settings
- **Trade journal:** plan / execution / psychology sections, setup checklist
  (HTF bias, liquidity sweep, CHoCH, FVG, killzone), setup grade, mood /
  confidence / sleep / stress, emotion + mistakes, rich-text thesis
- **Analytics:** net P&L, profit factor, average R, expectancy, max drawdown,
  equity curve, R histogram
- **Calculator:** lot size, pip value, stop/target distance, required margin,
  potential P&L; "Add to Trade Planner" / "Save as Planned"
- **Accounts:** Live / Demo / Prop, deposits & withdrawals, leverage
- **Risk & Prop:** daily loss limit, max trades, prop rules
- **Market:** watchlist quotes (XAUUSD, EURUSD, GBPUSD, US30, NAS100, BTCUSD,
  NVDA, OGDC) via the free BiQuote feed, price alerts, session clock
  (Asia / London / New York), economic calendar
- **Reports:** PDF via Windows print dialog, CSV/JSON export + import,
  database backup/restore
- **Settings:** light/dark theme, USD/PKR display currency + rate,
  timezone, PIN lock

## Prototype stack (audited)

| Layer | Prototype |
|---|---|
| UI | WPF, single `MainWindow.xaml`, code-built pages |
| Runtime | .NET 8 (`net8.0`, win-x64), self-contained 69 MB ZIP |
| Data | SQLite (`LocalAppData\Daemon Journal\journal.db`, WAL) |
| Quotes | BiQuote free API (`biquote.io/api/latest`) |
| Calendar | Economic events over the internet |

## Known prototype issues (audit summary)

Full detail: [Daemon Journal Audit & Design PDF](../your_files/Daemon-Journal-Audit-Design-2026-12-30.pdf)
and `docs/PROTOTYPE-INVENTORY.md`.

1. **No source in the package** — only `DaemonJournal.dll` + runtime.
   Continuing means rebuilding the UI layer from the audited inventory
   (the SQLite schema and feature set carry over 1:1).
2. **Single-window, code-built layout** — pages are constructed in code
   (`BuildNavigation`, `ShowPage`), so bars/buttons overflow instead of
   reflowing; one shared `ContentScroll` + `TickerScroll` means nested
   scroll regions fight each other.
3. **Fixed widths** (`set_Width`/`set_MinWidth` throughout) — cards and
   button rows clip on smaller windows / 125–150% Windows scaling.
4. **Light-first theme** with soft-blue nav reads "app", not "terminal";
   no monospace numerals, so P&L columns jitter.
5. **Alerts are stored but not connected** to Windows notifications
   (the app says so itself); OGDC/NAS100 quotes may be unavailable on the
   free feed.

## Design direction

Figma-style screen proposals are in the audit PDF. The short version:

- **Terminal shell:** top command bar (symbol search, session clock, account
  switcher), left icon rail, dense status bar; every screen is a grid of
  panels with 1px borders, 4px radius, no soft shadows.
- **Dark-first** (`#0B0E11` canvas, `#12161C` panels), amber accent
  (Bloomberg), green/red reserved for P&L, tabular monospace numerals.
- **Density first:** KPI strip and equity curve above the fold on Dashboard;
  tables with 28px rows, sticky headers, right-aligned numbers.
- **No overflow by construction:** CSS-grid-style panel layout with
  min/max tracks, wrapping toolbars, one scroll region per panel —
  never nested page scroll.
- Inspiration: Bloomberg Terminal (density, amber), FinceptTerminal
  (panel screens), OpenBB (data engine behind the panels).

## Technology plan

| Option | Verdict |
|---|---|
| **Continue WPF (.NET 8)** | Fastest to a working v1: reuse schema, Windows-native, but XAML layout discipline must be rebuilt (Grid tracks, no fixed widths). |
| **Tauri + Rust + web UI** | Recommended target: Rust core (data, calculations, alerts), HTML/CSS grid UI = overflow solved by construction, small binary, cross-platform later. |
| **Electron** | Rejected: heavy, and the DCT experiment already showed the ceiling. |
| **Flutter** | Possible, but desktop table density + keyboard flow is weaker. |

Roadmap: **v0.2** rebuild shell + Dashboard/Trades/Calculator in the chosen
stack → **v0.3** Analytics + Risk (sizing stack, drawdown governor) →
**v0.4** Market data layer (OpenBB/FRED daily bias card for XAUUSD) →
**v1.0** reports, alerts via Windows notifications, signed installer.

## Repository layout

```
daemon-journal/
├── README.md
├── CHANGELOG.md
├── docs/
│   ├── PROTOTYPE-INVENTORY.md   # audited screens, features, issues
│   ├── schema.sql               # exact recovered 8-table schema + seeds
│   └── recovery/                # DLL recovery notes + strings dump
├── src/
│   ├── README-MISSING-FILES.md  # reconstruction status + missing files
│   └── DaemonJournal/           # extracted ChatGPT reconstruction (46 files)
└── .gitignore
```

Prototype binaries are **not** committed (69 MB runtime, no source value);
the original ZIP stays in Google Drive.
