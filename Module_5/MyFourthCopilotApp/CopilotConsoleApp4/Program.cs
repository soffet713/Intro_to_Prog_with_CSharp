using System;
using System.Collections.Generic;
using System.Linq;

namespace CopilotConsoleApp4
{
    class Book
    {
        public string Title { get; set; }
        public bool IsBorrowed { get; set; }
    }

    class LibraryManager
    {
        // We move these to the class level so they are easy to adjust in one place
        const int MaxBorrowLimit = 3;

        static void Main()
        {
            List<Book> library = new List<Book>();
            int currentBorrowedCount = 0;

            while (true)
            {
                DisplayMenu();
                string action = Console.ReadLine()?.ToLower().Trim();

                switch (action)
                {
                    case "1": case "add":
                        AddBook(library);
                        break;
                    case "2": case "remove":
                        RemoveBook(library, ref currentBorrowedCount);
                        break;
                    case "3": case "search":
                        SearchBook(library);
                        break;
                    case "4": case "borrow":
                        BorrowBook(library, ref currentBorrowedCount);
                        break;
                    case "5": case "check-in":
                        CheckInBook(library, ref currentBorrowedCount);
                        break;
                    case "6": case "display":
                        DisplayLibrary(library);
                        break;
                    case "7": case "exit":
                        return; // Exits the program
                    default:
                        Console.WriteLine("Invalid Entry. Please try again.");
                        break;
                }
            }
        }

        // --- SPECIALIZED METHODS ---

        static void DisplayMenu()
        {
            Console.WriteLine("\n--- Library Menu ---");
            Console.WriteLine("1. Add  2. Remove  3. Search  4. Borrow  5. Check-in  6. Display  7. Exit");
            Console.Write("Action: ");
        }

        static void AddBook(List<Book> library)
        {
            Console.Write("Enter title to add: ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
                Console.WriteLine("Title cannot be empty.");
            else if (library.Any(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
                Console.WriteLine("This book is already in the library.");
            else
            {
                library.Add(new Book { Title = title, IsBorrowed = false });
                Console.WriteLine("Book added successfully.");
            }
        }

        static void RemoveBook(List<Book> library, ref int borrowedCount)
        {
            Console.Write("Enter title to remove: ");
            string title = Console.ReadLine();
            var book = library.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (book != null)
            {
                if (book.IsBorrowed) borrowedCount--; 
                library.Remove(book);
                Console.WriteLine("Book removed from collection.");
            }
            else Console.WriteLine("Book not found.");
        }

        static void SearchBook(List<Book> library)
        {
            Console.Write("Search for title: ");
            string query = Console.ReadLine();
            var foundBook = library.FirstOrDefault(b => b.Title.Equals(query, StringComparison.OrdinalIgnoreCase));

            if (foundBook != null)
                Console.WriteLine($"Found: {foundBook.Title} | Status: {(foundBook.IsBorrowed ? "Borrowed" : "Available")}");
            else
                Console.WriteLine("Book not found in Collection.");
        }

        static void BorrowBook(List<Book> library, ref int borrowedCount)
        {
            if (borrowedCount >= MaxBorrowLimit)
            {
                Console.WriteLine($"Limit reached! You can only borrow {MaxBorrowLimit} books.");
                return;
            }

            Console.Write("Enter title to borrow: ");
            string title = Console.ReadLine();
            var book = library.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase) && !b.IsBorrowed);

            if (book != null)
            {
                book.IsBorrowed = true;
                borrowedCount++;
                Console.WriteLine($"You checked out: {book.Title}");
            }
            else Console.WriteLine("Book is unavailable or doesn't exist.");
        }

        static void CheckInBook(List<Book> library, ref int borrowedCount)
        {
            Console.Write("Enter title to return: ");
            string title = Console.ReadLine();
            var book = library.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase) && b.IsBorrowed);

            if (book != null)
            {
                book.IsBorrowed = false;
                borrowedCount--;
                Console.WriteLine($"Successfully returned: {book.Title}");
            }
            else Console.WriteLine("You haven't borrowed this book.");
        }

        static void DisplayLibrary(List<Book> library)
        {
            Console.WriteLine("\n--- Available Books ---");
            if (!library.Any()) Console.WriteLine("The library is empty.");
            foreach (var b in library)
                Console.WriteLine($"- {b.Title} ({(b.IsBorrowed ? "Out" : "In")})");
        }
    }
}