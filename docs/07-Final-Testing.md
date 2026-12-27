# Final Testing

This document records the final review of **LibraryManagementSystem**. The review checked the original add, remove, and display operations, the five-book capacity, and the three graded features: search, borrowing, and check-in.

Tests were run from the project folder with `dotnet build` and `dotnet run`. The build completed with 0 warnings and 0 errors.

## Review summary

The application already supported the required console commands, case-insensitive title matching, the five-book capacity, the three-book borrowing limit, and availability tracking. One genuine issue was found and fixed during this review.

### Issue found and fixed

**Duplicate titles made search and borrowing inconsistent.**

Before the fix, the program accepted both `Dune` and `dune` as separate books. Borrowing `Dune` checked out only the first match. A later search for `Dune` then reported the book as checked out, even though the second copy was still available.

Because titles are the identifier for search, borrow, return, and remove, duplicate titles made those operations ambiguous. `AddBook` now rejects a title that already exists, using the same case-insensitive comparison as the other operations.

After the fix:

- Adding `dune` or `DUNE` after `Dune` printed `A book titled 'dune' is already in the library.`
- `display` showed a single `Dune (available)` entry.
- Borrowing and searching `Dune` referred to that one book.

No other functional defects were found in the required scenarios.

## Test results

### 1. Adding and removing books

**Steps:** Display an empty library. Add `The Hobbit`, `Dune`, and `1984`. Display the list. Remove `Dune`. Display again. Try to remove `Missing Book`.

**Expected:** Books can be added and displayed. A successful removal deletes only the chosen title. A missing title is reported and the remaining books stay in place.

**Actual result:** Pass.

- Empty library: `There are no books in the library.`
- Adds: `Added 'The Hobbit'.`, `Added 'Dune'.`, `Added '1984'.`
- Display showed all three titles as `available`.
- Remove: `Removed 'Dune'.`
- Later display showed `The Hobbit` and `1984`.
- Missing remove: `No book titled 'Missing Book' was found.`

### 2. Five-book capacity

**Steps:** Add five books. Try to add a sixth book. Display the library. Remove `Three`. Add `Six`. Display again.

**Expected:** The sixth add is refused before a title is requested. After one book is removed, a new book can be added into the free slot.

**Actual result:** Pass.

- Five adds succeeded.
- Sixth `add`: `The library is full. You cannot add more than five books.`
- Display showed `One` through `Five`.
- After removing `Three`, `Six` was added.
- Final display showed `One`, `Two`, `Six`, `Four`, and `Five`.

### 3. Searching for existing and nonexistent books

**Steps:** Add `The Hobbit` and `Dune`. Search for `The Hobbit`, `pride and prejudice`, and `dune`.

**Expected:** Existing titles are found. Missing titles produce a not-found message. Search ignores letter case.

**Actual result:** Pass.

- `'The Hobbit' is in the library and is available.`
- `No book titled 'pride and prejudice' was found.`
- `'Dune' is in the library and is available.`

### 4. Searching for checked-out books

**Steps:** Borrow `THE HOBBIT`. Search for `the hobbit` and `DUNE`.

**Expected:** Search finds the checked-out book and reports that status. Other books remain available.

**Actual result:** Pass.

- Borrow: `You borrowed 'The Hobbit'. Books currently borrowed: 1 of 3.`
- Search: `'The Hobbit' is in the library and is checked out.`
- Search: `'Dune' is in the library and is available.`

### 5. Borrowing three different books

**Steps:** Add `Alpha`, `Beta`, `Gamma`, and `Delta`. Borrow `Alpha`, `Beta`, and `Gamma`. Display the library.

**Expected:** Each borrow succeeds and the borrowed count increases to 3. Display shows those three books as checked out.

**Actual result:** Pass.

- Borrowed counts: `1 of 3`, `2 of 3`, `3 of 3`
- Display:
  - `Alpha (checked out)`
  - `Beta (checked out)`
  - `Gamma (checked out)`
  - `Delta (available)`

### 6. Rejecting an attempt to borrow a fourth book

**Steps:** With three books already borrowed, try to borrow `Delta`.

**Expected:** The request is rejected and `Delta` stays available.

