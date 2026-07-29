namespace OrderMatchingEngine.Core;

public sealed record Trade(
    string BuyOrderId,
    string SellOrderId,
    decimal Price,
    long Quantity,
    long SequenceNumber)
{
    public override string ToString() =>
        $"TRADE {Quantity}@{Price} buy={BuyOrderId} sell={SellOrderId}";
}
