namespace PersonalFinanceTracker.Core;

public class FinanceTracker
{
    private List<Transaction> transactions = new List<Transaction>();

    public void AddTransaction(Transaction transaction)
    {
        transactions.Add(transaction);
    }

    public List<Transaction> GetTransactions()
    {
        return transactions;
    }

    public decimal GetTotalIncome()
    {
        decimal total = 0;

        foreach (Transaction transaction in transactions)
        {
            if (transaction is Income)
            {
                total += transaction.Amount.Amount;
            }
        }

        return total;
    }

    public decimal GetTotalExpenses()
    {
        decimal total = 0;

        foreach (Transaction transaction in transactions)
        {
            if (transaction is Expense)
            {
                total += transaction.Amount.Amount;
            }
        }

        return total;
    }

    public decimal GetBalance()
    {
        decimal balance = 0;

        foreach (Transaction transaction in transactions)
        {
            balance += transaction.GetSignedAmount();
        }

        return balance;
    }

    public decimal GetTotalByCategory(Category category)
    {
        decimal total = 0;

        foreach (Transaction transaction in transactions)
        {
            if (transaction.Category == category && transaction is Expense)
            {
                total += transaction.Amount.Amount;
            }
        }

        return total;
    }

    public SavingsSuggestion GetSavingsSuggestion()
    {
        decimal income = GetTotalIncome();
        decimal expenses = GetTotalExpenses();

        if (income == 0)
        {
            return new SavingsSuggestion("Add income first so the program can compare your spending.");
        }

        decimal percentSpent = expenses / income;

        if (percentSpent > 0.80m)
        {
            return new SavingsSuggestion("You are spending most of your income. Try cutting back on entertainment or food spending.");
        }
        else if (percentSpent > 0.50m)
        {
            return new SavingsSuggestion("Your spending is okay, but there is still room to save more.");
        }
        else
        {
            return new SavingsSuggestion("Good job. You are saving a good amount of your income.");
        }
    }

    public List<string> GetReport()
    {
        List<string> report = new List<string>();

        foreach (Transaction transaction in transactions)
        {
            report.Add(transaction.GetReportLine());
        }

        return report;
    }
}
