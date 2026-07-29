using System.Collections.Concurrent;

namespace OrderMatchingEngine.Core;

public sealed class SequentialOrderBookEngine : IDisposable
{
    private readonly OrderBook _book;
    private readonly CommandProcessor _processor;
    private readonly BlockingCollection<WorkItem> _queue = new();
    private readonly Thread _consumerThread;
    private readonly CancellationTokenSource _cts = new();

    private readonly record struct WorkItem(string Line, TaskCompletionSource<IReadOnlyList<string>> Completion);

    public SequentialOrderBookEngine(OrderBook? book = null)
    {
        _book = book ?? new OrderBook();
        _processor = new CommandProcessor(_book);
        _consumerThread = new Thread(ConsumeLoop) { IsBackground = true, Name = "OrderBook-Consumer" };
        _consumerThread.Start();
    }

    public OrderBook Book => _book;
    public Task<IReadOnlyList<string>> Submit(string commandLine)
    {
        var tcs = new TaskCompletionSource<IReadOnlyList<string>>(TaskCreationOptions.RunContinuationsAsynchronously);
        _queue.Add(new WorkItem(commandLine, tcs));
        return tcs.Task;
    }

    private void ConsumeLoop()
    {
        try
        {
            foreach (var item in _queue.GetConsumingEnumerable(_cts.Token))
            {
                try
                {
                    var result = _processor.Execute(item.Line);
                    item.Completion.SetResult(result);
                }
                catch (Exception ex)
                {
                    item.Completion.SetException(ex);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        _queue.CompleteAdding();
        _cts.Cancel();
        _consumerThread.Join(TimeSpan.FromSeconds(2));
        _queue.Dispose();
        _cts.Dispose();
    }
}
