using PersonalFinanceTracker.Core;

namespace PersonalFinanceTracker.Tests;

public class Tests
{
    [Test]
    public void AddIncome_IncreasesTotalIncome()
    {
        FinanceTracker tracker = new FinanceTracker();

        Income income = new Income(1000, "Paycheck", Category.Work);
        tracker.AddTransaction(income);

        Assert.That(tracker.GetTotalIncome(), Is.EqualTo(1000));
    }

    [Test]
    public void AddExpense_IncreasesTotalExpenses()
    {
        FinanceTracker tracker = new FinanceTracker();

        Expense expense = new Expense(50, "Food", Category.Food);
        tracker.AddTransaction(expense);

        Assert.That(tracker.GetTotalExpenses(), Is.EqualTo(50));
    }

    [Test]
    public void Balance_IsIncomeMinusExpenses()
    {
        FinanceTracker tracker = new FinanceTracker();

        tracker.AddTransaction(new Income(1000, "Paycheck", Category.Work));
        tracker.AddTransaction(new Expense(200, "Groceries", Category.Food));

        Assert.That(tracker.GetBalance(), Is.EqualTo(800));
    }

    [Test]
    public void CategoryTotal_OnlyCountsMatchingExpenseCategory()
    {
        FinanceTracker tracker = new FinanceTracker();

        tracker.AddTransaction(new Expense(20, "Burger", Category.Food));
        tracker.AddTransaction(new Expense(30, "Bus", Category.Transport));
        tracker.AddTransaction(new Expense(10, "Snacks", Category.Food));

        Assert.That(tracker.GetTotalByCategory(Category.Food), Is.EqualTo(30));
    }

    [Test]
    public void Expense_ReturnsNegativeSignedAmount()
    {
        Expense expense = new Expense(25, "Movie", Category.Entertainment);

        Assert.That(expense.GetSignedAmount(), Is.EqualTo(-25));
    }

    [Test]
    public void Income_ReturnsPositiveSignedAmount()
    {
        Income income = new Income(500, "Job", Category.Work);

        Assert.That(income.GetSignedAmount(), Is.EqualTo(500));
    }

    [Test]
    public void SavingsSuggestion_WarnsWhenSpendingIsHigh()
    {
        FinanceTracker tracker = new FinanceTracker();

        tracker.AddTransaction(new Income(1000, "Paycheck", Category.Work));
        tracker.AddTransaction(new Expense(900, "Bills", Category.Bills));

        SavingsSuggestion suggestion = tracker.GetSavingsSuggestion();

        Assert.That(suggestion.Message, Does.Contain("spending most"));
    }
}