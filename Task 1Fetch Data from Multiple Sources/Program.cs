using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConcurrentApiSimulation
{
  
    public class User { public int Id { get; set; } public string Name { get; set; } }
    public class Order { public int Id { get; set; } public string Product { get; set; } }
    public class Product { public int Id { get; set; } public string Name { get; set; } }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Fetching data from multiple sources concurrently...");

            // Start all tasks concurrently
            Task<List<User>> usersTask = GetUsersAsync();
            Task<List<Order>> ordersTask = GetOrdersAsync();
            Task<List<Product>> productsTask = GetProductsAsync();

            // Wait for all tasks to finish
            await Task.WhenAll(usersTask, ordersTask, productsTask);

            // Get results
            var users = usersTask.Result;
            var orders = ordersTask.Result;
            var products = productsTask.Result;

            // Display results
            Console.WriteLine("\nUsers:");
           
            foreach (var u in users) Console.WriteLine($"Id: {u.Id}, Name: {u.Name}");

            Console.WriteLine("\nOrders:");
            foreach (var o in orders) Console.WriteLine($"Id: {o.Id}, Product: {o.Product}");

            Console.WriteLine("\nProducts:");
            foreach (var p in products) Console.WriteLine($"Id: {p.Id}, Name: {p.Name}");
        }

      
        static async Task<List<User>> GetUsersAsync()
        {
            await Task.Delay(2000); 
            return new List<User>
            {
                new User { Id = 1, Name = "Alice" },
                new User { Id = 2, Name = "Bob" }
            };
        }

        static async Task<List<Order>> GetOrdersAsync()
        {
            await Task.Delay(3000); 
            return new List<Order>
            {
                new Order { Id = 1, Product = "C# Basics" },
                new Order { Id = 2, Product = "ASP.NET Core" }
            };
        }

        static async Task<List<Product>> GetProductsAsync()
        {
            await Task.Delay(1500); 
            return new List<Product>
            {
                new Product { Id = 1, Name = "Laptop" },
                new Product { Id = 2, Name = "Keyboard" }
            };
        }
    }
}
