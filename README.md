# 🏧 ATM Simulator

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?logo=dotnet&logoColor=white)

A console-based ATM simulator written in **C#** that models a small banking system with **object-oriented programming**. It was built as a course project to practice abstraction, inheritance, polymorphism, interfaces, and encapsulation.

---

## ✨ Features

- 🔐 **Card and PIN authentication**: 3 attempts for the card number and 3 attempts for the PIN
- ⏱️ **Input lockout**: after 3 invalid card numbers, input is locked for 30 seconds with a countdown
- 🚫 **Temporary card block**: after 3 consecutive wrong PINs the card is blocked for 3 minutes. The user can wait with a live countdown or switch to another card
- 💰 Check balance, **deposit**, and **withdraw**
- 🔁 **Transfer** between accounts, with the recipient's name shown for confirmation
- 🧾 **Mini statement** showing the last 5 transactions
- 📊 **Bank report**: a summary-style statement that shares the same interface as the mini statement
- 🔄 **Log out** and switch accounts without restarting the program
- 🛡️ Input validation: positive amounts only, non-numeric input, unknown accounts, and transfers to the same account
- 🎨 Colored, organized console interface

---

## 📸 Screenshots

| Login | Main menu |

<img width="988" height="496" alt="login png" src="https://github.com/user-attachments/assets/9926ccf4-4414-45c3-b2dc-fd71b444cef0" />

| Card block and countdown |

<img width="845" height="314" alt="lockout png" src="https://github.com/user-attachments/assets/f042b31d-5224-42aa-8eaf-fdc763894f48" />

---

## 🧠 OOP Concepts Applied

| Concept | Where it is used |
|---|---|
| **Abstraction** | `ACCOUNT` is an abstract class with an abstract `Withdraw` method |
| **Inheritance** | `SavingAccount` and `CurrentAccount` inherit from `ACCOUNT` |
| **Polymorphism** | `Withdraw` behaves differently for each account type, and one method prints any `IStatementPrintable` |
| **Encapsulation** | Private PIN, `protected set` on `Balance`, private transaction list, private helper methods |
| **Interfaces** | `IStatementPrintable`, implemented by `ACCOUNT` and `BankReport` |
| **Constructors and overloading** | Multiple constructors in `ACCOUNT` and `Card`, with constructor chaining |
| **Properties** | Read-only properties and restricted setters across the classes |
| **Indexer** | `account[i]` returns a transaction by position |
| **Struct and enum** | `Transaction` (struct) and `TransactionType` (enum) |
| **Optional parameters** | `Withdraw(amount, recordTransaction)` |

---

## 🏗️ Class Design

```mermaid
classDiagram
    class IStatementPrintable {
        <<interface>>
        +PrintMiniStatement()
    }
    class ACCOUNT {
        <<abstract>>
        +AccountNumber
        +AccountHolderName
        +Balance
        +Deposit(amount) bool
        +Withdraw(amount)* bool
        +Transfer(destination, amount) bool
        +PrintMiniStatement()
    }
    class SavingAccount {
        -MinimumBalance
        +Withdraw(amount) bool
    }
    class CurrentAccount {
        -OverdraftLimit
        +Withdraw(amount) bool
    }
    class Card {
        +CardNumber
        +LinkedAccount
        +IsBlocked
        +RemainingAttempts
        +Authenticate(pin) bool
        +GetRemainingSeconds() int
        +Block()
        +Unblock()
    }
    class Transaction {
        <<struct>>
        +Type
        +Amount
        +Date
        +BalanceAfterTransaction
    }
    class BankReport

    IStatementPrintable <|.. ACCOUNT
    IStatementPrintable <|.. BankReport
    ACCOUNT <|-- SavingAccount
    ACCOUNT <|-- CurrentAccount
    Card --> ACCOUNT : linked account
    BankReport --> ACCOUNT : reports on
    ACCOUNT o-- Transaction : history
```

**Account rules**

