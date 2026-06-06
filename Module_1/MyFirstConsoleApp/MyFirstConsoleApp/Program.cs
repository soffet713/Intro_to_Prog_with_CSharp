// See https://aka.ms/new-console-template for more information
using System;
using System.Drawing;
using Pastel;

namespace MyFirstConsoleApp
{
/*
    static class Program
    {
        // Method to calculate the final price after a discount
        public static double ApplyDiscount(double price, double discountPercentage)
        {
            return price * discountPercentage;
        }

        public static void Main()
        {
            double finalPrice = ApplyDiscount(1000, 15);
            Console.WriteLine("The final price is: " + finalPrice);
        }
    }
*/
    static class Calculator
    {
        // Method for adding two numbers together
        public static int Add(int number1, int number2)
        {
            return number1 + number2;
        }

        public static void DisplayNumbers()
        {
            for (int i=1; i<=10; i++)
            {
                Console.WriteLine(i);
            }
        }

        public static void GreetUser()
        {
            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine($"Hello, {name}!");
        }

        public static void Main()
        {
            int number1 = 7;
            int number2 = 8;

            int result = Add(number1,number2);

            Console.WriteLine($"{number1} + {number2} = {result}");
            Console.WriteLine("\n");
            DisplayNumbers();
            GreetUser();
        }
    }
}

