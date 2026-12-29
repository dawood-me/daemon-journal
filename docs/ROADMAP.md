# Daemon Journal — Roadmap & Branch Plan

Updated 2026-12-30. Design proposal: `~/workspace/your_files/Daemon-Design-Proposal-2026-12-30.pdf`
(screen PNG variants in `docs/variants/`). No decompiled code is changed by the proposal.

## Version roadmap

| Version | Scope | Branch(es) | Rollback |
|---|---|---|---|
| **v0.5.0 bugfix** | On decompiled WPF code: overflow/scroll fix (grid tracks, per-panel scroll, wrapping toolbars), alerts → Windows notifications, PIN hashed (Argon2id), honest stale/unavailable quotes. No redesign, **no schema change**. | `fix/overflow-scroll`, `fix/alerts-notifications`, `fix/pin-hash` → `develop` → `main`, tag `v0.5.0` | Revert merge commit or reinstall the `v0.4.0-decompiled-source` build. `journal.db` untouched → zero data risk. |
| **v0.6.0 design** | Dark terminal shell (icon rail, command bar, status bar), amber tokens, tabular numerals, **Apple-feel interaction system** (button states, spring motion, frosted glass — see proposal §1.5), all 13 screens on overflow-proof panel grid, keyboard map, density setting. Feature parity only. | `feature/terminal-shell`, `feature/panel-grid`, `feature/apple-feel-motion` → `develop`; beta tags `v0.6.0-beta.1`, `.2`, …; stable `v0.6.0` only after Dawood's visual QA | Shell/theme behind a flag for one release; revert to `v0.5.0` tag / reinstall its installer. DB unchanged. |
| **v0.7.0 finance** | Expectancy dashboard, drawdown governor (enforced in Calculator/Planner), Monte Carlo, XAUUSD macro bias card + bias log, COT panel, OpenBB/FRED macro cache, Fincept-style research-panel layouts. | `feature/expectancy`, `feature/drawdown-governor`, `feature/monte-carlo`, `feature/macro-bias`, `feature/cot-panel`, `feature/openbb-cache`, `feature/research-panels` → `develop` → `main`, tag `v0.7.0` | Per-panel feature flags (off = v0.6 behaviour); additive migration has a tested down-script; v0.6.0 ignores the new tables safely. |
| **v0.8.0+** | Real PDF report engine, broker CSV import, encrypted multi-device backup, Tauri+Rust shell evaluation, signed installer + auto-update. | `feature/*` per item → `develop`; `release/0.8.x` stabilisation branches | Tagged installer kept for every stable; auto DB backup before any migration; feature flags per item. |

Beta discipline (Dawood's rule): beta steps stay small (`v0.6.0-beta.1`, `v0.6.0-beta.2`, …),
a testing deploy is still beta, beta fixes publish to GitHub only and ship to the stable
installer only when Dawood says so. Live visual bugs are the exception — fixed in stable fast.

## Branch plan

```
main        ← always releasable; every stable release tagged (v0.5.0, v0.6.0, …)
 └─ develop ← integration; beta tags cut from here (v0.6.0-beta.N)
     ├─ feature/terminal-shell      (short-lived, PR into develop)
     ├─ feature/apple-feel-motion
     ├─ fix/overflow-scroll
     └─ release/0.8.x               (stabilisation only, merged back to main + develop)
```

Rules:
1. **Never commit directly to `main`.** Everything lands via PR from `feature/*` / `fix/*`
   into `develop`, then a release PR `develop → main`.
2. PR must include screenshots at 1600×1000, 1280×800, 1024×640 and 125% Windows scaling
   (overflow is the historical bug — prove it absent), plus button-state check
   (rest/hover/press/focus/disabled) for any new control.
3. Branch names: `feature/<slug>`, `fix/<slug>`, `release/<x.y>`, `hotfix/<slug>`
   (hotfix branches from `main`, merges back to both `main` and `develop`).
4. Tags: stable `vX.Y.Z`, beta `vX.Y.Z-beta.N`. Every tag gets a GitHub Release with the
   installer ZIP attached, so rollback = download previous tag's installer.
5. Delete merged feature branches; keep `main`, `develop`, active `release/*`.

## Backup & rollback

- **Before every release install and every DB migration:** automatic timestamped copy of
  `journal.db` (+ WAL checkpoint) to `LocalAppData\Daemon Journal\backups\`, keep last 14.
- **Rollback of code:** reinstall previous stable tag's installer (kept on GitHub Releases).
- **Rollback of data:** restore the pre-migration backup from Settings → Backup & data;
  restore verifies SQLite integrity before swapping the file.
- **Rollback of a bad merge:** `git revert` the merge commit on `develop`/`main` — never
  force-push shared branches.

## journal.db unchanged guarantee

- The recovered 8-table schema (`accounts`, `alerts`, `flows`, `reviews`, `settings`,
  `strategies`, `trades`, `watchlist` — see `docs/schema.sql`) is **unchanged through v0.6**.
- v0.7 additions are **new tables only** (`bias_log`, `macro_cache`, `panel_layouts`),
  created by a versioned additive migration (`PRAGMA user_version` bump) with an automatic
  backup first and a tested down-script. Older builds ignore unknown tables.
- No column is renamed, retyped, or dropped without a major version bump **and** Dawood's
  explicit sign-off.
- API keys (FRED/OpenBB/BiQuote) live in the OS credential vault / KeePassXC — never in
  `journal.db`, never in the repo.
- Trade data never leaves the PC except exports Dawood explicitly creates (CSV/JSON/PDF).

## Dawood-reported visual bug (2026-12-30)
- Top timer/session bar section overlaps/climbs over content above it, and its button looks weird. Fix in v0.5 bugfix + v0.6 design: proper bar height/layout, Apple-feel button, manual Start only, no overlap at any scaling.
