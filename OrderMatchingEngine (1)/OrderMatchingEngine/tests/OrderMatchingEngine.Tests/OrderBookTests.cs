using OrderMatchingEngine.Core;
using Xunit;

namespace OrderMatchingEngine.Tests;

public class OrderBookTests
{
    [Fact] public void NewOrder_NoCross_RestsOnBook() { var book = new OrderBook(); var trades = book.New(new Order("b1", Side.Buy, 10m, 5)); Assert.Empty(trades); Assert.Equal(10m, book.BestBid); Assert.Null(book.BestAsk); }
    [Fact] public void Cross_FullFill_SingleLevel() { var book = new OrderBook(); book.New(new Order("s1", Side.Sell, 10m, 5)); var trades = book.New(new Order("b1", Side.Buy, 10m, 5)); Assert.Single(trades); Assert.Equal(5L, trades[0].Quantity); Assert.Equal(10m, trades[0].Price); Assert.Null(book.BestBid); Assert.Null(book.BestAsk); }
    [Fact] public void Cross_PartialFill_RemainderRests() { var book = new OrderBook(); book.New(new Order("s1", Side.Sell, 10m, 5)); var trades = book.New(new Order("b1", Side.Buy, 10m, 8)); Assert.Single(trades); Assert.Equal(5L, trades[0].Quantity); Assert.Equal(10m, book.BestBid); Assert.Null(book.BestAsk); Assert.Equal(3L, book.BidsSnapshot().Single().Quantity); }
    [Fact] public void Cross_SweepsMultiplePriceLevels() { var book = new OrderBook(); book.New(new Order("s1", Side.Sell, 9m, 3)); book.New(new Order("s2", Side.Sell, 10m, 3)); book.New(new Order("s3", Side.Sell, 11m, 10)); var trades = book.New(new Order("b1", Side.Buy, 10m, 7)); Assert.Equal(2, trades.Count); Assert.Equal(3L, trades[0].Quantity); Assert.Equal(9m, trades[0].Price); Assert.Equal(3L, trades[1].Quantity); Assert.Equal(10m, trades[1].Price); Assert.Equal(10m, book.BestBid); Assert.Equal(11m, book.BestAsk); }
    [Fact] public void PriceTimePriority_FifoAtSameLevel() { var book = new OrderBook(); book.New(new Order("s1", Side.Sell, 10m, 5)); book.New(new Order("s2", Side.Sell, 10m, 5)); var trades = book.New(new Order("b1", Side.Buy, 10m, 5)); Assert.Single(trades); Assert.Equal("s1", trades[0].SellOrderId); var resting = book.AsksSnapshot().Single(); Assert.Equal("s2", resting.Id); Assert.Equal(5L, resting.Quantity); }
    [Fact] public void Modify_QuantityDecrease_KeepsPriority() { var book = new OrderBook(); book.New(new Order("s1", Side.Sell, 10m, 5)); book.New(new Order("s2", Side.Sell, 10m, 5)); book.Modify("s1", null, 2); var trades = book.New(new Order("b1", Side.Buy, 10m, 3)); Assert.Equal(2, trades.Count); Assert.Equal("s1", trades[0].SellOrderId); Assert.Equal(2L, trades[0].Quantity); Assert.Equal("s2", trades[1].SellOrderId); Assert.Equal(1L, trades[1].Quantity); }
    [Fact] public void Modify_QuantityIncrease_LosesPriority() { var book = new OrderBook(); book.New(new Order("s1", Side.Sell, 10m, 5)); book.New(new Order("s2", Side.Sell, 10m, 5)); book.Modify("s1", null, 8); var trades = book.New(new Order("b1", Side.Buy, 10m, 5)); Assert.Single(trades); Assert.Equal("s2", trades[0].SellOrderId); }
    [Fact] public void Modify_PriceChange_CanTriggerTrade() { var book = new OrderBook(); book.New(new Order("b1", Side.Buy, 9m, 5)); book.New(new Order("s1", Side.Sell, 10m, 5)); var trades = book.Modify("s1", 9m, 5); Assert.Single(trades); Assert.Equal("b1", trades[0].BuyOrderId); Assert.Equal("s1", trades[0].SellOrderId); Assert.Equal(9m, trades[0].Price); }
    [Fact] public void DuplicateOrderId_Throws() { var book = new OrderBook(); book.New(new Order("b1", Side.Buy, 10m, 5)); Assert.Throws<InvalidOperationException>(() => book.New(new Order("b1", Side.Buy, 11m, 1))); }
    [Theory]
    [InlineData(0, 5)]
    [InlineData(10, 0)]
    [InlineData(-1, 5)]
    public void InvalidOrder_Throws(decimal price, long quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Order("x", Side.Buy, price, quantity));
    [Fact] public void BestBidAsk_ReflectState() { var book = new OrderBook(); book.New(new Order("b1", Side.Buy, 10m, 5)); book.New(new Order("b2", Side.Buy, 11m, 5)); book.New(new Order("s1", Side.Sell, 15m, 5)); book.New(new Order("s2", Side.Sell, 14m, 5)); Assert.Equal(11m, book.BestBid); Assert.Equal(14m, book.BestAsk); }
}
