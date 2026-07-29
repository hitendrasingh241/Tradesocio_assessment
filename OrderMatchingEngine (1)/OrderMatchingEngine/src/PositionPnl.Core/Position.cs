namespace PositionPnl.Core;

public sealed class Position
{
    public string Symbol { get; }
    public long NetQty { get; internal set; }
    public decimal AvgPrice { get; internal set; }
    public decimal RealizedPnl { get; internal set; }
    public decimal? LastPrice { get; internal set; }
    public decimal UnrealizedPnl =>
        NetQty == 0 || LastPrice is null
            ? 0m
            : NetQty * (LastPrice.Value - AvgPrice);

    internal Position(string symbol)
    {
        Symbol = symbol;
    }

    public override string ToString() =>
        $"{Symbol}: netQty={NetQty} avgPrice={AvgPrice:0.####} " +
        $"realizedPnl={RealizedPnl:0.####} unrealizedPnl={UnrealizedPnl:0.####}" +
        (LastPrice is null ? " (no market price yet)" : $" lastPrice={LastPrice:0.####}");
}
