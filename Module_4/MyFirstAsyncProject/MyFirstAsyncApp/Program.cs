using System;
using System.Threading.Tasks;

namespace MyFirstAsyncApp
{
    class Program
    {
        public async Task DownloadDataAsync1()
        {
            // Try to perform the task with a 3 second delay
            // Catch any exceptions
            try
            {
                Console.WriteLine("Download 1 started...");
                await Task.Delay(3000);
                Console.WriteLine("Download 1 completed...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public async Task DownloadDataAsync2()
        {
            // Try to perform the task with a 5 second delay
            // Catch any exceptions
            try
            {
                Console.WriteLine("Download 2 started...");
                await Task.Delay(5000);
                Console.WriteLine("Download 2 completed...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        static async Task Main(string[] args)
        {
            // Create an instance of the Program class
            Program myProgram = new Program();

            // Create two tasks to run simultaneously
            Task task1 = myProgram.DownloadDataAsync1();
            Task task2 = myProgram.DownloadDataAsync2();

            // Write to the console when the downloads begin, what for both to finish,
            // then write again to the console that they have both completed
            Console.WriteLine("Starting Parallel Downloads...");
            await Task.WhenAll(task1, task2);
            Console.WriteLine("Both downloads have completed!");

            // Keep the console open to see the result
            Console.WriteLine("Pres any key to exit.");
            Console.ReadKey();
        }
    }
}
