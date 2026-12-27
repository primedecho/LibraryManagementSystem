# Activity 5: Borrowing

This document describes the checkout feature added to **LibraryManagementSystem**. The application still stores up to five books, supports add, remove, display, and search, and now lets one user borrow books.

The borrowing model is intentionally simple. There is one current user. The program does not register users, authenticate anyone, or store data in a database.

## Book representation

Each book is now a `Book` object with two properties:

| Property | Type | Purpose |
| --- | --- | --- |
| `Title` | `string` | The book title entered by the user |
| `IsCheckedOut` | `bool` | `false` when the book is available; `true` when the current user has borrowed it |

The library array changed from `string[]` to `Book?[]`. A `null` slot means the slot is empty. A new book starts with `IsCheckedOut` set to `false`.

The program also tracks `borrowedCount`, the number of books the current user currently has checked out. The borrowing limit is three books at the same time.

## Borrow command

The menu now includes `borrow`:

```text
Commands: add, remove, display, search, borrow, exit
```

When the user enters `borrow`, `BorrowBook` does the following:

1. Asks for the title of the book to borrow.
2. Trims and validates the title.
3. Searches the library with a case-insensitive comparison.
4. Rejects the request if the book does not exist.
5. Rejects the request if the book is already checked out.
6. Rejects the request if the user already has three books checked out.
7. Marks a successful borrow by setting `IsCheckedOut` to `true` and increasing `borrowedCount`.

A successful borrow prints a confirmation and the current borrowed count. Rejected requests print a clear reason and leave the library unchanged.

## Borrowing rules and messages

| Situation | Result |
| --- | --- |
| The title is empty | `Book title cannot be empty.` |
| The book is not in the library | `Borrowing rejected. No book titled '...' was found.` |
| The book is already checked out | `Borrowing rejected. '...' is already checked out.` |
| The user already has three borrowed books | `Borrowing rejected. You already have 3 books checked out.` |
| The book is available and the user is under the limit | `You borrowed '...'. Books currently borrowed: n of 3.` |

Duplicate borrowing of the same book is prevented by the `IsCheckedOut` check. After a successful borrow, a second request for that title is rejected until the book is available again.

This activity does not add a return command. Borrowed books stay checked out for the rest of the program run.

## Search and display updates

`display` now prints each title with its status:

```text
The Hobbit (checked out)
Dune (available)
```

`search` now reports both whether the book exists and whether it is available or checked out:

```text
'The Hobbit' is in the library and is checked out.
'Dune' is in the library and is available.
```

If the title is not in the library, search still prints a not-found message.

## Removing checked-out books

`remove` now refuses to delete a checked-out book. The program prints:

```text
'The Hobbit' is checked out and cannot be removed.
```

This keeps the borrowing record consistent. A checked-out book remains in the library and continues to count toward the user's borrowed total. Available books can still be removed as before.

## Existing functionality preserved

The following behavior remains in place:

- Maximum library capacity of five books
- First empty slot used when adding
- Full-library check before a title prompt
- Case-insensitive title matching
- Empty-title rejection
- Mixed-case commands
- Continuous command loop
- Clean exit when console input ends

## Build and test results

The application was built with:

```bash
dotnet build
```

The build completed with 0 warnings and 0 errors.

Borrowing was tested together with search, display, and remove. The tests included an attempt to borrow a fourth book.

| Scenario | Result |
| --- | --- |
| Borrow `Missing Book` from an empty library | Request rejected; book not found |
| Add four books and display them | Each title shown as `available` |
| Borrow with an empty or whitespace title | Rejected with `Book title cannot be empty.` |
| Borrow `the hobbit` | `'The Hobbit'` checked out; borrowed count `1 of 3` |
| Search for `The Hobbit` after borrowing | Reported as checked out |
| Search for `Dune` while it was still on the shelf | Reported as available |
| Borrow `THE HOBBIT` again | Request rejected; already checked out |
| Remove `The Hobbit` while checked out | Removal refused |
| Borrow `Dune` and `1984` | Borrowed count reached `2 of 3` and then `3 of 3` |
| Display after three borrows | Three books shown as checked out; `Beloved` still available |
| Borrow `Beloved` as a fourth book | Request rejected; user already has 3 books checked out |
| Search for `Beloved` after the rejected fourth borrow | Still reported as available |
| Remove `Dune` while checked out | Removal refused |
| Remove available `Beloved` | Removal succeeded |
| Display after that removal | Only the three checked-out books remained |
| Empty display, empty add, add, mixed-case search, remove available book, reuse a free slot, fill the library | Earlier add, remove, search, and capacity behavior still worked |
| Borrow `Alpha`, then search for `Alpha` | Borrow and updated search status both worked |
| `EXIT` | Program stopped with `Goodbye.` |

These runs confirmed that borrowing marks books as checked out, enforces the three-book limit, blocks duplicate borrowing, updates search and display, and prevents removal of checked-out books.
