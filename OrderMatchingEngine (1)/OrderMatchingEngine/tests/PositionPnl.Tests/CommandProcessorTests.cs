using PositionPnl.Core;
using Xunit;

namespace PositionPnl.Tests;

public class CommandProcessorTests
{
    [Fact] public void Fill_Acks_WithPositionSummary() { var o=new CommandProcessor(new PositionBook()).Execute("FILL AAPL BUY 100 10"); Assert.Single(o); Assert.StartsWith("ACK FILL AAPL",o[0]); Assert.Contains("netQty=10",o[0]); }
    [Fact] public void Price_Acks_WithPositionSummary() { var b=new PositionBook(); var c=new CommandProcessor(b); c.Execute("FILL AAPL BUY 100 10"); var o=c.Execute("PRICE AAPL 120"); Assert.StartsWith("ACK PRICE AAPL",o[0]); Assert.Contains("unrealizedPnl=200",o[0]); }
    [Fact] public void Print_WithSymbol_ShowsPosition() { var b=new PositionBook(); var c=new CommandProcessor(b); c.Execute("FILL AAPL BUY 100 10"); var o=c.Execute("PRINT AAPL"); Assert.Single(o); Assert.StartsWith("AAPL:",o[0]); }
    [Fact] public void Print_UnknownSymbol_ReportsError() { Assert.StartsWith("ERROR",new CommandProcessor(new PositionBook()).Execute("PRINT GHOST")[0]); }
    [Fact] public void Print_NoArgs_ShowsAll() { var b=new PositionBook(); var c=new CommandProcessor(b); c.Execute("FILL AAPL BUY 100 10"); c.Execute("FILL MSFT SELL 50 5"); Assert.Equal(2,c.Execute("PRINT").Count); }
    [Fact] public void Print_NoPositions_SaysSo() { var o=new CommandProcessor(new PositionBook()).Execute("PRINT"); Assert.Single(o); Assert.Equal("(no positions)",o[0]); }
    [Fact] public void Malformed_ReportsError() { var c=new CommandProcessor(new PositionBook()); Assert.StartsWith("ERROR",c.Execute("FILL AAPL SIDEWAYS 100 10")[0]); Assert.StartsWith("ERROR",c.Execute("FILL AAPL BUY notaprice 10")[0]); Assert.StartsWith("ERROR",c.Execute("BOGUS")[0]); }
    [Fact] public void BlankAndComment_Ignored() { var c=new CommandProcessor(new PositionBook()); Assert.Empty(c.Execute("")); Assert.Empty(c.Execute("   ")); Assert.Empty(c.Execute("# a comment")); }
}
