# Expense Tracker — C# Learning Journey

A console-based expense tracker built in C# as part of my [CS-Learning-Journey](https://github.com/SibusisoMathonsi/CS-Learning-Journey).

This project documents my hands-on progress learning C# fundamentals, console input/output, validation, and basic file persistence.

---

## Current Progress

### Implemented
- Interactive console loop for entering expenses (`ExpenseEntry.Database()`)
- Prompts for expense description and price
- Exits the input loop cleanly when a blank description is entered (`string.IsNullOrWhiteSpace`)
- Validates prices using `decimal.TryParse` and retries on invalid input without incrementing the entry counter
- Saves each expense to `dbFile.txt` using `File.AppendAllText` in the format:
  ```text
  {counter} | {description} | {cost}
  ```

### Sample Data (`dbFile.txt`)
```text
1 | Transport | 2000
```

---

## Project Structure

```text
Expense-tracker/
├── Program.cs              # Entry point; creates ExpenseEntry and calls Database()
├── ExpenseEntry.cs         # Handles interactive expense input, validation, and file saving
├── ExpenseTracker.csproj   # .NET 11 console project configuration
└── dbFile.txt              # Plain-text storage for saved expense entries
```

---

## Requirements & How to Run

- [.NET 11 SDK](https://dotnet.microsoft.com/) (`net11.0`)

From the project folder, run:

```bash
dotnet run
```

Type an expense description and price when prompted. Press `Enter` on a blank description to exit.

---

## What I'm Practicing

- Separating logic into classes and methods (`Program` vs. `ExpenseEntry`)
- Working with `while` loops, `break`, and `continue`
- Nullable strings (`string?`) and `string.IsNullOrWhiteSpace`
- Safe type parsing with `decimal.TryParse` and `out` parameters
- String interpolation and appending text to files with `System.IO.File`
- Collections (`List<int>` and `Dictionary<string, decimal>`) — initialized in `Program.cs` as placeholders for upcoming features

---

## Known Limitations & Next Steps

- [ ] **Persistent ID counter:** `counter` currently resets to `0` on each run, so new runs restart numbering from `1` instead of continuing from `dbFile.txt`.
- [ ] **View expenses:** Read and display existing records from `dbFile.txt`.
- [ ] **Expense totals & summary:** Calculate total spending (and connect or remove the placeholder `List<int>` and `Dictionary<string, decimal>` in `Program.cs`).
- [ ] **Interactive menu:** Add options to Add, View, Edit, Delete, and Exit.
- [ ] **Code cleanup:** Remove unused `using` directives and the unused `Icaller()` method in `ExpenseEntry.cs`.
- [ ] **Repository hygiene:** Add a `.gitignore` so `bin/` and `obj/` build outputs are not committed.

---

## Note on GitHub Repo

This project lives in my learning repository:
`https://github.com/SibusisoMathonsi/CS-Learning-Journey`
