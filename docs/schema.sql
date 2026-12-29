-- Daemon Journal — SQLite schema reconstructed from the v1.0.0 prototype
-- (CREATE TABLE statements recovered from DaemonJournal.dll, 2026-12-30).
-- Database file: LocalAppData\Daemon Journal\journal.db (WAL mode).

PRAGMA journal_mode = WAL;

CREATE TABLE IF NOT EXISTS accounts (
  name     TEXT PRIMARY KEY,
  type     TEXT DEFAULT 'Live',      -- Live / Demo / Prop
  balance  REAL DEFAULT 0,
  currency TEXT DEFAULT 'USD',
  leverage REAL DEFAULT 100
);

CREATE TABLE IF NOT EXISTS trades (
  id          INTEGER PRIMARY KEY AUTOINCREMENT,
  symbol      TEXT,
  direction   TEXT,                   -- Long / Short
  state       TEXT,                   -- Planned / Open / Closed
  account     TEXT,
  strategy    TEXT,
  session     TEXT,                   -- Asia / London / New York
  grade       TEXT,                   -- setup grade
  entry       REAL,
  stop        REAL,
  target      REAL,
  exit        REAL,
  lots        REAL,
  risk_pct    REAL,
  spread      REAL,
  swap        REAL,
  commission  REAL,
  pnl         REAL,
  mood        REAL,                   -- 1-5
  confidence  REAL,                   -- 1-5
  sleep       REAL,                   -- 1-5
  stress      REAL,                   -- 1-5
  followed    INTEGER,                -- followed the plan?
  emotion     TEXT,
  mistakes    TEXT,
  notes_rtf   TEXT,                   -- rich-text thesis / lessons
  checklist   INTEGER,                -- setup checklist score
  opened      TEXT,
  closed      TEXT
);

CREATE TABLE IF NOT EXISTS strategies (
  name  TEXT PRIMARY KEY,
  state TEXT DEFAULT 'Active',        -- Active / Testing / Retired
  rules TEXT DEFAULT '',              -- checklist, one rule per line
  notes TEXT DEFAULT ''
);

CREATE TABLE IF NOT EXISTS watchlist (
  symbol TEXT PRIMARY KEY
);

CREATE TABLE IF NOT EXISTS settings (
  key   TEXT PRIMARY KEY,
  value TEXT
);
-- seeded keys: currency, activeAccount, theme, timezone,
--              usdPkrRate, pin, dailyLimit, maxTrades, backup

CREATE TABLE IF NOT EXISTS reviews (
  day     TEXT PRIMARY KEY,
  well    TEXT,
  mistake TEXT,
  focus   TEXT
);

CREATE TABLE IF NOT EXISTS flows (
  id      INTEGER PRIMARY KEY AUTOINCREMENT,
  account TEXT,
  day     TEXT,
  type    TEXT,                       -- Deposit / Withdrawal
  amount  REAL,
  note    TEXT
);

CREATE TABLE IF NOT EXISTS alerts (
  id        INTEGER PRIMARY KEY AUTOINCREMENT,
  symbol    TEXT,
  condition TEXT,
  price     REAL,
  enabled   INTEGER DEFAULT 1
);

-- Prototype seed data (for reference; do not ship personal balances):
-- accounts:   Live 12480 USD, Demo 50000 USD, Prop 50000 USD (leverage 100)
-- strategies: London Sweep (Active), NY Reversal (Active),
--             Asia Range Break (Testing), Old Breaker Model (Retired)
-- watchlist:  XAUUSD EURUSD GBPUSD US30 NAS100 BTCUSD NVDA OGDC
