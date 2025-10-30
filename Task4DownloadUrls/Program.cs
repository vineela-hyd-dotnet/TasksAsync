using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Task4DownloadUrls
{
    internal class Program
    {
        // Shared HttpClient instance for the entire program
        private static readonly HttpClient client = new HttpClient();

        static async Task Main(string[] args)
        {
            var urls = new[]
            {
                "https://example.com",
                "https://dotnet.microsoft.com",
                "https://www.microsoft.com"
            };

            Console.WriteLine("Starting downloads...\n");

            // Start all downloads concurrently
            var downloadTasks = urls.Select(url => DownloadAsync(url)).ToArray();

            // Wait for all downloads to complete
            await Task.WhenAll(downloadTasks);

            Console.WriteLine("\nAll downloads completed!");
        }

        static async Task DownloadAsync(string url)
        {
            try
            {
                string content = await client.GetStringAsync(url); // Download page content asynchronously
                Console.WriteLine($"{url}: {content.Length} characters");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{url}: Error - {ex.Message}");
            }
        }
    }
}
