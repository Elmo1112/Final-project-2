namespace PersonalFinanceTracker.Core;

public struct Money
{
    public decimal Amount { get; set; }

    public Money(decimal amount)
    {
        Amount = amount;
    }

    public override string ToString()
    {
        return "$" + Amount.ToString("0.00");
    }
}