**Actual result:** Pass. The program printed `Borrowing rejected. You already have 3 books checked out.`

### 7. Rejecting attempts to borrow an already checked-out book

**Steps:** Try to borrow `alpha` while `Alpha` is already checked out.

**Expected:** The request is rejected because the book is already checked out.

**Actual result:** Pass. The program printed `Borrowing rejected. 'Alpha' is already checked out.`

### 8. Returning a checked-out book

**Steps:** Return `Beta`. Search for `Beta`.

**Expected:** The book becomes available and the borrowed count decreases.

**Actual result:** Pass.

- `You returned 'Beta'. Books currently borrowed: 2 of 3.`
- Search: `'Beta' is in the library and is available.`

### 9. Borrowing another book after returning one

**Steps:** After returning `Beta`, borrow `Delta`. Display the library.

**Expected:** The borrow succeeds because the user now has fewer than three books checked out.

**Actual result:** Pass.

- `You borrowed 'Delta'. Books currently borrowed: 3 of 3.`
- Display showed `Alpha`, `Gamma`, and `Delta` as checked out, and `Beta` as available.

### 10. Rejecting attempts to return an available book

**Steps:** Return `Alpha`, then try to return `Alpha` again. Also try to return `Echo`, which is not in the library.

**Expected:** Returning an available book is rejected. Returning a missing book is rejected. The borrowing count does not become inconsistent.

**Actual result:** Pass.

- First return: `You returned 'Alpha'. Books currently borrowed: 2 of 3.`
- Second return: `Return rejected. 'Alpha' is not checked out.`
- Missing return: `Return rejected. No book titled 'Echo' was found.`
- Display showed `Alpha` and `Beta` as available, and `Gamma` and `Delta` as checked out.

### 11. Invalid commands, empty input, and mixed-case titles

**Steps:** Enter a blank command, a whitespace command, and `lend`. Try empty and whitespace titles. Search for `the hobbit` before the book exists. Add `"  The Hobbit  "`. Borrow `THE HOBBIT`, return `the hobbit`, and remove `THE HOBBIT`. Exit with `EXIT`.

**Expected:** Invalid commands are rejected. Empty titles are rejected. Mixed-case titles match stored books. The program continues until `exit`.

**Actual result:** Pass.

- Blank, whitespace, and `lend` each printed `Invalid command. Please enter add, remove, display, search, borrow, return, or exit.`
- Empty and whitespace add titles: `Book title cannot be empty.`
- Empty remove, borrow, return, and search titles were also rejected.
- Search before add: `No book titled 'the hobbit' was found.`
- Padded add stored `The Hobbit`.
- Mixed-case borrow, return, and remove all matched `The Hobbit`.
- Final display: `There are no books in the library.`
- `EXIT` printed `Goodbye.`

### Additional checks

| Scenario | Actual result |
| --- | --- |
| Add `Dune`, then add `dune` and `DUNE` | Duplicate adds rejected; one `Dune` remained |
| Borrow checked-out `Beloved`, then try to remove it | `'Beloved' is checked out and cannot be removed.` |
| `checkin` `beloved`, then remove `beloved` | Return succeeded and the available book was removed |
| Empty input after the last command in earlier runs | Program can also exit cleanly when console input ends |

## Grading criteria mapping

The three graded features are search, borrowing, and check-in. The original library operations support those features.

### Original functionality

| Criterion | Where it is implemented | Evidence from testing |
| --- | --- | --- |
| Add a book by title | `AddBook` in `Program.cs` | Test 1 added three titles and displayed them |
| Remove a book by title | `RemoveBook` in `Program.cs` | Test 1 removed `Dune`; missing titles were reported |
| Display stored books | `DisplayBooks` in `Program.cs` | Tests 1, 2, 5, and 10 showed current titles and statuses |
| Limit the library to five books | `libraryCapacity`, `IsLibraryFull`, `AddBook` | Test 2 refused a sixth book and later reused a free slot |
| Continuous command loop | `while (isRunning)` in `Program.cs` | Every test run accepted several commands before `exit` |
| Handle invalid commands | Command dispatch in the main loop | Test 11 rejected blank input and `lend` |
| Validate empty titles | `AddBook`, `RemoveBook`, `SearchBook`, `BorrowBook`, `ReturnBook` | Test 11 rejected empty and whitespace titles |
| Match titles without regard to case | `FindBookIndex` | Tests 3, 4, 7, and 11 used mixed-case titles |

