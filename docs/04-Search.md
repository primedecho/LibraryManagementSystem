# Activity 4: Search

This document describes the search feature added to **LibraryManagementSystem**. The application still stores up to five book titles in a fixed-size array and supports add, remove, and display. Activity 4 adds a `search` command so a user can check whether a title is in the library.

Borrowing is not part of this activity. Every title currently stored in the library is treated as available.

## What search does

The menu now lists five commands:

```text
Commands: add, remove, display, search, exit
```

When the user enters `search`, the program:

1. Asks for a book title.
2. Trims spaces from the entered title.
3. Rejects an empty or whitespace-only title.
4. Looks through the `books` array with a case-insensitive comparison.
5. Reports whether the matching book is available, or that the title was not found.

Search does not change the library. Adding, removing, and displaying books continue to work as they did after Activity 3.

## Dedicated search method

Searching is implemented in `SearchBook`. The command loop calls that method when the normalized command is `search`.

`SearchBook` handles the user interaction:

- It reads and normalizes the title with `ReadNormalizedTitle`.
- It stops cleanly if console input ends.
- It rejects an empty title.
- It asks `FindBookIndex` to locate the title in the array.
- It prints one of two result messages.

`FindBookIndex` already compared titles with `StringComparison.OrdinalIgnoreCase` for removal. Search reuses that method so title matching stays in one place. A search for `the hobbit` finds a stored title of `The Hobbit`.

If a match is found, the program prints the stored title rather than the capitalization typed by the user. That confirms which book was found.

## Search messages

| Situation | Message |
| --- | --- |
| The title is in the library | `'The Hobbit' is available in the library.` |
| The title is not in the library | `No book titled 'Pride and Prejudice' was found.` |
| The search title is empty | `Book title cannot be empty.` |

The available message is accurate for the current program because stored books have no borrowed state yet. A later borrowing activity can distinguish available books from checked-out books.

## Input handling

Search uses the same input rules as the other title operations:

- The `search` command is accepted in any letter case, including `SEARCH` and `Search`.
- Leading and trailing spaces are removed from the title.
- Empty input is rejected before the array is searched.
- If input ends while a search title is being requested, the program prints `Input ended. Goodbye.`

Invalid commands now mention `search` in the help message.

## Existing functionality preserved

The following behavior remains unchanged:

- Books are stored in a five-slot array.
- `add` uses the first empty slot and refuses a sixth book before asking for a title.
- `remove` clears a matching title with a case-insensitive comparison.
- `display` prints only non-empty titles.
- Empty titles are rejected for add and remove.
- Mixed-case commands continue to work.
- `exit` stops the command loop.

## Build and test results

The application was built with:

```bash
dotnet build
```

The build completed with 0 warnings and 0 errors.

Search was then tested with successful, unsuccessful, mixed-case, and empty input. Existing commands were also retested.

| Scenario | Result |
| --- | --- |
| Search for `The Hobbit` before any books were added | `No book titled 'The Hobbit' was found.` |
| Add `The Hobbit` and `Dune`, then search for `The Hobbit` | `'The Hobbit' is available in the library.` |
| Search for `the hobbit` | Found the stored title and reported it as available |
| Search for `DUNE` | Found `Dune` and reported it as available |
| Search for `"  dune  "` | Trimmed the input, found `Dune`, and reported it as available |
| Search for `Pride and Prejudice` | `No book titled 'Pride and Prejudice' was found.` |
| Search with an empty title | Rejected with `Book title cannot be empty.` |
| Search with a whitespace-only title | Rejected with `Book title cannot be empty.` |
| `SEARCH` for `Dune` | Command accepted; book reported as available |
| Remove `Dune`, then search for `Dune` | Book no longer found |
| `display` after that removal | Printed the remaining title, `The Hobbit` |
| Unknown command `borrow` | Invalid-command message listing `search`; loop continued |
| Empty library `display`, empty add, add three books, remove one, search, add into the freed slot | Existing add, remove, and display behavior still worked |
| Fill the library, try to add again, search for a stored title and a missing title | Full-library check still ran first; search results were correct |
| End of input after the last search | Clean exit with `Input ended. Goodbye.` |
| `exit` | Program stopped with `Goodbye.` |

These runs confirmed that search finds stored titles without regard to letter case, reports missing titles clearly, rejects empty input, and leaves the existing library operations intact.
