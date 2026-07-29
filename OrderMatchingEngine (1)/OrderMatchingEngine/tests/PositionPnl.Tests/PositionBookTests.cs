using PositionPnl.Core;
using Xunit;

namespace PositionPnl.Tests;

public class PositionBookTests
{
    [Fact] public void OpenLong_SetsNetQtyAndAvgPrice() { var p=new PositionBook().Fill("AAPL",FillSide.Buy,100m,10); Assert.Equal(10L,p.NetQty); Assert.Equal(100m,p.AvgPrice); Assert.Equal(0m,p.RealizedPnl); }
    [Fact] public void OpenShort_SetsNegativeNetQty() { var p=new PositionBook().Fill("AAPL",FillSide.Sell,100m,10); Assert.Equal(-10L,p.NetQty); Assert.Equal(100m,p.AvgPrice); }
    [Fact] public void AddToLong_WeightsAveragePrice() { var b=new PositionBook(); b.Fill("AAPL",FillSide.Buy,100m,10); var p=b.Fill("AAPL",FillSide.Buy,110m,10); Assert.Equal(20L,p.NetQty); Assert.Equal(105m,p.AvgPrice); }
    [Fact] public void AddToShort_WeightsAveragePrice() { var b=new PositionBook(); b.Fill("AAPL",FillSide.Sell,100m,10); var p=b.Fill("AAPL",FillSide.Sell,120m,10); Assert.Equal(-20L,p.NetQty); Assert.Equal(110m,p.AvgPrice); }
    [Fact] public void PartialCloseLong_RealizesProportionalPnl() { var b=new PositionBook(); b.Fill("AAPL",FillSide.Buy,100m,10); var p=b.Fill("AAPL",FillSide.Sell,110m,4); Assert.Equal(6L,p.NetQty); Assert.Equal(100m,p.AvgPrice); Assert.Equal(40m,p.RealizedPnl); }
    [Fact] public void FullCloseLong_RealizesAllPnl_Flattens() { var b=new PositionBook(); b.Fill("AAPL",FillSide.Buy,100m,10); var p=b.Fill("AAPL",FillSide.Sell,90m,10); Assert.Equal(0L,p.NetQty); Assert.Equal(0m,p.AvgPrice); Assert.Equal(-100m,p.RealizedPnl); }
    [Fact] public void UnrealizedPnl_ZeroBeforeAnyPrice() { var p=new PositionBook().Fill("AAPL",FillSide.Buy,100m,10); Assert.Equal(0m,p.UnrealizedPnl); }
    [Fact] public void Symbols_AreIndependent() { var b=new PositionBook(); b.Fill("AAPL",FillSide.Buy,100m,10); b.Fill("MSFT",FillSide.Sell,50m,5); Assert.Equal(10L,b.Get("AAPL")!.NetQty); Assert.Equal(-5L,b.Get("MSFT")!.NetQty); Assert.Equal(2,b.All().Count()); }
    [Theory]
    [InlineData(0, 10)]
    [InlineData(100, 0)]
    [InlineData(-5, 10)]
    public void InvalidFillPriceOrQuantity_Throws(decimal price, long quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PositionBook().Fill("AAPL", FillSide.Buy, price, quantity));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EmptySymbol_Throws(bool usePrice)
    {
        if (usePrice)
            Assert.Throws<ArgumentException>(() => new PositionBook().Price("", 100m));
        else
            Assert.Throws<ArgumentException>(() => new PositionBook().Fill("", FillSide.Buy, 100m, 10));
    }
    [Fact] public void UnknownSymbol_ReturnsNull() { Assert.Null(new PositionBook().Get("GHOST")); }
}
