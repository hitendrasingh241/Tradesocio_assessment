using System.Globalization;

namespace PositionPnl.Core;

public sealed class CommandProcessor
{
    private readonly PositionBook _book;

    public CommandProcessor(PositionBook book)
    {
        _book = book ?? throw new ArgumentNullException(nameof(book));
    }

    public IReadOnlyList<string> Execute(string line)
    {
        if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
            return Array.Empty<string>();

        var parts = line.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var verb = parts[0].ToUpperInvariant();

        try
        {
            return verb switch
            {
                "FILL" => ExecuteFill(parts),
                "PRICE" => ExecutePrice(parts),
                "PRINT" => ExecutePrint(parts),
                _ => new[] { $"ERROR unknown command '{parts[0]}'" }
            };
        }
        catch (Exception ex)
        {
            return new[] { $"ERROR {ex.Message}" };
        }
    }

    private List<string> ExecuteFill(string[] parts)
    {
        if (parts.Length != 5)
            return Line("ERROR FILL requires: FILL <symbol> BUY|SELL <price> <qty>");

        string symbol = parts[1];
        FillSide side = ParseSide(parts[2]);
        decimal price = ParseDecimal(parts[3]);
        long qty = ParseLong(parts[4]);

        var position = _book.Fill(symbol, side, price, qty);
        return Line($"ACK FILL {symbol} -> {position}");
    }

    private List<string> ExecutePrice(string[] parts)
    {
        if (parts.Length != 3)
            return Line("ERROR PRICE requires: PRICE <symbol> <price>");

        string symbol = parts[1];
        decimal price = ParseDecimal(parts[2]);

        var position = _book.Price(symbol, price);
        return Line($"ACK PRICE {symbol} -> {position}");
    }

    private List<string> ExecutePrint(string[] parts)
    {
        if (parts.Length == 2)
        {
            var position = _book.Get(parts[1]);
            return Line(position is null ? $"ERROR unknown symbol '{parts[1]}'" : position.ToString());
        }

        if (parts.Length == 1)
        {
            var all = _book.All().ToList();
            return all.Count == 0
                ? Line("(no positions)")
                : all.Select(p => p.ToString()).ToList();
        }

        return Line("ERROR PRINT requires: PRINT [symbol]");
    }

    private static List<string> Line(string s) => new() { s };

    private static FillSide ParseSide(string s) => s.ToUpperInvariant() switch
    {
        "BUY" => FillSide.Buy,
        "SELL" => FillSide.Sell,
        _ => throw new FormatException($"side must be BUY or SELL, got '{s}'")
    };

    private static decimal ParseDecimal(string s) =>
        decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v)
            ? v
            : throw new FormatException($"invalid number '{s}'");

    private static long ParseLong(string s) =>
        long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v)
            ? v
            : throw new FormatException($"invalid quantity '{s}'");
}
