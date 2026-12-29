# Changelog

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
