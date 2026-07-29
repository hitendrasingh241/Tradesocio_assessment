using OrderMatchingEngine.Core;
using Xunit;

namespace OrderMatchingEngine.Tests;

public class CommandProcessorTests
{
    [Fact] public void New_Acks_And_Rests() { var cp = new CommandProcessor(new OrderBook()); var output = cp.Execute("NEW b1 BUY 10 5"); Assert.Single(output); Assert.Equal("ACK NEW b1", output[0]); }
    [Fact] public void New_Crossing_ReportsTrade() { var book = new OrderBook(); var cp = new CommandProcessor(book); cp.Execute("NEW s1 SELL 10 5"); var output = cp.Execute("NEW b1 BUY 10 5"); Assert.Equal(2, output.Count); Assert.Equal("ACK NEW b1", output[0]); Assert.StartsWith("TRADE 5@10", output[1]); }
    [Fact] public void Cancel_Unknown_ReportsError() { var output = new CommandProcessor(new OrderBook()).Execute("CANCEL ghost"); Assert.Single(output); Assert.StartsWith("ERROR", output[0]); }
    [Fact] public void Modify_UpdatesOrder() { var book = new OrderBook(); var cp = new CommandProcessor(book); cp.Execute("NEW b1 BUY 10 5"); var output = cp.Execute("MODIFY b1 10 2"); Assert.Equal("ACK MODIFY b1", output[0]); Assert.Equal(2L, book.BidsSnapshot().Single().Quantity); }
    [Fact] public void Print_RendersDepth() { var book = new OrderBook(); var cp = new CommandProcessor(book); cp.Execute("NEW b1 BUY 10 5"); var output = cp.Execute("PRINT"); Assert.Single(output); Assert.Contains("Order Book", output[0]); Assert.Contains("b1", output[0]); }
    [Fact] public void Malformed_ReportsError() { var cp = new CommandProcessor(new OrderBook()); Assert.StartsWith("ERROR", cp.Execute("NEW b1 BUY notaprice 5")[0]); Assert.StartsWith("ERROR", cp.Execute("NEW b1 SIDEWAYS 10 5")[0]); Assert.StartsWith("ERROR", cp.Execute("BOGUS")[0]); }
}
