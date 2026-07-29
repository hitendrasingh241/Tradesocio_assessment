namespace OrderMatchingEngine.Core;

public sealed class OrderBook
{
    private readonly SortedDictionary<decimal, LinkedList<Order>> _bids =
        new(Comparer<decimal>.Create((a, b) => b.CompareTo(a)));
    private readonly SortedDictionary<decimal, LinkedList<Order>> _asks = new();
    private readonly Dictionary<string, OrderLocation> _index = new();
    private long _nextSequenceNumber = 1;
    private readonly record struct OrderLocation(Side Side, decimal Price, LinkedListNode<Order> Node);
    public List<Trade> Trades { get; } = new();
    public IReadOnlyList<Trade> New(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (_index.ContainsKey(order.Id))
            throw new InvalidOperationException($"Order id '{order.Id}' already exists.");

        var newTrades = new List<Trade>();
        Match(order, newTrades);

        if (order.Quantity > 0)
            Insert(order);

        Trades.AddRange(newTrades);
        return newTrades;
    }
    public bool Cancel(string id)
    {
        if (!_index.TryGetValue(id, out var loc))
            return false;

        RemoveFromLevel(loc);
        _index.Remove(id);
        return true;
    }
    public IReadOnlyList<Trade> Modify(string id, decimal? newPrice, long? newQuantity)
    {
        if (!_index.TryGetValue(id, out var loc))
            throw new InvalidOperationException($"Order id '{id}' not found.");

        var order = loc.Node.Value;
        decimal price = newPrice ?? order.Price;
        long quantity = newQuantity ?? order.Quantity;

        if (price <= 0) throw new ArgumentOutOfRangeException(nameof(newPrice));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(newQuantity));

        bool priceChanged = price != order.Price;
        bool quantityIncreased = quantity > order.Quantity;

        if (!priceChanged && !quantityIncreased)
        {
            order.Quantity = quantity;
            return Array.Empty<Trade>();
        }

        RemoveFromLevel(loc);
        _index.Remove(id);

        var replacement = new Order(order.Id, order.Side, price, quantity);
        return New(replacement);
    }
    public decimal? BestBid => _bids.Count == 0 ? null : _bids.First().Key;
    public decimal? BestAsk => _asks.Count == 0 ? null : _asks.First().Key;
    public IEnumerable<Order> BidsSnapshot() => Levels(_bids);
    public IEnumerable<Order> AsksSnapshot() => Levels(_asks);
    public string Print()
    {
        var w = new System.Text.StringBuilder();
        w.AppendLine("--- Order Book ---");
        w.AppendLine("SELL:");
        foreach (var o in AsksSnapshot().Reverse())
            w.AppendLine($"  {o.Price,10:0.####}  {o.Quantity,8} ({o.Id})");
        w.AppendLine("  -------");
        foreach (var o in BidsSnapshot())
            w.AppendLine($"  {o.Price,10:0.####}  {o.Quantity,8} ({o.Id})");
        w.AppendLine("BUY:");
        return w.ToString();
    }
    private static IEnumerable<Order> Levels(SortedDictionary<decimal, LinkedList<Order>> side)
    {
        foreach (var level in side)
            foreach (var order in level.Value)
                yield return order;
    }
    private void Match(Order incoming, List<Trade> newTrades)
    {
        var opposite = incoming.Side == Side.Buy ? _asks : _bids;

        while (incoming.Quantity > 0 && opposite.Count > 0)
        {
            var bestLevel = opposite.First();
            decimal bestPrice = bestLevel.Key;

            bool crosses = incoming.Side == Side.Buy
                ? incoming.Price >= bestPrice
                : incoming.Price <= bestPrice;
            if (!crosses)
                break;

            var queue = bestLevel.Value;
            var node = queue.First!;

            while (incoming.Quantity > 0 && node != null)
            {
                var resting = node.Value;
                long fillQty = Math.Min(incoming.Quantity, resting.Quantity);

                var trade = incoming.Side == Side.Buy
                    ? new Trade(incoming.Id, resting.Id, resting.Price, fillQty, _nextSequenceNumber++)
                    : new Trade(resting.Id, incoming.Id, resting.Price, fillQty, _nextSequenceNumber++);
                newTrades.Add(trade);

                incoming.Quantity -= fillQty;
                resting.Quantity -= fillQty;

                var next = node.Next;
                if (resting.Quantity == 0)
                {
                    queue.Remove(node);
                    _index.Remove(resting.Id);
                }
                node = next;
            }

            if (queue.Count == 0)
                opposite.Remove(bestPrice);
        }
    }
    private void Insert(Order order)
    {
        order.SequenceNumber = _nextSequenceNumber++;
        var side = order.Side == Side.Buy ? _bids : _asks;

        if (!side.TryGetValue(order.Price, out var queue))
        {
            queue = new LinkedList<Order>();
            side[order.Price] = queue;
        }

        var node = queue.AddLast(order);
        _index[order.Id] = new OrderLocation(order.Side, order.Price, node);
    }
    private void RemoveFromLevel(OrderLocation loc)
    {
        var side = loc.Side == Side.Buy ? _bids : _asks;
        if (!side.TryGetValue(loc.Price, out var queue))
            return;

        queue.Remove(loc.Node);
        if (queue.Count == 0)
            side.Remove(loc.Price);
    }
}