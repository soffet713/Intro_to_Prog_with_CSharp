using System;
using System.Collections.Generic;
using System.Linq;

class LibraryManager
{
    static void Main()
    {
        // 1. Reduced Repetition: Use a List instead of book1, book2, book3, etc.
        List<string> library = new List<string>();
        const int MaxCapacity = 5;

        while (true)
        {
            Console.WriteLine($"\nBooks in library: {library.Count}/{MaxCapacity}");
            Console.WriteLine("Would you like to add or remove a book? (add/remove/exit)");
            
            // 2. Improve Readability: Normalize input immediately
            string action = Console.ReadLine()?.ToLower().Trim();

            if (action == "add")
            {
                if (library.Count >= MaxCapacity)
                {
                    Console.WriteLine("The library is full. No more books can be added.");
                }
                else
                {
                    Console.WriteLine("Enter the title of the book to add:");
                    string newBook = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newBook))
                    {
                        library.Add(newBook);
                        Console.WriteLine($"Added: \"{newBook}\"");
                    }
                }
            }
            else if (action == "remove")
            {
                if (library.Count == 0)
                {
                    Console.WriteLine("The library is empty. No books to remove.");
                }
                else
                {
                    Console.WriteLine("Enter the title of the book to remove:");
                    string removeBook = Console.ReadLine();

                    // 3. Simplify Logic: List.Remove handles the search and deletion in one line
                    if (library.Remove(removeBook)) 
                    {
                        Console.WriteLine("Book removed successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Book not found (Note: removal is case-sensitive).");
                    }
                }
            }
            else if (action == "exit")
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid action. Please type 'add', 'remove', or 'exit'.");
            }

            // Display books using a simple loop
            Console.WriteLine("\nAvailable books:");
            if (library.Count == 0) Console.WriteLine("[Empty]");
            foreach (var book in library)
            {
                Console.WriteLine($"- {book}");
            }
        }
    }
}