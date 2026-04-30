using PersonalFinanceTracker.Core;

FinanceTracker tracker = new FinanceTracker();

bool running = true;

while (running)
{
    Console.Clear();
    Console.WriteLine("Personal Finance and Savings Tracker");
    Console.WriteLine("------------------------------------");
    Console.WriteLine("1. Add income");
    Console.WriteLine("2. Add expense");
    Console.WriteLine("3. View summary");
    Console.WriteLine("4. View all transactions");
    Console.WriteLine("5. View savings suggestion");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine();

    if (choice == "1")
    {
        AddIncome(tracker);
    }
    else if (choice == "2")
    {
        AddExpense(tracker);
    }
    else if (choice == "3")
    {
        ShowSummary(tracker);
    }
    else if (choice == "4")
    {
        ShowTransactions(tracker);
    }
    else if (choice == "5")
    {
        ShowSuggestion(tracker);
    }
    else if (choice == "6")
    {
        running = false;
    }
    else
    {
        Console.WriteLine("Invalid choice.");
        Pause();
    }
}

static void AddIncome(FinanceTracker tracker)
{
    Console.Clear();
    Console.WriteLine("Add Income");

    decimal amount = AskForAmount();
    Console.Write("Description: ");
    string description = Console.ReadLine();

    Income income = new Income(amount, description, Category.Work);
    tracker.AddTransaction(income);

    Console.WriteLine("Income added.");
    Pause();
}

static void AddExpense(FinanceTracker tracker)
{
    Console.Clear();
    Console.WriteLine("Add Expense");

    decimal amount = AskForAmount();

    Console.Write("Description: ");
    string description = Console.ReadLine();

    Category category = AskForCategory();

    Expense expense = new Expense(amount, description, category);
    tracker.AddTransaction(expense);

    Console.WriteLine("Expense added.");
    Pause();
}

static decimal AskForAmount()
{
    Console.Write("Amount: ");
    string input = Console.ReadLine();

    decimal amount;

    while (!decimal.TryParse(input, out amount) || amount < 0)
    {
        Console.Write("Enter a valid positive amount: ");
        input = Console.ReadLine();
    }

    return amount;
}

static Category AskForCategory()
{
    Console.WriteLine("Choose a category:");
    Console.WriteLine("1. Food");
    Console.WriteLine("2. Transport");
    Console.WriteLine("3. Bills");
    Console.WriteLine("4. Entertainment");
    Console.WriteLine("5. School");
    Console.WriteLine("6. Savings");
    Console.WriteLine("7. Other");
    Console.Write("Choice: ");

    string choice = Console.ReadLine();

    if (choice == "1")
        return Category.Food;
    else if (choice == "2")
        return Category.Transport;
    else if (choice == "3")
        return Category.Bills;
    else if (choice == "4")
        return Category.Entertainment;
    else if (choice == "5")
        return Category.School;
    else if (choice == "6")
        return Category.Savings;
    else
        return Category.Other;
}

static void ShowSummary(FinanceTracker tracker)
{
    Console.Clear();
    Console.WriteLine("Summary");
    Console.WriteLine("-------");
    Console.WriteLine($"Total income: ${tracker.GetTotalIncome():0.00}");
    Console.WriteLine($"Total expenses: ${tracker.GetTotalExpenses():0.00}");
    Console.WriteLine($"Balance: ${tracker.GetBalance():0.00}");
    Pause();
}

static void ShowTransactions(FinanceTracker tracker)
{
    Console.Clear();
    Console.WriteLine("All Transactions");
    Console.WriteLine("----------------");

    List<string> report = tracker.GetReport();

    if (report.Count == 0)
    {
        Console.WriteLine("No transactions yet.");
    }
    else
    {
        foreach (string line in report)
        {
            Console.WriteLine(line);
        }
    }

    Pause();
}

static void ShowSuggestion(FinanceTracker tracker)
{
    Console.Clear();
    Console.WriteLine("Savings Suggestion");
    Console.WriteLine("------------------");

    SavingsSuggestion suggestion = tracker.GetSavingsSuggestion();
    Console.WriteLine(suggestion.Message);

    Pause();
}

static void Pause()
{
    Console.WriteLine();
    Console.WriteLine("Press Enter to continue...");
    Console.ReadLine();
}