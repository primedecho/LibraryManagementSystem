# Coursera Submission Materials

This folder contains the source-code files for the Library Management System graded assignment. Every code excerpt was copied from the final verified `Program.cs`. No sample or replacement implementation was added.

The three graded features are search, borrowing with a three-book limit, and checkout with check-in.

## File mapping

| File | Grading criterion | What the file contains |
| --- | --- | --- |
| [01-Search-Feature.txt](01-Search-Feature.txt) | Search for a book by title | The `search` command, `SearchBook`, case-insensitive `FindBookIndex`, empty-title rejection, and availability reporting for found books |
| [02-Borrowing-Limit.txt](02-Borrowing-Limit.txt) | Borrow books and enforce the three-book limit | `borrowingLimit`, `borrowedCount`, `BorrowBook`, duplicate-borrow rejection, and the three-book check |
| [03-Checkout-and-Checkin.txt](03-Checkout-and-Checkin.txt) | Track checkout flags and return books | `Book.IsCheckedOut`, `BorrowBook`, `ReturnBook`, availability display, and the rule that checked-out books cannot be removed |
| [04-Complete-Application.txt](04-Complete-Application.txt) | Complete final application | The full final `Program.cs` source |

## Supporting source included in the excerpts

Each feature file includes the declarations and methods needed to follow that feature:

- library storage in `Book?[] books`
- `borrowingLimit` and `borrowedCount` where borrowing or returns are shown
- `NormalizeInput` and `ReadNormalizedTitle` for title input
- `FindBookIndex` for case-insensitive lookup
- `CountCheckedOutBooks` where the borrowed count is updated
- `GetAvailabilityText` where search or display reports availability
- the `Book` class with `Title` and `IsCheckedOut`

`04-Complete-Application.txt` is a direct copy of the complete application and is the authoritative source if an excerpt omits an unrelated helper such as `AddBook`.

## How to review the running application

From the repository root:

```bash
dotnet build
dotnet run
```

Use `search`, `borrow`, and `return` in the console menu. Final test results are in `docs/07-Final-Testing.md`.
