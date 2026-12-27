string book1 = "";
string book2 = "";
string book3 = "";
string book4 = "";
string book5 = "";

bool running = true;

Console.WriteLine("Library Management System");
Console.WriteLine("Store up to five books by title.");

while (running)
{
    Console.WriteLine();
    Console.WriteLine("Commands: add, remove, display, exit");
    Console.Write("Enter a command: ");

    string? commandInput = Console.ReadLine();

    if (commandInput == null)
    {
        running = false;
        Console.WriteLine("Input ended. Goodbye.");
    }
    else
    {
        string command = commandInput.Trim().ToLowerInvariant();

        if (command == "add")
        {
            if (book1 != "" && book2 != "" && book3 != "" && book4 != "" && book5 != "")
            {
                Console.WriteLine("The library is full. You cannot add more than five books.");
            }
            else
            {
                Console.Write("Enter the book title: ");
                string? titleInput = Console.ReadLine();

                if (titleInput == null)
                {
                    running = false;
                    Console.WriteLine("Input ended. Goodbye.");
                }
                else
                {
                    string title = titleInput.Trim();

                    if (title == "")
                    {
                        Console.WriteLine("Book title cannot be empty.");
                    }
                    else if (book1 == "")
                    {
                        book1 = title;
                        Console.WriteLine($"Added '{title}'.");
                    }
                    else if (book2 == "")
                    {
                        book2 = title;
                        Console.WriteLine($"Added '{title}'.");
                    }
                    else if (book3 == "")
                    {
                        book3 = title;
                        Console.WriteLine($"Added '{title}'.");
                    }
                    else if (book4 == "")
                    {
                        book4 = title;
                        Console.WriteLine($"Added '{title}'.");
                    }
                    else if (book5 == "")
                    {
                        book5 = title;
                        Console.WriteLine($"Added '{title}'.");
                    }
                }
            }
        }
        else if (command == "remove")
        {
            Console.Write("Enter the book title to remove: ");
            string? titleInput = Console.ReadLine();

            if (titleInput == null)
            {
                running = false;
                Console.WriteLine("Input ended. Goodbye.");
            }
            else
            {
                string title = titleInput.Trim();

                if (title == "")
                {
                    Console.WriteLine("Book title cannot be empty.");
                }
                else if (book1 == title)
                {
                    book1 = "";
                    Console.WriteLine($"Removed '{title}'.");
                }
                else if (book2 == title)
                {
                    book2 = "";
                    Console.WriteLine($"Removed '{title}'.");
                }
                else if (book3 == title)
                {
                    book3 = "";
                    Console.WriteLine($"Removed '{title}'.");
                }
                else if (book4 == title)
                {
                    book4 = "";
                    Console.WriteLine($"Removed '{title}'.");
                }
                else if (book5 == title)
                {
                    book5 = "";
                    Console.WriteLine($"Removed '{title}'.");
                }
                else
                {
                    Console.WriteLine($"No book titled '{title}' was found.");
                }
            }
        }
        else if (command == "display")
        {
            Console.WriteLine("Books in the library:");

            bool hasBooks = false;

            if (book1 != "")
            {
                Console.WriteLine(book1);
                hasBooks = true;
            }

            if (book2 != "")
            {
                Console.WriteLine(book2);
                hasBooks = true;
            }

            if (book3 != "")
            {
                Console.WriteLine(book3);
                hasBooks = true;
            }

            if (book4 != "")
            {
                Console.WriteLine(book4);
                hasBooks = true;
            }

            if (book5 != "")
            {
                Console.WriteLine(book5);
                hasBooks = true;
            }

            if (!hasBooks)
            {
                Console.WriteLine("There are no books in the library.");
            }
        }
        else if (command == "exit")
        {
            running = false;
            Console.WriteLine("Goodbye.");
        }
        else
        {
            Console.WriteLine("Invalid command. Please enter add, remove, display, or exit.");
        }
    }
}
