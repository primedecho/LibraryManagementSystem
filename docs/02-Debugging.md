# Activity 2: Practical Debugging

This document records the debugging review of **LibraryManagementSystem** after Activity 1. The program still stores books in five string variables: `book1`, `book2`, `book3`, `book4`, and `book5`. The review inspected `Program.cs`, reproduced each issue from the activity checklist, and applied a correction only where the running program showed a real problem.

## Review approach

The existing application was built and run before any code was changed. Each checklist item was tested with sample console input. The observed output was compared with the expected library behavior:

- A full library should be reported as soon as the user chooses `add`.
- `display` should print only titles that are currently stored.
- Commands should work in uppercase, lowercase, or mixed case.
- Empty or whitespace-only titles should be rejected.
- Removing a title that is not in the library should produce a clear message.
- Ended console input should stop the program cleanly.

No artificial defects were added for this activity. When a check already passed, that result was recorded as an observation.

## Issues investigated

### 1. Full library detected before requesting another book title

**Expected behavior:** If `book1` through `book5` all contain titles, `add` should report that the library is full and return to the command prompt.

**Reproduction:** Five books were added. The next command was `add`, followed by `Book Six`.

**Observed result before the fix:** The program printed `Enter the book title:` and then rejected the sixth title with `The library is full. You cannot add more than five books.`

**Explanation:** The full-library condition was checked only after the title prompt. The five slots were already occupied, so the extra prompt asked the user for a title that could never be stored.

**Change:** The `add` branch now checks whether all five book variables are non-empty before asking for a title. If the library is full, the program prints the full-library message immediately. The title prompt appears only when at least one slot is empty.

**Result after the fix:** After five books were stored, `add` printed `The library is full. You cannot add more than five books.` and returned to `Enter a command:` without requesting a title.

### 2. Empty book slots on display

**Expected behavior:** `display` should print the titles currently in the library and skip unused slots.

**Reproduction:** `Alpha`, `Beta`, and `Gamma` were added. `Beta` was removed. `display` was run.

**Observed result:** The program printed:

```text
Books in the library:
Alpha
Gamma
```

No blank line appeared for the cleared `book2` slot. An empty library also printed `There are no books in the library.`

**Explanation:** Each book variable is checked with its own `if` statement. A title is printed only when the variable is not `""`. After a removal, that variable is set back to `""`, so the empty slot is skipped.

**Change:** None. The display logic already handled empty slots correctly.

### 3. Uppercase or mixed-case commands

**Expected behavior:** `ADD`, `ReMoVe`, `DiSpLaY`, and `EXIT` should work the same as the lowercase commands.

**Reproduction:** A book was added with `ADD`, shown with `DiSpLaY`, removed with `ReMoVe`, checked with `DISPLAY`, and the program was closed with `EXIT`.

**Observed result:** Every mixed-case command was accepted. The book was added, displayed, removed, and the program exited with `Goodbye.`

**Explanation:** After a command is read, the program trims spaces and converts the text with `ToLowerInvariant()`. The later comparisons always use lowercase values such as `"add"` and `"display"`.

**Change:** None. Command handling already accepted uppercase and mixed-case input.

### 4. Empty or invalid titles

**Expected behavior:** A blank title, or a title that contains only spaces, should be rejected for both `add` and `remove`.

**Reproduction:** `add` and `remove` were each given an empty line and a line of spaces. A later add used `"  Valid Title  "`.

**Observed result:** Empty and whitespace-only titles printed `Book title cannot be empty.` The padded title was stored and displayed as `Valid Title`.

**Explanation:** Title input is trimmed before it is stored or searched. After trimming, an empty result is rejected. Leading and trailing spaces are removed from otherwise valid titles.

**Change:** None. Empty-title checks were already in place for both add and remove.

**Additional observations:** The same title can still be added more than once, and title matching remains exact after trimming. For example, `the hobbit` does not match a stored title of `The Hobbit`. Those behaviors were outside the empty-title checks in this activity and were left unchanged.

### 5. Removing a nonexistent book

**Expected behavior:** If the entered title is not stored in any book variable, the program should say that the book was not found and leave the library unchanged.

**Reproduction:** `remove` was used for `Missing Book` while the library was empty, then for `Other Book` after `Only Book` had been added.

**Observed result:** Both attempts printed a not-found message. A later `display` still showed `Only Book`.

**Explanation:** The remove branch compares the title with `book1` through `book5`. If none of those comparisons succeed, the final `else` reports that no matching book was found.

**Change:** None. Removal of a missing title was already handled correctly.

### 6. Null console input

**Expected behavior:** If console input ends, `Console.ReadLine()` returns `null`. The program should exit cleanly instead of throwing an exception.

**Reproduction:** The program was started with no further input, with input ending after `add`, and with input ending after `remove`.

**Observed result:** Each run printed `Input ended. Goodbye.` and exited with code 0. No exception was thrown.

**Explanation:** Command input and title input are stored as nullable strings. The program checks for `null` before calling `Trim()` or comparing the text. That guard prevents a `NullReferenceException`.

**Change:** None. Null console input was already handled for commands, add titles, and remove titles.

## Summary of changes

One defect was confirmed and corrected:

| Area | Finding | Action |
| --- | --- | --- |
| Full library check | `add` asked for a title even when all five slots were occupied | Check the five book variables before prompting for a title |
| Display of empty slots | Empty slots were already skipped | No code change |
| Mixed-case commands | Commands were already normalized to lowercase | No code change |
| Empty or invalid titles | Blank and whitespace titles were already rejected | No code change |
| Removing a nonexistent book | Missing titles already produced a not-found message | No code change |
| Null console input | Ended input already exited without an exception | No code change |

The corrected `add` flow still uses the original five string variables and the same first-empty-slot assignment. Arrays, collections, and book classes were left for later activities.

## Build and test results

The application was rebuilt with:

```bash
dotnet build
```

The build completed with 0 warnings and 0 errors.

Adding, removing, and displaying books were then tested together with the debugging cases.

| Scenario | Result |
| --- | --- |
| Add five books, then `add` again | Full-library message appeared immediately; no title prompt was shown |
| `display` after the full-library check | All five stored titles were printed |
| Add `Alpha`, `Beta`, `Gamma`, remove `Beta`, then display | `Alpha` and `Gamma` were printed; the empty slot was skipped |
| Mixed-case `ADD`, `DiSpLaY`, `ReMoVe`, `DISPLAY`, `EXIT` | Each command ran successfully |
| Empty and whitespace titles for add and remove | Each invalid title was rejected |
| Add `"  Valid Title  "` | Stored and displayed as `Valid Title` |
| Remove a missing title from an empty library and from a library with one book | Not-found message; existing book remained |
| End of input at the command prompt, during add, and during remove | Clean exit with `Input ended. Goodbye.` |
| Display empty library, add three books, display, remove one, display, add into the freed slot, display | Titles updated correctly; the new book reused the first empty slot |
| Unknown command `search` | Invalid-command message; loop continued |
| `exit` | Program stopped with `Goodbye.` |

These runs confirmed that the debugging correction works and that the previously correct add, remove, display, validation, and input-ending behavior still holds.