- **Savings account:** a withdrawal is rejected if the remaining balance would fall below the minimum balance (1000).
- **Current account:** the balance may go below zero, up to an overdraft limit (5000).

---

## 📁 Project Structure

```
ATM_Simulator/
├── Start.cs                  # Entry point and login loop
├── ATM_menu.cs               # Login flow and main menu
├── ACCOUNT.cs                # Abstract base account
├── SavingAccount.cs          # Savings account rules
├── CurrentAccount.cs         # Current account rules (overdraft)
├── Card.cs                   # Card, PIN check, temporary blocking
├── Transaction.cs            # Immutable transaction record (struct)
├── TransactionType.cs        # Deposit / Withdrawal / Transfer
├── IStatementPrintable.cs    # Statement printing contract
├── BankReport.cs             # Summary-style statement
├── ConsoleUI.cs              # Colored console helpers
├── SampleData.cs             # Demo accounts and cards
├── docs/                     # Screenshots
└── ATMsimulator.csproj
```

---

## 🚀 Getting Started

### Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) (the version set in `TargetFramework` inside `ATMsimulator.csproj`)

### Run

```bash
git clone https://github.com/SomiaMSalah/ATM_Simulator.git
cd ATM_Simulator
dotnet run
```

You can also open `ATMsimulator.slnx` in Visual Studio and press **F5**.

---

## 🎮 Demo Data

The program starts with three sample accounts (fake data for demonstration only):

| Card number | PIN | Account | Type |
|---|---|---|---|
| `1234567890123456` | `1234` | SA001 (Jo) | Savings |
| `0987654321098765` | `5678` | SA002 (Mona) | Savings |
| `9876543210987654` | `7148` | CA001 (Ali) | Current |

---

## 📋 Menu Options

| Option | Action |
|---|---|
| 1 | Check balance |
| 2 | Deposit |
| 3 | Withdraw |
| 4 | Transfer to another account |
| 5 | Print mini statement |
| 6 | Print bank report (summary statement) |
| 0 | Log out (returns to the login screen) |
| -1 | Clear the screen, then stay logged in or switch account |

Entering `-1` on the login screen also clears the screen.

### Try these scenarios

1. Log in with the correct PIN, then deposit and withdraw.
2. Transfer money to `SA002`, confirm the recipient, and check the mini statement.
3. Enter a wrong PIN three times to see the card blocked, then wait for the countdown or switch cards.
4. Enter an unknown card number three times to trigger the 30-second lockout.
5. Log out (option 0) and sign in with a different card. Balances are kept while the program runs.
6. Compare option 5 (mini statement) with option 6 (bank report): both use the same interface but print differently.

---

## ⚠️ Limitations

This is a learning project, so some things are intentionally simple:

- Data lives in memory and resets when the program closes.
- PINs are stored as plain text (a real system would store a hash).
- Single-user console flow with no database.

---

## 🔮 Possible Improvements

- Save accounts and transactions to a JSON file or database
- Hash PINs
- Add unit tests
- Use custom exceptions instead of boolean results
- Add an admin mode to unblock cards

---

## 🎓 Academic Context

This project was developed as a coursework assignment for the **C# and Object-Oriented Programming** course at the Computer and Control Systems Engineering Department, Faculty of Engineering, Mansoura University (Level 1).

Each of the five team members built an independent version of the simulator, so the team can compare different OOP designs and choose the best practices. This repository is my implementation.

### AI assistance

I used an AI assistant (Claude) as a mentor throughout the project. It guided the design step by step, reviewed my code, and helped write parts of it, including some of the card-block and countdown logic, the code comments, and this documentation. I also used Visual Studio IntelliSense autocomplete. I ran and tested the program myself, and I'm continuing to study each part so I can explain it in my own words.

---

## 👩‍💻 Author

**Somia Mohamed Salah**
[GitHub](https://github.com/SomiaMSalah) · [LinkedIn](https://www.linkedin.com/in/somia-m-salah-eng)
