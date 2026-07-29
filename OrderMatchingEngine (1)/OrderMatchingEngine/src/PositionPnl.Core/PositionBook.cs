namespace PositionPnl.Core;

public sealed class PositionBook
{
    private readonly Dictionary<string, Position> _positions = new();

    public Position Fill(string symbol, FillSide side, decimal price, long quantity)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Symbol must not be empty.", nameof(symbol));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

        var position = GetOrCreate(symbol);
        long signedFillQty = side == FillSide.Buy ? quantity : -quantity;

        if (position.NetQty == 0)
        {
            position.NetQty = signedFillQty;
            position.AvgPrice = price;
        }
        else if (Math.Sign(position.NetQty) == Math.Sign(signedFillQty))
        {
            long existingAbs = Math.Abs(position.NetQty);
            long addedAbs = Math.Abs(signedFillQty);
            long newNetQty = position.NetQty + signedFillQty;

            position.AvgPrice = (existingAbs * position.AvgPrice + addedAbs * price) / (existingAbs + addedAbs);
            position.NetQty = newNetQty;
        }
        else
        {
            int existingSign = Math.Sign(position.NetQty);
            long existingAbs = Math.Abs(position.NetQty);
            long fillAbs = Math.Abs(signedFillQty);
            long closedQty = Math.Min(existingAbs, fillAbs);

            position.RealizedPnl += closedQty * (price - position.AvgPrice) * existingSign;

            long remainingExisting = existingAbs - closedQty;
            long remainingFill = fillAbs - closedQty;

            if (remainingExisting > 0)
            {
                position.NetQty = existingSign * remainingExisting;
            }
            else if (remainingFill > 0)
            {
                int fillSign = Math.Sign(signedFillQty);
                position.NetQty = fillSign * remainingFill;
                position.AvgPrice = price;
            }
            else
            {
                position.NetQty = 0;
                position.AvgPrice = 0m;
            }
        }

        return position;
    }

    public Position Price(string symbol, decimal price)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Symbol must not be empty.", nameof(symbol));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");

        var position = GetOrCreate(symbol);
        position.LastPrice = price;
        return position;
    }

    public Position? Get(string symbol) => _positions.GetValueOrDefault(symbol);

    public IEnumerable<Position> All() => _positions.Values;

    private Position GetOrCreate(string symbol)
    {
        if (!_positions.TryGetValue(symbol, out var position))
        {
            position = new Position(symbol);
            _positions[symbol] = position;
        }
        return position;
    }
}
