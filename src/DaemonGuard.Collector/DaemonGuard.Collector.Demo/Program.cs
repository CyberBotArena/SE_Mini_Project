using DaemonGuard.Collector;

Console.WriteLine("DaemonGuard Collector demo. Ctrl+C to stop.");
using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
var collector = new ProcessCollectorService(new ConsoleIngestor(), new EmptyFeedback());
try { await collector.RunAsync(stop.Token); }
catch (OperationCanceledException) when (stop.IsCancellationRequested) { }

sealed class EmptyFeedback : IEngineFeedback
{
    public IReadOnlySet<string> GetWhitelistedPaths() => new HashSet<string>(StringComparer.OrdinalIgnoreCase);
}

sealed class ConsoleIngestor : IEngineIngestor
{
    public ValueTask SubmitBatchAsync(IReadOnlyList<ProcessTelemetry> batch, CancellationToken cancellationToken)
    {
        Console.WriteLine($"{DateTime.Now:T}: {batch.Count} processes sampled");
        foreach (var p in batch.OrderByDescending(p => p.WorkingSetMemoryBytes).Take(5))
            Console.WriteLine($"  {p.ProcessId,6} {p.ProcessName,-24} CPU {p.CpuUsage,6:F1}% RAM {p.WorkingSetMemoryBytes / 1048576.0,8:F1} MB Read {p.DiskReadBytesPerSec / 1024,8:F1} KB/s");
        return ValueTask.CompletedTask;
    }
}
