using System;

namespace CopilotConsoleApp2
{
    class LibraryManager
    {
        static void Main()
        {
            // Using a List instead of individual variables
            List<string> library = new List<string>();

            while (true)
            {
                Console.WriteLine("\nWould you like to add or remove a book? (add/remove/exit)");
                string action = Console.ReadLine()?.ToLower(); // Normalize input to lowercase

                if (action == "add")
                {
                    Console.WriteLine("Enter the title of the book to add:");
                    string newBook = Console.ReadLine();
                    
                    if (!string.IsNullOrWhiteSpace(newBook))
                    {
                        library.Add(newBook);
                        Console.WriteLine($"Added: {newBook}");
                    }
                }
                else if (action == "remove")
                {
                    Console.WriteLine("Enter the title of the book to remove:");
                    string removeBook = Console.ReadLine();

                    // Remove() returns true if it found and removed the item
                    if (library.Remove(removeBook))
                    {
                        Console.WriteLine("Book removed successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Book not found.");
                    }
                }
                else if (action == "exit")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid action.");
                }

                // Display the list of books dynamically
                Console.WriteLine("\n--- Available Books ---");
                if (library.Count == 0)
                {
                    Console.WriteLine("[The library is empty]");
                }
                else
                {
                    foreach (string book in library)
                    {
                        Console.WriteLine("- " + book);
                    }
                }
            }
        }
    }
}