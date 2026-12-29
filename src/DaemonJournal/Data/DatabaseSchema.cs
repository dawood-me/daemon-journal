// Extracted from ChatGPT reconstruction chat (Parts 1-5), 2026-12-30.
// WARNING: source PDF print clipped some long lines at the right edge;
// obvious truncations repaired, others may remain. Not verified buildable.
namespace DaemonJournal.Data;
public static class DatabaseSchema
{
public const string CreateTables = """
CREATE TABLE IF NOT EXISTS schema_info (
id INTEGER PRIMARY KEY CHECK (id = 1),
version INTEGER NOT NULL,
updated_at TEXT NOT NULL
);
INSERT OR IGNORE INTO schema_info
(id, version, updated_at)
VALUES (1, 1, CURRENT_TIMESTAMP);

CREATE TABLE IF NOT EXISTS accounts (
id INTEGER PRIMARY KEY AUTOINCREMENT,
name TEXT NOT NULL,
account_type TEXT NOT NULL
CHECK (account_type IN ('Live','Demo','P
broker TEXT DEFAULT '',
currency TEXT NOT NULL DEFAULT 'USD',
initial_balance REAL NOT NULL DEFAULT 0,
current_balance REAL NOT NULL DEFAULT 0,
is_active INTEGER NOT NULL DEFAULT 0,
created_at TEXT NOT NULL DEFAULT CURRENT_TIM
updated_at TEXT
);

CREATE TABLE IF NOT EXISTS strategies (
id INTEGER PRIMARY KEY AUTOINCREMENT,
name TEXT NOT NULL UNIQUE,
description TEXT DEFAULT '',
market_type TEXT DEFAULT 'Forex',
rules TEXT DEFAULT '',
timeframe TEXT DEFAULT '',
is_active INTEGER NOT NULL DEFAULT 1,
created_at TEXT NOT NULL DEFAULT CURRENT_TIM
);

CREATE TABLE IF NOT EXISTS trades (
id INTEGER PRIMARY KEY AUTOINCREMENT,
account_id INTEGER NOT NULL,
strategy_id INTEGER,
symbol TEXT NOT NULL,
direction TEXT NOT NULL
CHECK (direction IN ('Buy','Sell')),
status TEXT NOT NULL DEFAULT 'Planned'
CHECK (status IN ('Planned','Open','Clos
entry_price REAL NOT NULL,
stop_loss REAL NOT NULL,
take_profit REAL NOT NULL,
exit_price REAL,
lot_size REAL NOT NULL DEFAULT 0,
risk_percent REAL NOT NULL DEFAULT 1,
risk_amount REAL NOT NULL DEFAULT 0,
reward_amount REAL NOT NULL DEFAULT 0,
profit_loss REAL NOT NULL DEFAULT 0,
pips REAL NOT NULL DEFAULT 0,
r_multiple REAL NOT NULL DEFAULT 0,
commission REAL NOT NULL DEFAULT 0,
swap REAL NOT NULL DEFAULT 0,
setup_grade TEXT DEFAULT '',
trade_session TEXT DEFAULT '',
entry_time TEXT,
exit_time TEXT,
notes TEXT DEFAULT '',
created_at TEXT NOT NULL DEFAULT CURRENT_TIM
updated_at TEXT,
FOREIGN KEY (account_id)
REFERENCES accounts(id) ON DELETE RESTRI
FOREIGN KEY (strategy_id)
REFERENCES strategies(id) ON DELETE SET
);

CREATE TABLE IF NOT EXISTS trade_checklists (
id INTEGER PRIMARY KEY AUTOINCREMENT,
trade_id INTEGER NOT NULL UNIQUE,
htf_bias INTEGER NOT NULL DEFAULT 0,

liquidity_sweep INTEGER NOT NULL DEFAULT 0,
choch INTEGER NOT NULL DEFAULT 0,
fvg INTEGER NOT NULL DEFAULT 0,
killzone INTEGER NOT NULL DEFAULT 0,
checklist_score INTEGER NOT NULL DEFAULT 0,
FOREIGN KEY (trade_id)
REFERENCES trades(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS trade_psychology (
id INTEGER PRIMARY KEY AUTOINCREMENT,
trade_id INTEGER NOT NULL UNIQUE,
mood INTEGER NOT NULL DEFAULT 3,
confidence INTEGER NOT NULL DEFAULT 3,
sleep INTEGER NOT NULL DEFAULT 3,
stress INTEGER NOT NULL DEFAULT 3,
emotional_notes TEXT DEFAULT '',
FOREIGN KEY (trade_id)
REFERENCES trades(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS watchlist (
id INTEGER PRIMARY KEY AUTOINCREMENT,
symbol TEXT NOT NULL UNIQUE,
display_name TEXT DEFAULT '',
asset_type TEXT DEFAULT 'Forex',
target_price REAL,
alert_enabled INTEGER NOT NULL DEFAULT 0,
notes TEXT DEFAULT '',
created_at TEXT NOT NULL DEFAULT CURRENT_TIM
);

CREATE TABLE IF NOT EXISTS market_quotes (
id INTEGER PRIMARY KEY AUTOINCREMENT,
symbol TEXT NOT NULL UNIQUE,
bid REAL,
ask REAL,
last_price REAL,
change_percent REAL DEFAULT 0,
previous_price REAL,
updated_at TEXT NOT NULL DEFAULT CURRENT_TIM
);

CREATE TABLE IF NOT EXISTS risk_profiles (
id INTEGER PRIMARY KEY AUTOINCREMENT,
account_id INTEGER NOT NULL UNIQUE,
risk_per_trade REAL NOT NULL DEFAULT 1,
daily_loss_limit REAL NOT NULL DEFAULT 5,
max_drawdown REAL NOT NULL DEFAULT 10,

profit_target REAL NOT NULL DEFAULT 10,
max_trades_per_day INTEGER NOT NULL DEFAULT
max_open_trades INTEGER NOT NULL DEFAULT 3,
prop_firm_name TEXT DEFAULT '',
challenge_phase TEXT DEFAULT '',
FOREIGN KEY (account_id)
REFERENCES accounts(id) ON DELETE CASCAD
);

CREATE TABLE IF NOT EXISTS app_settings (
setting_key TEXT PRIMARY KEY,
setting_value TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS security_settings (
id INTEGER PRIMARY KEY CHECK (id = 1),
pin_hash TEXT DEFAULT '',
pin_salt TEXT DEFAULT '',
is_enabled INTEGER NOT NULL DEFAULT 0,
failed_attempts INTEGER NOT NULL DEFAULT 0,
lockout_until TEXT,
updated_at TEXT NOT NULL DEFAULT CURRENT_TIM
);
INSERT OR IGNORE INTO security_settings (id)
VALUES (1);

CREATE TABLE IF NOT EXISTS equity_snapshots (
id INTEGER PRIMARY KEY AUTOINCREMENT,
account_id INTEGER NOT NULL,
balance REAL NOT NULL,
equity REAL NOT NULL,
floating_pnl REAL NOT NULL DEFAULT 0,
recorded_at TEXT NOT NULL DEFAULT CURRENT_TI
FOREIGN KEY (account_id)
REFERENCES accounts(id) ON DELETE CASCAD
);

CREATE INDEX IF NOT EXISTS idx_trades_account
ON trades(account_id);
CREATE INDEX IF NOT EXISTS idx_trades_status
ON trades(status);
CREATE INDEX IF NOT EXISTS idx_trades_symbol
ON trades(symbol);
CREATE INDEX IF NOT EXISTS idx_trades_entry_time
ON trades(entry_time);

CREATE INDEX IF NOT EXISTS idx_trades_strategy
ON trades(strategy_id);
CREATE INDEX IF NOT EXISTS idx_equity_account_da
ON equity_snapshots(account_id, recorded_at);
""";
}
