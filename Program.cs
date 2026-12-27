const int libraryCapacity = 5;

string[] books = CreateEmptyLibrary(libraryCapacity);
bool isRunning = true;

Console.WriteLine("Library Management System");
Console.WriteLine("Store up to five books by title.");

while (isRunning)
{
    DisplayMenu();
    Console.Write("Enter a command: ");

    string? commandInput = Console.ReadLine();

    if (commandInput == null)
    {
        isRunning = false;
        Console.WriteLine("Input ended. Goodbye.");
    }
    else
    {
        string command = NormalizeInput(commandInput).ToLowerInvariant();

        if (command == "add")
        {
            AddBook();
        }
        else if (command == "remove")
        {
            RemoveBook();
        }
        else if (command == "display")
        {
            DisplayBooks();
        }
        else if (command == "search")
        {
            SearchBook();
        }
        else if (command == "exit")
        {
            isRunning = false;
            Console.WriteLine("Goodbye.");
        }
        else
        {
            Console.WriteLine("Invalid command. Please enter add, remove, display, search, or exit.");
        }
    }
}

string[] CreateEmptyLibrary(int capacity)
{
    string[] libraryBooks = new string[capacity];

    for (int index = 0; index < libraryBooks.Length; index++)
    {
        libraryBooks[index] = "";
    }

    return libraryBooks;
}

void DisplayMenu()
{
    Console.WriteLine();
    Console.WriteLine("Commands: add, remove, display, search, exit");
}

string NormalizeInput(string input)
{
    return input.Trim();
}

string? ReadNormalizedTitle(string prompt)
{
    Console.Write(prompt);
    string? titleInput = Console.ReadLine();

    if (titleInput == null)
    {
        return null;
    }

    return NormalizeInput(titleInput);
}

bool IsLibraryFull(string[] libraryBooks)
{
    for (int index = 0; index < libraryBooks.Length; index++)
    {
        if (libraryBooks[index] == "")
        {
            return false;
        }
    }

    return true;
}

int FindFirstEmptySlot(string[] libraryBooks)
{
    for (int index = 0; index < libraryBooks.Length; index++)
    {
        if (libraryBooks[index] == "")
        {
            return index;
        }
    }

    return -1;
}

int FindBookIndex(string[] libraryBooks, string title)
{
    for (int index = 0; index < libraryBooks.Length; index++)
    {
        if (libraryBooks[index] != "" &&
            string.Equals(libraryBooks[index], title, StringComparison.OrdinalIgnoreCase))
        {
            return index;
        }
    }

    return -1;
}

void AddBook()
{
    if (IsLibraryFull(books))
    {
        Console.WriteLine("The library is full. You cannot add more than five books.");
        return;
    }

    string? title = ReadNormalizedTitle("Enter the book title: ");

    if (title == null)
    {
        isRunning = false;
        Console.WriteLine("Input ended. Goodbye.");
        return;
    }

    if (title == "")
    {
        Console.WriteLine("Book title cannot be empty.");
        return;
    }

    int emptySlotIndex = FindFirstEmptySlot(books);
    books[emptySlotIndex] = title;
    Console.WriteLine($"Added '{title}'.");
}

void RemoveBook()
{
    string? title = ReadNormalizedTitle("Enter the book title to remove: ");

    if (title == null)
    {
        isRunning = false;
        Console.WriteLine("Input ended. Goodbye.");
        return;
    }

    if (title == "")
    {
        Console.WriteLine("Book title cannot be empty.");
        return;
    }

    int bookIndex = FindBookIndex(books, title);

    if (bookIndex == -1)
    {
        Console.WriteLine($"No book titled '{title}' was found.");
    }
    else
    {
        string storedTitle = books[bookIndex];
        books[bookIndex] = "";
        Console.WriteLine($"Removed '{storedTitle}'.");
    }
}

void SearchBook()
{
    string? title = ReadNormalizedTitle("Enter the book title to search: ");

    if (title == null)
    {
        isRunning = false;
        Console.WriteLine("Input ended. Goodbye.");
        return;
    }

    if (title == "")
    {
        Console.WriteLine("Book title cannot be empty.");
        return;
    }

    int bookIndex = FindBookIndex(books, title);

    if (bookIndex == -1)
    {
        Console.WriteLine($"No book titled '{title}' was found.");
    }
    else
    {
        string storedTitle = books[bookIndex];
        Console.WriteLine($"'{storedTitle}' is available in the library.");
    }
}

void DisplayBooks()
{
    Console.WriteLine("Books in the library:");

    bool hasBooks = false;

    for (int index = 0; index < books.Length; index++)
    {
        if (books[index] != "")
        {
            Console.WriteLine(books[index]);
            hasBooks = true;
        }
    }

    if (!hasBooks)
    {
        Console.WriteLine("There are no books in the library.");
    }
}
