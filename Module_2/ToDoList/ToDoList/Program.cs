using System;
using Animals;
using Persons;

namespace ToDoList
{
    static class ToDoList
    {
        public static string[] tasks = new string[10];
        public static int taskCount = 0;

        public static void AddTask()
        {
            Console.WriteLine("Please enter a new task to add to list: ");
            string newTask = Console.ReadLine();

            if (taskCount < tasks.Count())
            {
                tasks[taskCount] = newTask;
                taskCount++;
            } else
            {
                Console.WriteLine("To Do List is Currently Full. No New Tasks Can Be Added.");
            }
        }

        public static void CompleteTask()
        {
            Console.WriteLine("Enter a task 1-10 that you would like to mark as Complete: ");
            int taskNumber = int.Parse(Console.ReadLine());

            if (taskNumber > 0 && taskNumber <= 10)
            {
                tasks[taskNumber-1] = tasks[taskNumber-1] + " (Completed)";
                Console.WriteLine($"Task {taskNumber} has been updated: {tasks[taskNumber-1]}");
            } else
            {
                Console.WriteLine("Invalid task number. Please try again.");
                CompleteTask();
            }
        }

        public static void ViewTasks()
        {
            for (int i=0; i < taskCount; i++)
            {
                Console.WriteLine($"Task {i + 1} of {taskCount}: {tasks[i]}");
            }
        }

        public static void Main()
        {
           bool running = false;
           string userChoice = "";

           while (running)
            {
                Console.WriteLine("Choose an option from the menu:\n(1) Add Task\n(2) Complete Task\n(3) View Tasks\n(4) Quit");
                userChoice = Console.ReadLine();

                switch (userChoice)
                {
                    case "1": AddTask();
                    break;
                    case "2": CompleteTask();
                    break;
                    case "3": ViewTasks();
                    break;
                    case "4":
                        running = false;
                    break;
                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                    break;
                }
            }

            Cat myCat = new Cat();
            Dog myDog = new Dog();
            Animal animal = new Animal();

            myCat.Eat();
            myCat.MakeSound();
            myDog.Eat();
            myDog.MakeSound();
            animal.Eat();
            animal.MakeSound();

            Person myPerson1 = new Person("John",38);
            Person myPerson2 = new Person("Brian",43);
            Person myPerson3= new Person("Ashley",27);
            myPerson1.Greet();
            myPerson1.DisplayInfo();
            myPerson2.Greet();
            myPerson2.DisplayInfo();
            myPerson3.Greet();
            myPerson3.DisplayInfo();
        }

    }
}
