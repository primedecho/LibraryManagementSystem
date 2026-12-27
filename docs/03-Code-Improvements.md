# Activity 3: Practical Coding Improvements

This document describes the refactoring of **LibraryManagementSystem** after the Activity 2 debugging work. The application still adds, removes, and displays books from a console command loop. The storage model, method structure, naming, and title matching were improved so the program is easier to read and maintain.

Searching and borrowing are reserved for a later activity.

## Why the original five-variable design was hard to maintain

Activities 1 and 2 stored books in five separate variables: `book1`, `book2`, `book3`, `book4`, and `book5`. That design worked for a first version, but it repeated the same logic in several places.

- Adding a book required a separate empty-slot check for each variable.
- Removing a book required a separate title comparison for each variable.
- Displaying books required a separate non-empty check for each variable.
- Detecting a full library required combining all five variables in one long condition.
- A change to validation, matching, or messages had to be copied into every slot.

As the program grew, that repetition made mistakes more likely. A missed `book4` check could hide a book or skip a free slot. The five names also made the library look like five unrelated values instead of one collection of titles.

## Refactoring decisions

### Fixed-size array instead of five variables

The library is now stored in one array:

```csharp
const int libraryCapacity = 5;
string[] books = CreateEmptyLibrary(libraryCapacity);
```

`CreateEmptyLibrary` fills every slot with `""`, which still means the slot is free. The array keeps the maximum capacity of five books. The capacity is named once, so the limit is visible and easy to find.

An array is a suitable choice for this stage because the library size is fixed. The program can walk the same slots with a loop instead of naming each book separately. A later activity can introduce a more flexible collection if the requirements change.

### Methods for repeated operations

The command loop now calls clearly named methods. Each method has one job:

| Method | Responsibility |
| --- | --- |
| `CreateEmptyLibrary` | Create the five empty book slots |
| `DisplayMenu` | Print the available commands |
| `NormalizeInput` | Trim spaces from user input |
| `ReadNormalizedTitle` | Read a title and normalize it |
| `IsLibraryFull` | Check whether every slot is occupied |
| `FindFirstEmptySlot` | Find the first free slot for a new book |
| `FindBookIndex` | Find a stored title with a case-insensitive comparison |
| `AddBook` | Validate input and store a title in the first free slot |
| `RemoveBook` | Validate input and clear a matching slot |
| `DisplayBooks` | Print every non-empty title |

The main loop now reads a command and chooses an operation. The details of storage, searching the slots, and printing messages live in the methods. That makes the top of `Program.cs` easier to follow.

### Clearer variable names

The refactored program uses names that describe purpose:

- `books` for the library array
- `libraryCapacity` for the five-book limit
- `isRunning` for the command-loop flag
- `commandInput` and `command` for raw and normalized commands
- `title` for a normalized book title
- `emptySlotIndex` and `bookIndex` for array positions
- `storedTitle` for the title that was actually removed

These names are easier to understand than `book1` through `book5` and a generic `running` flag.

### Input validation and normalization

User input is cleaned before it is used:

- Commands are trimmed and converted to lowercase, so `ADD`, `Add`, and `add` are the same command.
- Titles are trimmed, so `"  Dune  "` is stored and searched as `Dune`.
- Empty or whitespace-only titles are rejected for both add and remove.
- Ended console input is still treated as `null` and stops the program cleanly.
- A full library is still detected before the program asks for another title.

Normalization happens in one place. If the trimming rule changes later, `NormalizeInput` is the method to update.

### Case-insensitive title comparisons

`FindBookIndex` compares titles with `StringComparison.OrdinalIgnoreCase`. A stored title of `The Hobbit` now matches `the hobbit` or `THE HOBBIT`. When a match is found, the program removes the stored title and reports that stored title.

This is more reliable than the earlier exact comparison, which treated different capitalization as a different book.

## Why the refactored implementation is easier to maintain

The array-and-methods version is easier to maintain because the library is treated as one collection and each rule lives in one method.

- Adding, removing, displaying, and checking capacity all loop through `books`. A sixth named variable is no longer required if the capacity constant changes.
- Title matching is written once in `FindBookIndex`. A later change to comparison rules does not need five copied `if` statements.
- Empty-slot handling is written once in `FindFirstEmptySlot` and `IsLibraryFull`.
- Input cleanup is written once in `NormalizeInput` and `ReadNormalizedTitle`.
- The command loop stays short, so the overall flow is visible without reading every slot check.

The original implementation required the reader to inspect repeated blocks and confirm that every variable was handled. The refactored implementation lets the reader inspect one loop and one method for each operation.

The complete application remains in `Program.cs`. Local methods keep the beginner-friendly single-file structure while still separating responsibilities.

## Behavior preserved from earlier activities

The refactoring kept the existing library operations:

- `add`, `remove`, `display`, and `exit` commands
- Continuous command loop
- Invalid-command handling
- Maximum of five books
- First empty slot used when adding
- Full-library message before a title prompt
- Empty slots skipped when displaying
- Empty-library message
- Missing-book message when a title cannot be removed
- Clean exit when console input ends

The only intentional behavior change is case-insensitive title matching during removal. That change was required by this activity.

## Build and test results

The application was built with:

```bash
dotnet build
```

The build completed with 0 warnings and 0 errors.

The refactored program was then tested with the earlier activity scenarios and with case-insensitive removal.

| Scenario | Result |
| --- | --- |
| Add five books, then `add` again | Full-library message appeared immediately; no title prompt was shown |
| `display` after the library was full | All five titles were printed |
| Add `Alpha`, `Beta`, `Gamma`, remove `Beta`, then display | `Alpha` and `Gamma` were printed; the empty slot was skipped |
| Mixed-case `ADD`, `DiSpLaY`, `ReMoVe`, `DISPLAY`, `EXIT` | Each command ran successfully |
| Empty and whitespace titles for add and remove | Each invalid title was rejected |
| Add `"  Valid Title  "` | Stored and displayed as `Valid Title` |
| Remove a missing title | Not-found message; existing books stayed in place |
| End of input at the command prompt, during add, and during remove | Clean exit with `Input ended. Goodbye.` |
| Display empty library, add three books, remove one, add into the freed slot | Titles updated correctly; the new book reused the first empty slot |
| Unknown command `search` | Invalid-command message; loop continued |
| Add `The Hobbit`, remove `the hobbit` | Book was removed; library displayed as empty |
| Add `Dune`, remove `DUNE` | Book was removed; library displayed as empty |
| `exit` | Program stopped with `Goodbye.` |

These runs confirmed that the refactoring preserved the intended add, remove, and display behavior and that title matching now ignores letter case.
