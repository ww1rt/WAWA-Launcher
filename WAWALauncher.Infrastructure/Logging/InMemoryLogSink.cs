using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Display;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace WAWALauncher.Infrastructure.Logging
{
    public sealed class InMemoryLogSink : ILogEventSink
    {
        private static readonly MessageTemplateTextFormatter Formatter =
            new("[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}");

        private readonly RingBuffer<LogEntry> _ring;

        public InMemoryLogSink(int capacity = 512) => _ring = new RingBuffer<LogEntry>(capacity);

        public event Action<LogEntry>? Entry;

        public void Emit(LogEvent logEvent)
        {
            using var writer = new StringWriter();
            Formatter.Format(logEvent, writer);

            var entry = new LogEntry(logEvent.Timestamp, logEvent.Level, writer.ToString().TrimEnd());
            _ring.Add(entry);
            Entry?.Invoke(entry);
        }

        public IReadOnlyList<LogEntry> Snapshot() => _ring.Snapshot();
    }

}
