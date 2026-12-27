# Coursera Submission: C# Coding With Microsoft Copilot

This folder contains the final grading files for the Library Management System assignment. Each text file starts with a short explanation of the implementation, followed by C# source code copied from the final `Program.cs`.

The complete application remains in the repository root as `Program.cs`. `04-Complete-Application.txt` is an identical copy of that final source.

## Submission question mapping

| Coursera submission question | File | What the reviewer can verify |
| --- | --- | --- |
| Search for a book by title | [01-Search-Feature.txt](01-Search-Feature.txt) | The program prompts for a title, searches the book collection, and reports whether the book is available, checked out, or not in the collection. |
| Track borrowing and enforce the three-book limit | [02-Borrowing-Limit.txt](02-Borrowing-Limit.txt) | The program tracks `borrowedCount`, refuses a fourth borrow when the limit of three is reached, and updates the count after a successful borrow or return. |
| Check books out and check them in | [03-Checkout-and-Checkin.txt](03-Checkout-and-Checkin.txt) | The `Book.IsCheckedOut` flag is set when a book is borrowed, cleared when a book is returned, and used to reject a second borrow or a return of a book that is not checked out. |

## File contents

### 01-Search-Feature.txt

Supports the search question. The excerpt includes:

- the `search` command and the call to `SearchBook`
- the title prompt in `ReadNormalizedTitle`
- collection lookup in `FindBookIndex`
- the available and checked-out messages produced with `GetAvailabilityText`
- the not-found message when the title is not in the collection

### 02-Borrowing-Limit.txt

Supports the borrowing-limit question. The excerpt includes:

- `borrowedCount` and `borrowingLimit`
- the three-book rejection in `BorrowBook`
- count updates in `BorrowBook` and `ReturnBook`
- `CountCheckedOutBooks`, which recalculates the current borrowed total

### 03-Checkout-and-Checkin.txt

Supports the checkout and check-in question. The excerpt includes:

- the Boolean `Book.IsCheckedOut` property
- setting the flag to `true` in `BorrowBook`
- rejecting a borrow when the book is already checked out
- setting the flag to `false` in `ReturnBook`
- rejecting a return when the book is not checked out

## Review the running application

From the repository root:

```bash
dotnet build
dotnet run
```

Use `search`, `borrow`, and `return` in the console menu. Final test results are recorded in `docs/07-Final-Testing.md`.
