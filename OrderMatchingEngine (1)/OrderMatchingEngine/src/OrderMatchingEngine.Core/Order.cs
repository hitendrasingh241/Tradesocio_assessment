namespace OrderMatchingEngine.Core;

public sealed class Order
{
    public string Id { get; }
    public Side Side { get; }
    public decimal Price { get; internal set; }
    public long Quantity { get; internal set; }
    public long OriginalQuantity { get; internal set; }
    public long SequenceNumber { get; internal set; }

    public Order(string id, Side side, decimal price, long quantity)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Order id must not be empty.", nameof(id));
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

        Id = id;
        Side = side;
        Price = price;
        Quantity = quantity;
        OriginalQuantity = quantity;
    }

    public bool IsFullyFilled => Quantity == 0;

    public override string ToString() =>
        $"{Id} {Side} {Quantity}/{OriginalQuantity}@{Price} seq={SequenceNumber}";
}
