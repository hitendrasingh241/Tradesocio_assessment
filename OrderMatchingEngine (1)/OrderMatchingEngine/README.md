This solution contains two independent in-memory engines.

## Projects

- `src/OrderMatchingEngine.Core` — Task 1 matching engine
- `src/OrderMatchingEngine.Cli` — Task 1 console application
- `src/PositionPnl.Core` — Task 2 position and PnL engine
- `src/PositionPnl.Cli` — Task 2 console application
- `tests/OrderMatchingEngine.Tests` — Task 1 tests
- `tests/PositionPnl.Tests` — Task 2 tests

## Requirements

- .NET 8 SDK

## Build

From the solution directory:

```bash
dotnet build
```

## Task 1: Order Matching Engine

The engine supports price-time priority, FIFO matching, partial fills, cancel, modify, and trade execution.

### Commands

```text
NEW <id> BUY|SELL <price> <quantity>
CANCEL <id>
MODIFY <id> <price> <quantity>
PRINT
```

Examples:

```text
NEW s1 SELL 100 5
NEW s2 SELL 101 3
NEW b1 BUY 100 2
PRINT
```

Matching rules:

- A BUY matches the lowest available SELL price.
- A SELL matches the highest available BUY price.
- Orders at the same price are matched FIFO.
- Partial fills are supported.
- The trade price is the resting order's price.
- A quantity reduction keeps FIFO priority.
- A price change or quantity increase cancels and replaces the order.

Run the CLI:

```bash
dotnet run --project src/OrderMatchingEngine.Cli
```

Commands can also be read from a file:

```bash
dotnet run --project src/OrderMatchingEngine.Cli -- commands.txt
```

## Task 2: Position and PnL Engine

The engine tracks net quantity, average price, realized PnL, and unrealized PnL for each symbol.

### Commands

```text
FILL <symbol> BUY|SELL <price> <quantity>
PRICE <symbol> <price>
PRINT [symbol]
```

Example:

```text
FILL AAPL BUY 100 10
PRICE AAPL 110
PRINT AAPL
```

PnL rules:

- BUY increases the position and SELL decreases it.
- Positive net quantity represents a long position.
- Negative net quantity represents a short position.
- Adding to a position recalculates the weighted average price.
- Closing a position realizes PnL.
- A fill that passes through zero closes the old position and opens the opposite position.
- `PRICE` updates unrealized PnL only.

Run the CLI:

```bash
dotnet run --project src/PositionPnl.Cli
```

## Tests

Both test projects are dependency-free console test suites and return exit code `0` when all tests pass.

```bash
dotnet run --project tests/OrderMatchingEngine.Tests
dotnet run --project tests/PositionPnl.Tests
```

The tests cover matching priority, partial fills, cancel/modify behavior, validation, command parsing, position handling, realized/unrealized PnL, and the optional concurrent order-book wrapper.

## Notes for Reviewers

- All state is kept in memory.
- Prices use `decimal`.
- Quantities use whole-number `long` values.
- Order IDs must be unique while active.
- The core engines are intentionally single-threaded.
- `SequentialOrderBookEngine` provides the optional producer-consumer concurrency wrapper for Task 1.
