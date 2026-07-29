using System.Globalization;

namespace OrderMatchingEngine.Core;

public sealed class CommandProcessor
{
    private readonly OrderBook _book;
    public CommandProcessor(OrderBook book)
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
                "NEW" => ExecuteNew(parts),
                "CANCEL" => ExecuteCancel(parts),
                "MODIFY" => ExecuteModify(parts),
                "PRINT" => new[] { _book.Print() },
                _ => new[] { $"ERROR unknown command '{parts[0]}'" }
            };
        }
        catch (Exception ex)
        {
            return new[] { $"ERROR {ex.Message}" };
        }
    }

    private List<string> ExecuteNew(string[] parts)
    {
        if (parts.Length != 5)
            return Line("ERROR NEW requires: NEW <id> BUY|SELL <price> <qty>");

        string id = parts[1];
        Side side = ParseSide(parts[2]);
        decimal price = ParseDecimal(parts[3]);
        long qty = ParseLong(parts[4]);

        var order = new Order(id, side, price, qty);
        var trades = _book.New(order);

        var output = new List<string> { $"ACK NEW {id}" };
        output.AddRange(trades.Select(t => t.ToString()));
        return output;
    }

    private List<string> ExecuteCancel(string[] parts)
    {
        if (parts.Length != 2)
            return Line("ERROR CANCEL requires: CANCEL <id>");

        bool ok = _book.Cancel(parts[1]);
        return Line(ok ? $"ACK CANCEL {parts[1]}" : $"ERROR unknown order '{parts[1]}'");
    }

    private List<string> ExecuteModify(string[] parts)
    {
        if (parts.Length != 4)
            return Line("ERROR MODIFY requires: MODIFY <id> <price> <qty>");

        string id = parts[1];
        decimal price = ParseDecimal(parts[2]);
        long qty = ParseLong(parts[3]);

        var trades = _book.Modify(id, price, qty);
        var output = new List<string> { $"ACK MODIFY {id}" };
        output.AddRange(trades.Select(t => t.ToString()));
        return output;
    }

    private static List<string> Line(string s) => new() { s };

    private static Side ParseSide(string s) => s.ToUpperInvariant() switch
    {
        "BUY" => Side.Buy,
        "SELL" => Side.Sell,
        _ => throw new FormatException($"side must be BUY or SELL, got '{s}'")
    };

    private static decimal ParseDecimal(string s) =>
        decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v)
            ? v
            : throw new FormatException($"invalid price '{s}'");

    private static long ParseLong(string s) =>
        long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v)
            ? v
            : throw new FormatException($"invalid quantity '{s}'");
}
