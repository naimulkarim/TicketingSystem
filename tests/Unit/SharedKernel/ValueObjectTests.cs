using FluentAssertions;
using SharedKernel.Domain;

namespace Unit.SharedKernel;

// Example value object used in tests
public class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative");
        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}

public class ValueObjectTests
{
    [Fact]
    public void TwoMoneyObjects_WithSameValues_ShouldBeEqual()
    {
        var a = new Money(99.99m, "USD");
        var b = new Money(99.99m, "USD");
        a.Should().Be(b);
    }

    [Fact]
    public void TwoMoneyObjects_WithDifferentAmounts_ShouldNotBeEqual()
    {
        var a = new Money(10m, "USD");
        var b = new Money(20m, "USD");
        a.Should().NotBe(b);
    }

    [Fact]
    public void TwoMoneyObjects_WithDifferentCurrencies_ShouldNotBeEqual()
    {
        var a = new Money(10m, "USD");
        var b = new Money(10m, "GBP");
        a.Should().NotBe(b);
    }

    [Fact]
    public void Money_WithNegativeAmount_ShouldThrow()
    {
        var act = () => new Money(-1m, "USD");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Money_EqualityOperator_ShouldWork()
    {
        var a = new Money(50m, "EUR");
        var b = new Money(50m, "EUR");
        (a == b).Should().BeTrue();
    }
}
