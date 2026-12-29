using System;

namespace DaemonJournal;

internal sealed record MarketQuote(string Symbol, double Mid, double ChangePercent, DateTimeOffset Timestamp, bool Stale, string MarketState, string Source);
