# Activity 6: Check-In

This document describes the return, or check-in, feature added to **LibraryManagementSystem**. The application still stores up to five books and allows one user to borrow at most three books at a time. Activity 6 completes the checkout lifecycle by letting the user return a borrowed book and restore its availability.

## Return command

The menu now includes `return`:

```text
Commands: add, remove, display, search, borrow, return, exit
```

The same operation also accepts `checkin` and `check-in`, so either wording can be used. The command is matched without regard to letter case.

When the user enters `return`, `ReturnBook` does the following:

1. Asks for the title of the book to return.
2. Trims and validates the title.
3. Searches the library with a case-insensitive comparison.
4. Rejects the request if the book does not exist.
5. Rejects the request if the book is not currently checked out.
6. Clears `IsCheckedOut` when the return succeeds.
7. Recalculates the current user's borrowing count from the books that remain checked out.

A successful return prints a confirmation and the updated borrowed count. Search and display then show the book as available again.

## Check-in rules and messages

| Situation | Result |
| --- | --- |
| The title is empty | `Book title cannot be empty.` |
| The book is not in the library | `Return rejected. No book titled '...' was found.` |
| The book is in the library but was not borrowed | `Return rejected. '...' is not checked out.` |
| The book is currently checked out | `You returned '...'. Books currently borrowed: n of 3.` |

Returning a book that was never borrowed does not change `IsCheckedOut` and does not change the borrowing count.

## Borrowing count consistency

The program keeps `borrowedCount` aligned with the actual checkout flags:

- After a successful borrow, the count is recalculated from the books whose `IsCheckedOut` value is `true`.
- After a successful return, the same recalculation runs.
- A rejected return leaves the count unchanged.

Because the count is derived from the checked-out books, it cannot become negative. Returning the last borrowed book sets the count to `0 of 3`. A later attempt to return that same book is rejected and the count stays at zero.

The three-book borrowing limit still uses this count. After a successful return, the user can borrow another book if the count is below three.

## Availability after check-in

Returning a book restores the earlier availability behavior:

- `display` shows the returned title as `available`.
- `search` reports that the returned title is in the library and available.
- `remove` can delete the book after it has been returned.
- `borrow` can check the same book out again.

Checked-out books still cannot be removed. The five-book library capacity is unchanged.

## Complete checkout and check-in lifecycle

A typical cycle is:

1. Add books to the library.
2. Borrow up to three available books.
3. Observe that those books are checked out and that a fourth borrow is rejected.
4. Return one borrowed book.
5. Confirm that the returned book is available and that the borrowing count has decreased.
6. Borrow another book now that a slot is free.
7. Return the remaining borrowed books and confirm that every title is available again.

## Build and test results

The application was built with:

```bash
dotnet build
```

The build completed with 0 warnings and 0 errors.

The complete checkout and check-in lifecycle was then tested.

| Scenario | Result |
| --- | --- |
| Return `Missing Book` from an empty library | Request rejected; book not found |
| Add four books, then return `The Hobbit` before it was borrowed | Request rejected; book not checked out; count unchanged |
| Borrow `The Hobbit`, `Dune`, and `1984` | Borrowed count reached `3 of 3` |
| Borrow `Beloved` as a fourth book | Request rejected; three-book limit still enforced |
| Display after three borrows | Three books shown as checked out; `Beloved` available |
| Return with an empty or whitespace title | Rejected with `Book title cannot be empty.` |
| Return `the hobbit` | `'The Hobbit'` became available; borrowed count `2 of 3` |
| Search and display after that return | `The Hobbit` reported as available |
| Borrow `Beloved` after the return | Borrow succeeded; borrowed count `3 of 3` |
| Search for `Beloved` | Reported as checked out |
| `RETURN` `Dune`, `checkin` `1984`, then return `Beloved` | Each return succeeded; count moved `2 of 3`, `1 of 3`, then `0 of 3` |
| Return `Beloved` again | Request rejected; count stayed at `0 of 3` |
| Display after all returns | Every remaining title shown as available |
| Remove returned `The Hobbit` | Removal succeeded |
| Borrow `Dune` again | Borrow succeeded; display showed `Dune` as checked out |
| Fill the library and try to add a sixth book | Five-book capacity still enforced |
| Borrow three books, attempt a fourth, return one, borrow another | Limit and return-then-borrow cycle both worked |
| Remove a still checked-out book, then return it and remove an available book | Checked-out removal still refused; available removal succeeded |
| `exit` | Program stopped with `Goodbye.` |

These runs confirmed that check-in clears the checkout flag, reduces the borrowing count, restores availability, allows another borrow, rejects returns of books that were not borrowed, and keeps the borrowing count consistent.
