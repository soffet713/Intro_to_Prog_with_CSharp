using System;
using System.Threading.Tasks;

namespace LongOperationAsyncApp
{
    class Program
    {
        public async Task PerformLongOperationAsync()
        {
            // Try to perform the task with a 3 second delay
            // Catch any exceptions
            try
            {
                Console.WriteLine("Operation started...");
                await Task.Delay(3000);
                throw new Exception("Operation Failed Due to Incorrect Data Type.");
                Console.WriteLine("Operation completed...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        static async Task Main(string[] args)
        {
            // Create a new instance of a Program
            Program program = new Program();

            // Await and use Task.Run to execute asynchronous method PerformLongOperation
            await Task.Run(async () => await program.PerformLongOperationAsync());

            // This line only runs AFTER the task completes
            Console.WriteLine("Main method completed.");
        }
    }
}