### Graded feature 1: Search

| Criterion | Where it is implemented | Evidence from testing |
| --- | --- | --- |
| Search command is available | Menu and `search` dispatch | Menu listed `search`; `SEARCH` was accepted in Test 11 |
| Prompt for a book title | `SearchBook` | Every search test showed `Enter the book title to search:` |
| Case-insensitive search | `FindBookIndex` | Test 3 found `dune`; Test 4 found `the hobbit` |
| Report an existing available book | `SearchBook`, `GetAvailabilityText` | Tests 3 and 8 reported books as available |
| Report a checked-out book | `SearchBook`, `GetAvailabilityText` | Test 4 reported `The Hobbit` as checked out |
| Report a missing book | `SearchBook` | Test 3 reported `pride and prejudice` as not found |
| Reject empty search input | `SearchBook` | Empty and whitespace search titles printed `Book title cannot be empty.` |

### Graded feature 2: Borrowing

| Criterion | Where it is implemented | Evidence from testing |
| --- | --- | --- |
| Borrow command is available | Menu and `borrow` dispatch | Menu listed `borrow`; `BoRrOw` worked in Test 11 |
| Prompt for a title and verify the book exists | `BorrowBook`, `FindBookIndex` | Missing-book rejection was verified during the borrowing activity |
| Reject an already checked-out book | `BorrowBook` | Test 7 rejected a second borrow of `Alpha` |
| Track the current user's borrowed count | `borrowedCount`, `CountCheckedOutBooks` | Tests 5, 8, and 9 showed counts `1 of 3` through `3 of 3` |
| Enforce a maximum of three borrowed books | `borrowingLimit`, `BorrowBook` | Test 6 rejected a fourth borrow |
| Mark a successful borrow as checked out | `Book.IsCheckedOut` | Tests 4, 5, and 9 showed checked-out status in search or display |
| Prevent duplicate borrowing of the same book | `BorrowBook` | Test 7 |
| Show a clear rejection message | `BorrowBook` | Tests 6 and 7 |

### Graded feature 3: Check-in

| Criterion | Where it is implemented | Evidence from testing |
| --- | --- | --- |
| Return or check-in command is available | Menu `return`; aliases `checkin` and `check-in` | Test 8 used `return`; the additional check used `checkin` |
| Prompt for a title and verify the book exists | `ReturnBook`, `FindBookIndex` | Test 10 rejected `Echo` |
| Verify the book is currently checked out | `ReturnBook` | Test 10 rejected a second return of available `Alpha` |
| Clear the checked-out flag | `ReturnBook` | Tests 8 and 10 showed returned books as available |
| Reduce the borrowing count | `CountCheckedOutBooks` after return | Test 8 changed the count from `3 of 3` to `2 of 3` |
| Allow another borrow after a return | `BorrowBook` after `ReturnBook` | Test 9 borrowed `Delta` after `Beta` was returned |
| Keep the borrowing count consistent | Count recalculated from checked-out books | Test 10 left the library in a consistent available or checked-out state |
| Preserve the five-book capacity and three-book limit | `libraryCapacity`, `borrowingLimit` | Tests 2 and 6 |

### Supporting project criteria

| Criterion | Location |
| --- | --- |
| Application source | `Program.cs` |
| Buildable .NET console project | `LibraryManagementSystem.csproj` |
| Running instructions, features, limitations, and development stages | `README.md` |
| Stage notes for coding, debugging, refactoring, search, borrowing, and check-in | `docs/01-Practical-Coding.md` through `docs/06-Check-In.md` |
| Final test results and this grading map | `docs/07-Final-Testing.md` |

## Conclusion

After the duplicate-title fix, the required original operations and the three graded features passed the final review. The program adds and removes books, enforces the five-book capacity, searches available and checked-out titles, borrows up to three books, rejects invalid borrow and return requests, and restores availability after check-in.
