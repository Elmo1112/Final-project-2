namespace PersonalFinanceTracker.Core;

public class Expense : Transaction
{
    public Expense(decimal amount, string description, Category category)
        : base(amount, description, category)
    {
    }

    public override decimal GetSignedAmount()
    {
        return -Amount.Amount;
    }

    public override string GetReportLine()
    {
        return "EXPENSE | " + base.GetReportLine();
    }
}