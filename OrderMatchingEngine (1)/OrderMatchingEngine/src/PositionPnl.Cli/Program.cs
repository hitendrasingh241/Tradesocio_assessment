using PositionPnl.Core;

var book = new PositionBook();
var processor = new CommandProcessor(book);

using TextReader reader = args.Length > 0
    ? new StreamReader(args[0])
    : Console.In;

string? line;
while ((line = reader.ReadLine()) != null)
{
    foreach (var output in processor.Execute(line))
        Console.WriteLine(output);
}
