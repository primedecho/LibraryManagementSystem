const int libraryCapacity = 5;
const int borrowingLimit = 3;

Book?[] books = CreateEmptyLibrary(libraryCapacity);
int borrowedCount = 0;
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
        else if (command == "borrow")
        {
            BorrowBook();
        }
        else if (command == "return" || command == "checkin" || command == "check-in")
        {
            ReturnBook();
        }
        else if (command == "exit")
        {
            isRunning = false;
            Console.WriteLine("Goodbye.");
        }
        else
        {
            Console.WriteLine("Invalid command. Please enter add, remove, display, search, borrow, return, or exit.");
        }
    }
}

Book?[] CreateEmptyLibrary(int capacity)
{
    return new Book?[capacity];
}

void DisplayMenu()
{
    Console.WriteLine();
    Console.WriteLine("Commands: add, remove, display, search, borrow, return, exit");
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

bool IsLibraryFull(Book?[] libraryBooks)
{
    for (int index = 0; index < libraryBooks.Length; index++)
    {
        if (libraryBooks[index] == null)
        {
            return false;
        }
    }

    return true;
}

int FindFirstEmptySlot(Book?[] libraryBooks)
{
    for (int index = 0; index < libraryBooks.Length; index++)
    {
        if (libraryBooks[index] == null)
        {
            return index;
        }
    }

    return -1;
}

int FindBookIndex(Book?[] libraryBooks, string title)
{
    for (int index = 0; index < libraryBooks.Length; index++)
    {
        Book? book = libraryBooks[index];

        if (book != null &&
            string.Equals(book.Title, title, StringComparison.OrdinalIgnoreCase))
        {
            return index;
        }
    }

    return -1;
}

int CountCheckedOutBooks(Book?[] libraryBooks)
{
    int checkedOutCount = 0;

    for (int index = 0; index < libraryBooks.Length; index++)
    {
        Book? book = libraryBooks[index];

        if (book != null && book.IsCheckedOut)
        {
            checkedOutCount++;
        }
    }

    return checkedOutCount;
}

string GetAvailabilityText(Book book)
{
    if (book.IsCheckedOut)
    {
        return "checked out";
    }

    return "available";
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

    if (FindBookIndex(books, title) != -1)
    {
        Console.WriteLine($"A book titled '{title}' is already in the library.");
        return;
    }

    int emptySlotIndex = FindFirstEmptySlot(books);
    books[emptySlotIndex] = new Book(title);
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
        return;
    }

    Book book = books[bookIndex]!;

    if (book.IsCheckedOut)
    {
        Console.WriteLine($"'{book.Title}' is checked out and cannot be removed.");
        return;
    }

    books[bookIndex] = null;
    Console.WriteLine($"Removed '{book.Title}'.");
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
        Book book = books[bookIndex]!;
        Console.WriteLine($"'{book.Title}' is in the library and is {GetAvailabilityText(book)}.");
    }
}

void BorrowBook()
{
    string? title = ReadNormalizedTitle("Enter the book title to borrow: ");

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
        Console.WriteLine($"Borrowing rejected. No book titled '{title}' was found.");
        return;
    }

    Book book = books[bookIndex]!;

    if (book.IsCheckedOut)
    {
        Console.WriteLine($"Borrowing rejected. '{book.Title}' is already checked out.");
        return;
    }

    if (borrowedCount >= borrowingLimit)
    {
        Console.WriteLine($"Borrowing rejected. You already have {borrowingLimit} books checked out.");
        return;
    }

    book.IsCheckedOut = true;
    borrowedCount = CountCheckedOutBooks(books);
    Console.WriteLine($"You borrowed '{book.Title}'. Books currently borrowed: {borrowedCount} of {borrowingLimit}.");
}

void ReturnBook()
{
    string? title = ReadNormalizedTitle("Enter the book title to return: ");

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
        Console.WriteLine($"Return rejected. No book titled '{title}' was found.");
        return;
    }

    Book book = books[bookIndex]!;

    if (!book.IsCheckedOut)
    {
        Console.WriteLine($"Return rejected. '{book.Title}' is not checked out.");
        return;
    }

    book.IsCheckedOut = false;
    borrowedCount = CountCheckedOutBooks(books);
    Console.WriteLine($"You returned '{book.Title}'. Books currently borrowed: {borrowedCount} of {borrowingLimit}.");
}

void DisplayBooks()
{
    Console.WriteLine("Books in the library:");

    bool hasBooks = false;

    for (int index = 0; index < books.Length; index++)
    {
        Book? book = books[index];

        if (book != null)
        {
            Console.WriteLine($"{book.Title} ({GetAvailabilityText(book)})");
            hasBooks = true;
        }
    }

    if (!hasBooks)
    {
        Console.WriteLine("There are no books in the library.");
    }
}

class Book
{
    public string Title { get; set; }
    public bool IsCheckedOut { get; set; }

    public Book(string title)
    {
        Title = title;
        IsCheckedOut = false;
    }
}
