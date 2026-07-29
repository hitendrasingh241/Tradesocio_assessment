using OrderMatchingEngine.Core;
using Xunit;

namespace OrderMatchingEngine.Tests;

public class SequentialOrderBookEngineTests
{
    [Fact]
    public void ConcurrentProducers_NoLostOrCorruptedFills()
    {
        using var engine = new SequentialOrderBookEngine();
        const int sellCount = 50;
        var sellTasks = new List<Task<IReadOnlyList<string>>>();
        Parallel.For(0, sellCount, i =>
        {
            var task = engine.Submit($"NEW s{i} SELL {100 + i} 1");
            lock (sellTasks) sellTasks.Add(task);
        });
        Task.WaitAll(sellTasks.ToArray());
        var buyResult = engine.Submit($"NEW buy1 BUY 1000 {sellCount}").GetAwaiter().GetResult();
        Assert.Equal(sellCount, buyResult.Count(l => l.StartsWith("TRADE")));
        Assert.Null(engine.Book.BestAsk);
        Assert.Null(engine.Book.BestBid);
    }
}
