using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Initial collection of 5 books
        List<string> library = new List<string> 
        { 
            "The Great Gatsby", 
            "1984", 
            "The Hobbit", 
            "C# in Depth", 
            "The Alchemist" 
        };

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Digital Library Menu ---");
            Console.WriteLine("1. View Books");
            Console.WriteLine("2. Add Book");
            Console.WriteLine("3. Remove Book");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DisplayBooks(library);
                    break;
                case "2":
                    AddBook(library);
                    break;
                case "3":
                    RemoveBook(library);
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void DisplayBooks(List<string> books)
    {
        Console.WriteLine("\n--- Current Collection ---");
        if (books.Count == 0)
        {
            Console.WriteLine("The library is currently empty.");
        }
        else
        {
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
        }
    }

    static void AddBook(List<string> books)
    {
        Console.Write("Enter the title of the book to add: ");
        string newBook = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newBook))
        {
            books.Add(newBook);
            Console.WriteLine($"'{newBook}' has been added.");
        }
    }

    static void RemoveBook(List<string> books)
    {
        Console.Write("Enter the title of the book to remove: ");
        string titleToRemove = Console.ReadLine();

        // Using Remove() which returns true if successful
        if (books.Remove(titleToRemove))
        {
            Console.WriteLine($"'{titleToRemove}' was removed successfully.");
        }
        else
        {
            Console.WriteLine("Book not found. Please check the spelling and try again.");
        }
    }
}