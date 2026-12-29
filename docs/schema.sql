-- Daemon Journal — EXACT SQLite schema recovered from DaemonJournal.dll
-- (169,472 bytes) via printable-string extraction, 2026-12-30.
-- Source: docs/recovery/DaemonJournal_DLL_Recovery.txt
-- Database file: %LocalAppData%\Daemon Journal\journal.db (WAL mode).
-- 8 tables. Statements below are verbatim as recovered, in recovered order.
-- NOTE: two trades statements were recovered — a stub
-- (id, symbol) and the full definition; both are kept for fidelity.
-- With IF NOT EXISTS, whichever runs first wins in the original app.

PRAGMA journal_mode = WAL;

CREATE TABLE IF NOT EXISTS accounts(name TEXT PRIMARY KEY,type TEXT,balance REAL,currency TEXT,leverage REAL);
CREATE TABLE IF NOT EXISTS alerts(id INTEGER PRIMARY KEY AUTOINCREMENT,symbol TEXT,condition TEXT,price REAL,enabled INTEGER DEFAULT 1);
CREATE TABLE IF NOT EXISTS flows(id INTEGER PRIMARY KEY AUTOINCREMENT,account TEXT,day TEXT,type TEXT,amount REAL,note TEXT);
CREATE TABLE IF NOT EXISTS reviews(day TEXT PRIMARY KEY,well TEXT,mistake TEXT,focus TEXT);
CREATE TABLE IF NOT EXISTS settings(key TEXT PRIMARY KEY,value TEXT);
CREATE TABLE IF NOT EXISTS strategies(name TEXT PRIMARY KEY,state TEXT,rules TEXT,notes TEXT);
CREATE TABLE IF NOT EXISTS trades(id INTEGER PRIMARY KEY AUTOINCREMENT,symbol TEXT);
CREATE TABLE IF NOT EXISTS trades(id INTEGER PRIMARY KEY AUTOINCREMENT,symbol TEXT,direction TEXT,state TEXT,account TEXT,strategy TEXT,session TEXT,grade TEXT,entry REAL,stop REAL,target REAL,exit REAL,lots REAL,risk_pct REAL,spread REAL,swap REAL,commission REAL,pnl REAL,mood REAL,confidence REAL,sleep REAL,stress REAL,followed INTEGER,emotion TEXT,mistakes TEXT,notes_rtf TEXT,checklist INTEGER,opened TEXT,closed TEXT);
CREATE TABLE IF NOT EXISTS watchlist(symbol TEXT PRIMARY KEY);

-- Recovered seed SQL (verbatim; $n / $s are bound parameters in the app):
INSERT OR IGNORE INTO accounts(name,type,balance,currency,leverage) VALUES('Live','Live',12480,'USD',100),('Demo','Demo',50000,'USD',100),('Prop','Prop',50000,'USD',100);
INSERT OR IGNORE INTO settings(key,value) VALUES('currency','USD'),('activeAccount','Live'),('theme','Light'),('timezone','Asia/Karachi'),('usdPkrRate',''),('pin',''),('dailyLimit','600'),('maxTrades','5'),('backup','');
-- INSERT OR IGNORE INTO strategies(name,state,rules,notes) VALUES($n,'Active','','')
INSERT OR IGNORE INTO strategies(name,state,rules,notes) VALUES('London Sweep','Active','HTF bias aligned
Liquidity swept
CHoCH confirmed
FVG at entry
Inside killzone',''),('NY Reversal','Active','',''),('Asia Range Break','Testing','',''),('Old Breaker Model','Retired','','');
-- INSERT OR IGNORE INTO watchlist(symbol) VALUES($s)
INSERT OR IGNORE INTO watchlist(symbol) VALUES('XAUUSD'),('EURUSD'),('GBPUSD'),('US30'),('NAS100'),('BTCUSD'),('NVDA'),('OGDC');

-- Recovered API endpoints:
--   https://biquote.io/api/calendar/upcoming?limit=100&countries=US,EU,GB,JP
--   https://biquote.io/api/latest?
--
-- Recovered color literals:
--   #00A85A, #0B1A33, #0F4FE2, #12B76A, #1764F5, #1A5CFF, #5B6B86,
--   #667085, #8A97AD, #D5E0F2, #E3E9F3, #E7F8EF, #EAF1FF, #F04438,
--   #F28A00, #F4F7FC, #F79009, #FEECEB
--
-- Recovered type/class-like identifiers (string-based candidates,
-- not guaranteed exhaustive):
--   Account, AccountsPage, AnalyticsPage, CalculatorPage, CalendarPage,
--   DashboardPage, JournalStore, MarketData, MarketPage, MarketQuote,
--   ReportsPage, RiskPage, SettingsPage, StrategiesPage, Strategy,
--   TradeCard, TradeEditorWindow, TradePlannerPage, TradeRecord,
--   TradesPage, Watchlist, LegacyPlannerOrCalculator, LegacyWatchlistPage
--
-- Limitations: no original source, PDBs, or journal.db in the archive;
-- string extraction does not recover method bodies, full signatures,
-- control trees, or all metadata. See docs/recovery/.
