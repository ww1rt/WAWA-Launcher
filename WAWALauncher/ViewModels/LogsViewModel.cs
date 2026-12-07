using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Serilog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading;
using WAWALauncher.Infrastructure;
using WAWALauncher.Infrastructure.Logging;
using WAWALauncher.Services;

namespace WAWALauncher.ViewModels
{
    public partial class LogsViewModel : ViewModelBase
    {
        private const int Capacity = 500;

        public ObservableCollection<string> Lines { get; } = new();
        private readonly ConcurrentQueue<string> _pending = new();
        private readonly InMemoryLogSink _sink;
        private int _scheduled;

        public LogsViewModel()
        {
            IsActive = true;
        }

        public LogsViewModel(InMemoryLogSink sink)
        {
            _sink = sink;
            IsActive = true;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            foreach (var entry in _sink.Snapshot())
                Enqueue(entry);
            _sink.Entry += OnEntry;
        }

        protected override void OnDeactivated()
        {
            _sink.Entry -= OnEntry;
            _pending.Clear();
            base.OnDeactivated();
        }

        private void OnEntry(LogEntry entry) => Enqueue(entry);

        private void Enqueue(LogEntry entry)
        {
            _pending.Enqueue(entry.Text);
            if (Interlocked.CompareExchange(ref _scheduled, 1, 0) == 0)
                Dispatcher.UIThread.Post(Drain, DispatcherPriority.Background);
        }
        
        private void Drain()
        {
            Interlocked.Exchange(ref _scheduled, 0);
            if (!IsActive) return;
            while(_pending.TryDequeue(out var line))
            {
                Lines.Add(line);
                while (Lines.Count > Capacity) Lines.RemoveAt(0);
            }
        }

        [RelayCommand]
        private void OpenLogsFolder()
        {
            Utilities.Open(CommonConstants.LauncherSpecialFilesPath);
        }
    }
}
