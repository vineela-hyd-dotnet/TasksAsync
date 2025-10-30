using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3AsyncLongRunningDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting long-running operation...\n");

            // Start the async operation but don't block the main thread
            var processingTask = ProcessDataAsync();

            // Main thread remains responsive
            Console.WriteLine("You can still type while processing...\n");

            // Optionally, allow user input while processing
            Console.WriteLine("Type something while processing:");
            string userInput = Console.ReadLine();
            Console.WriteLine($"You typed: {userInput}\n");

            // Await the long-running operation to finish
            await processingTask;

            Console.WriteLine("\nLong-running operation completed!");
        }

        static async Task ProcessDataAsync()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Processing item {i}...");
                await Task.Delay(500); 
            }
        }
    }
}
 
