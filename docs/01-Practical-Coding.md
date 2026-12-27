# Activity 1: Practical Coding

This document describes the first implementation of **LibraryManagementSystem**. The program is a beginner-level console application written entirely in `Program.cs`. It stores up to five book titles and lets the user add, remove, and display them.

The application uses individual string variables, conditional statements, and a continuous loop. Arrays, collections, book classes, and borrowing operations are reserved for later activities.

## What the program does

When the program starts, it prints a short introduction and then waits for a command. The supported commands are:

- `add` — ask for a title and store it in the first empty book variable
- `remove` — ask for a title and clear the matching book variable
- `display` — print every non-empty book title
- `exit` — stop the program

The command loop continues until the user enters `exit`. Commands are accepted without regard to letter case, so `ADD`, `Add`, and `add` all work. Unknown commands produce an error message and the program asks again.

Each book title is stored as text only. The library holds a maximum of five books. An empty string means that slot is free.

## How variables are used

The program keeps its data in named variables rather than in a list or array.

### Book slots

Five `string` variables hold the library:

- `book1`
- `book2`
- `book3`
- `book4`
- `book5`

Each variable starts as `""`. That empty value means the slot has no book. When a book is added, the title is copied into the first variable that is still empty. When a book is removed, the matching variable is set back to `""`.

Using five separate variables makes the five-book limit visible in the code. Adding a sixth book is refused because every variable already contains a title.

### Other variables

| Variable | Type | Purpose |
| --- | --- | --- |
| `running` | `bool` | Stays `true` while the command loop should continue. It becomes `false` when the user exits or input ends. |
| `commandInput` | `string?` | Raw text typed for a command. It can be `null` if console input ends. |
| `command` | `string` | Trimmed, lowercase command used in the condition checks. |
| `titleInput` | `string?` | Raw text typed for a book title. |
| `title` | `string` | Trimmed book title that is stored, searched, or rejected. |
| `hasBooks` | `bool` | Tracks whether `display` printed at least one title. |

`commandInput` and `titleInput` are nullable because `Console.ReadLine()` can return `null`. After a null check, the program works with ordinary strings.

## How conditional statements are used

The program uses `if`, `else if`, and `else` to decide what to do with each command and each book slot.

### Command handling

After a command is read, the program checks it in order:

1. If the command is `add`, start the add operation.
2. Else if the command is `remove`, start the remove operation.
3. Else if the command is `display`, print the current titles.
4. Else if the command is `exit`, set `running` to `false`.
5. Else, print an invalid-command message.

This chain makes each command exclusive. Only one branch runs for a given input.

### Adding a book

The add operation uses conditions to protect the five slots:

1. If the title is empty, reject it.
2. Else if `book1` through `book5` are all non-empty, the library is full.
3. Else if `book1` is empty, store the title there.
4. Else if `book2` is empty, store the title there.
5. The same check continues through `book5`.

Because the checks run from `book1` to `book5`, a new book always occupies the first free slot. If a middle book was removed earlier, that freed slot is reused before a later empty slot.

### Removing a book

The remove operation compares the entered title with each variable:

1. If the title is empty, reject it.
2. Else if `book1` equals the title, clear `book1`.
3. Else if `book2` equals the title, clear `book2`.
4. The same check continues through `book5`.
5. Else, no matching book was found.

Clearing a variable sets it back to `""`. That slot can be used again by a later `add` command.

### Displaying books

`display` checks each book variable separately. If a variable is not empty, its title is printed. Empty slots are skipped. After those checks, if `hasBooks` is still `false`, the program reports that the library has no books.

Independent `if` statements are used here because more than one book can be present. The command and add/remove chains use `else if` because only one matching slot or command should be handled.

## How loops are used

The program uses one `while` loop:

```csharp
while (running)
{
    // read a command and handle it
}
```

At the start of each pass, `running` is `true`, so the loop asks for another command. After `add`, `remove`, `display`, or an invalid command, `running` is still `true` and the loop repeats.

The loop ends in either of these cases:

- The user enters `exit`, which sets `running` to `false`.
- Console input ends, which also sets `running` to `false`.

This continuous loop is what makes the program interactive. The user can add several books, display them, remove one, and continue without restarting the application.

## Limits of this version

This activity focuses on variables, conditions, and loops. The current program therefore:

- Stores at most five titles in `book1` through `book5`
- Identifies a book only by its title
- Keeps data in memory for the current run
- Treats title matching as exact after trimming spaces

Later activities can introduce collections, methods, and borrowing rules. Those features are outside this implementation.

## Build and test

The application was built with:

```bash
dotnet build
```

The build completed with 0 warnings and 0 errors.

The program was then run with sample input covering the required commands and edge cases.

| Scenario | Result |
| --- | --- |
| `display` with no books | Reported that the library was empty |
| `add` with a blank or whitespace title | Rejected the empty title |
| `add` for `The Hobbit` | Stored the title in the first empty slot |
| `ADD` with `Pride and Prejudice` | Accepted the command regardless of case |
| Add five books, then try a sixth | Fifth book was stored; sixth add was refused because the library was full |
| `remove` with a blank title | Rejected the empty title |
| `remove` for a missing title | Reported that the book was not found |
| `remove` for `1984` | Cleared the matching variable |
| `display` after that removal | Printed the remaining titles and skipped the empty slot |
| `add` for `Beloved` after a free slot existed | Stored the new title in the first empty slot |
| Unknown command `search` | Printed the invalid-command message |
| `EXIT` | Stopped the loop and printed `Goodbye.` |
| Remove the first book, display, then remove the last book | Remaining title displayed correctly; empty library reported after the last removal |
| End of input after the last command | Exited cleanly |

These runs confirmed that the five string variables, the command conditions, and the `while` loop work together as required for Activity 1.
