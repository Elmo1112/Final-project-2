namespace PersonalFinanceTracker.Core;

public abstract class Transaction : IReportable
{
    public Money Amount { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public Category Category { get; set; }

    public Transaction(decimal amount, string description, Category category)
    {
        Amount = new Money(amount);
        Description = description;
        Category = category;
        Date = DateTime.Now;
    }

    public abstract decimal GetSignedAmount();

    public virtual string GetReportLine()
    {
        return $"{Date.ToShortDateString()} | {Description} | {Category} | {Amount}";
    }
}