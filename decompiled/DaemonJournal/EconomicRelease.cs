using System;

namespace DaemonJournal;

internal sealed record EconomicRelease(DateTimeOffset Time, string Currency, string Impact, string Name);
