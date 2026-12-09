using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Infrastructure.Logging
{
    public sealed record LogEntry(DateTimeOffset Timestamp, LogEventLevel Level, string Text);
}
