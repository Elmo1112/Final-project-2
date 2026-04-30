namespace PersonalFinanceTracker.Core;

public class Income : Transaction
{
    public Income(decimal amount, string description, Category category)
        : base(amount, description, category)
    {
    }

    public override decimal GetSignedAmount()
    {
        return Amount.Amount;
    }

    public override string GetReportLine()
    {
        return "INCOME  | " + base.GetReportLine();
    }
}