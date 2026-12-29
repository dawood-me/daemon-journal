# Changelog

## v0.3.0-recovery-notes — 2026-12-30

- Integrated ChatGPT DLL string-extraction artifacts into
  `docs/recovery/`: `DaemonJournal_DLL_Recovery.txt` (43 lines) and
  `DaemonJournal_DLL_Strings.txt` (2,921 lines, ASCII + UTF-16LE,
  deduplicated). Key identifiers confirmed present: BuildNavigation,
  ShowPage, ContentScroll, TickerScroll, SoftBlueNav, JournalStore,
  TradeRecord, TradeEditorWindow.
- `docs/schema.sql` updated to the exact recovered 8-table schema
  verbatim (accounts, alerts, flows, reviews, settings, strategies,
  trades — incl. the recovered stub statement — watchlist), with
  recovered seed SQL, BiQuote endpoints
  (`/api/latest`, `/api/calendar/upcoming`) and 18 colour literals.
- Honest status: recovery notes/strings only, **no source code**;
  string extraction cannot recover method bodies, full signatures,
  control trees or all metadata (no PDBs/journal.db in archive).

## v0.2.0-source-reconstruction — 2026-12-30

- Extracted the ChatGPT 5-part source reconstruction (64 code blocks)
  into `src/DaemonJournal/` (46 files; Part 5 versions supersede).
- Verified against the original compiled app inventory/schema:
  same 13 screens and feature intent, but a reconstruction — 12-table
  schema vs original 8, different seeds/settings keys, no Pages/
  Helpers/UI/config, PDF-clipped lines. Not buildable yet.
- Added `src/README-MISSING-FILES.md`; verification PDF published
  (Daemon-Source-Verification-2026-12-30.pdf).

## v0.1.0-prototype — 2026-12-30

- Audited the Daemon Journal Windows prototype (Drive ZIP, 69 MB):
  .NET 8 WPF, single MainWindow, SQLite journal, BiQuote quotes.
- Inventoried all 13 screens, features, and the overflow/button/scroll
  issues caused by code-built fixed-width layout.
- Reconstructed the SQLite schema into `docs/schema.sql`.
- Published the audit + Figma-style design proposal PDF
  (Daemon-Journal-Audit-Design-2026-12-30.pdf).
- Repo initialised: README, inventory, schema, .gitignore.
  No binaries or secrets committed.

## Planned

- v0.2.0 — terminal shell rebuild (command bar, icon rail, panel grid),
  Dashboard + Trades + Calculator.
- v0.3.0 — Analytics + Risk & Prop (sizing stack, expectancy,
  drawdown governor, Monte Carlo).
- v0.4.0 — market data layer: OpenBB/FRED XAUUSD daily bias card,
  connected price alerts (Windows notifications).
- v1.0.0 — reports, signed Windows installer, public release.

## v0.4.0-decompiled-source
- Decompiled DaemonJournal.dll with ILSpy (ilspycmd 9.1): 8,556 lines C# across 16 files, MainWindow.cs 6,843 lines (all 13 pages), JournalStore, TradeEditorWindow, PinWindow, MarketData, custom Sqlite layer. BAML resources included. This is the real application logic recovered from IL.
