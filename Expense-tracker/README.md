# Expense Tracker — C# Learning Journey

A console-based expense tracker built in C# as part of my [CS-Learning-Journey](https://github.com/SibusisoMathonsi/CS-Learning-Journey).

This project documents my hands-on progress learning C# fundamentals, console input/output, validation, class separation, and flat-file persistence.

---

## Current Progress

### Implemented
- Interactive console loop for entering expenses (`ExpenseEntry.Database()`)
- Prompts for expense description and price, exiting cleanly on a blank description (`string.IsNullOrWhiteSpace`)
- Validates prices using `decimal.TryParse` and retries on invalid input
- **Persistent auto-incrementing IDs** via `Retriever.GetNextId()` — reads the highest existing ID from `dbFile.txt` and continues from `maxId + 1` across runs
- Saves each expense to `dbFile.txt` using `File.AppendAllText` in the format:
  ```text
  {nextId} | {description} | {cost}
  ```
- **View saved expenses & total** via `Retriever.RetrieveData()` — handles missing files, parses each valid line, prints all saved entries, and displays `Total Spent: R {total:F2}`

### Sample Data (`dbFile.txt`)
```text
1 | Apple | 450
2 | Fuel | 1500
3 | Grocery | 2000
```

---

## Project Structure

```text
Expense-tracker/
├── Program.cs              # Entry point; runs ExpenseEntry.Database() then Retriever.RetrieveData()
├── ExpenseEntry.cs         # Handles interactive expense input, validation, and saving
├── Retriever.cs            # Reads dbFile.txt, displays expenses & total, and provides GetNextId()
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

Type an expense description and price when prompted. Press `Enter` on a blank description to finish entering expenses and display all saved entries with the total spent.

---

## What I'm Practicing

- Separating responsibilities across classes (`Program`, `ExpenseEntry`, `Retriever`)
- Constructors and `readonly` fields (`Retriever`)
- Access modifiers (`public` vs. `private` / `protected`)
- Working with `while` loops, `foreach` loops, `break`, and `continue`
- Nullable strings (`string?`) and `string.IsNullOrWhiteSpace`
- Safe parsing with `int.TryParse` and `decimal.TryParse` (`out` parameters)
- String splitting, trimming, interpolation, and currency formatting (`{cost:F2}`)
- File I/O with `File.Exists`, `File.ReadAllLines`, and `File.AppendAllText`

---

## Completed Milestones & Next Steps

- [x] **Persistent ID counter:** Added `Retriever.GetNextId()` and incremented `nextId` after each save.
- [x] **View expenses:** Added `Retriever.RetrieveData()` to read and display saved records.
- [x] **Expense totals & summary:** Calculates and displays total spending (`R {total:F2}`).
- [x] **Repository hygiene:** Added `.gitignore` at the repository root so `bin/` and `obj/` are excluded.
- [ ] **Interactive menu:** Add options to Add, View, Edit, Delete, and Exit.
- [ ] **Minor cleanup:** Align the entry prompt counter with `nextId` (and avoid incrementing `counter` on invalid prices), and remove unused `using` directives in `ExpenseEntry.cs` and the unused `idIncrement` variable in `Retriever.cs`.

---

## Note on GitHub Repo

This project lives in my learning repository:
`https://github.com/SibusisoMathonsi/CS-Learning-Journey`
