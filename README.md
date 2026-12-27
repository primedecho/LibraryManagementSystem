# Library Management System

A beginner-level C# .NET console application for managing a small library. It was built as an educational Coursera project and developed in stages, from a five-slot title list to search, borrowing, and check-in.

The program keeps books in memory for the current session. Each book has a title and a checked-out flag. A console menu lets the user add, remove, display, search, borrow, and return books.

## Features

- Add a book by title, up to a maximum of five books
- Reject empty titles and duplicate titles, ignoring letter case
- Remove an available book by title
- Display every stored book with its availability
- Search for a title and report whether it is available or checked out
- Borrow a book if it exists, is available, and the user has fewer than three books checked out
- Return a checked-out book and restore its availability
- Accept commands and titles without regard to letter case
- Reject invalid commands and keep running until the user exits

Library data is not saved after the program exits. The project does not use a database, user accounts, or extra NuGet packages.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

## Running instructions

Clone the repository and open the project folder:

```bash
git clone https://github.com/primedecho/LibraryManagementSystem.git
cd LibraryManagementSystem
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

Use one of these commands:

- `add` — add a book by title
- `remove` — remove an available book by title
- `display` — show all books and whether each one is available or checked out
- `search` — look up a book by title
- `borrow` — check out an available book
- `return` — check in a borrowed book (`checkin` and `check-in` also work)
- `exit` — close the program

## Limitations

- The library holds at most five books.
- One user can have at most three books checked out at the same time.
- Books are identified by title only. Author, ISBN, and copy numbers are not stored.
- There is a single current user. The program does not register or authenticate users.
- Data exists only while the program is running.
- Checked-out books cannot be removed until they are returned.

## Project structure

```text
LibraryManagementSystem/
├── Program.cs                      # Menu loop, book model, and library operations
├── LibraryManagementSystem.csproj
├── README.md
├── .gitignore
└── docs/
    ├── 01-Practical-Coding.md      # First five-slot implementation
    ├── 02-Debugging.md             # Debugging review and fixes
    ├── 03-Code-Improvements.md     # Array and method refactoring
    ├── 04-Search.md                # Search feature
    ├── 05-Borrowing.md             # Checkout and borrowing limit
    ├── 06-Check-In.md              # Return and availability tracking
    └── 07-Final-Testing.md         # Final test results and grading map
└── submission/
    ├── README.md                   # Maps each submission file to a grading criterion
    ├── 01-Search-Feature.txt
    ├── 02-Borrowing-Limit.txt
    ├── 03-Checkout-and-Checkin.txt
    └── 04-Complete-Application.txt
```

`bin/` and `obj/` are build output folders. They are ignored by Git and are not part of the published source.

## Development stages

The project was built in separate stages. Each stage was committed and pushed on its own.

1. **Repository setup** — Created the .NET console application, Git repository, `.gitignore`, README, and `docs` folder.
2. **Activity 1: Practical Coding** — Implemented add, remove, display, and exit with five string variables, conditions, and a command loop.
3. **Activity 2: Practical Debugging** — Reviewed input handling and fixed the full-library check so it ran before asking for another title.
4. **Activity 3: Practical Coding Improvements** — Replaced the five variables with a fixed-size array, extracted methods, and added case-insensitive title matching.
5. **Activity 4: Search** — Added a `search` command and a dedicated search method.
6. **Borrowing** — Introduced the `Book` model, checkout tracking, and a three-book borrowing limit.
7. **Check-in** — Added `return` so borrowed books can be checked in and made available again.
8. **Final testing** — Reviewed the original operations and the three graded features, fixed duplicate-title handling, and recorded the results.
9. **Submission preparation** — Copied the verified source into the `submission` folder for the graded assignment.

## Documentation

- [Practical Coding](docs/01-Practical-Coding.md) — variables, conditions, and loops in the first version
- [Debugging](docs/02-Debugging.md) — issues investigated and the full-library prompt fix
- [Code Improvements](docs/03-Code-Improvements.md) — refactoring decisions and maintainability benefits
- [Search](docs/04-Search.md) — search behavior and test results
- [Borrowing](docs/05-Borrowing.md) — checkout rules and the three-book limit
- [Check-In](docs/06-Check-In.md) — return rules and availability tracking
- [Final Testing](docs/07-Final-Testing.md) — final test results and grading criteria mapping
- [Submission materials](submission/README.md) — graded source-code files and criterion mapping

## Grading criteria map

The three graded features are search, borrowing, and check-in. The original add, remove, display, and capacity rules support those features.

| Criterion | Where to look |
| --- | --- |
| Original add, remove, display, and five-book limit | `Program.cs`: `AddBook`, `RemoveBook`, `DisplayBooks`, `IsLibraryFull` |
| Search for existing, missing, and checked-out books | `Program.cs`: `SearchBook`; results in `docs/07-Final-Testing.md` |
| Borrow up to three books and reject invalid borrow requests | `Program.cs`: `BorrowBook`, `borrowingLimit` |
| Return a checked-out book and update availability | `Program.cs`: `ReturnBook` |
| Final test evidence | [Final Testing](docs/07-Final-Testing.md) |
| Graded submission files | [Submission materials](submission/README.md) |
