# Personal Finance and Savings Tracker

## Project Idea

For my final project, I created a simple Personal Finance and Savings Tracker console application. The program lets the user add income, add expenses, view a summary, view all transactions, and get a basic savings suggestion. I chose this project because it is realistic and im taking a finace class right now so i thought it would be a good idea to combine my coding skills and my finance logic.

## Design Method

I used CRC cards. CRC stands for Class, Responsibilities, and Collaborators. This helped me think about what each class should do and how the classes should work together.

## CRC Design

### Transaction

Responsibilities:
- Store the amount, description, date, and category of a transaction.
- Provide a method for getting the signed amount.
- Provide a report line.

Collaborators:
- Income
- Expense
- Money
- Category
- IReportable

### Income

Responsibilities:
- Represent money coming in.
- Return a positive signed amount.
- Create an income report line.

Collaborators:
- Transaction
- FinanceTracker

### Expense

Responsibilities:
- Represent money being spent.
- Return a negative signed amount.
- Create an expense report line.

Collaborators:
- Transaction
- FinanceTracker

### FinanceTracker

Responsibilities:
- Store all transactions.
- Add new transactions.
- Calculate total income.
- Calculate total expenses.
- Calculate balance.
- Calculate category totals.
- Generate savings suggestions.
- Generate reports.

Collaborators:
- Transaction
- Income
- Expense
- SavingsSuggestion
- Category

### IReportable

Responsibilities:
- Require classes to have a GetReportLine method.

Collaborators:
- Transaction

## Classes and Objects

### Transaction

Base class.

Properties:
- Money Amount
- string Description
- DateTime Date
- Category Category

Methods:
- GetSignedAmount()
- GetReportLine()

### Income

Inherits from Transaction.

Methods:
- GetSignedAmount()
- GetReportLine()

### Expense

Inherits from Transaction.

Methods:
- GetSignedAmount()
- GetReportLine()

### FinanceTracker

Main class that manages transactions.

Methods:
- AddTransaction()
- GetTransactions()
- GetTotalIncome()
- GetTotalExpenses()
- GetBalance()
- GetTotalByCategory()
- GetSavingsSuggestion()
- GetReport()

### IReportable

Interface.

Methods:
- GetReportLine()

## Non Traditional Objects

This project uses:

- Enum: Category
- Struct: Money
- Record: SavingsSuggestion

## Prinples shown :

### Information Hiding

The list of transactions inside FinanceTracker is private, so the rest of the program cannot directly change it.

### Abstraction

The Transaction base class hides common transaction details, and the IReportable interface gives a simple way to create report lines.

### Inheritance

Income and Expense both inherit from Transaction.

### Polymorphism

FinanceTracker stores Income and Expense objects as Transaction objects. The program can call GetSignedAmount on a Transaction, and the correct version runs depending on whether it is Income or Expense.

### Encapsulation

Each class has its own job. FinanceTracker handles calculations, Transaction stores shared data, Income handles income behavior and Expense handles expense behavior.

## Testing

The NUnit test project checks that:

- Income is added correctly.
- Expenses are added correctly.
- Balance is calculated correctly.
- Category totals work.
- Income returns a positive signed amount.
- Expense returns a negative signed amount.
- Savings suggestions work.

## How to Run

Run tests:
dotnet test