
using System;
using System.Collections.Generic;
using System.Linq;

namespace ECommerceSalesAnalytics
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sample Order Data
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },

                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },

                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },

                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },

                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },

                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            // 1. Display all orders
            Console.WriteLine("ALL ORDERS");

            Console.WriteLine(string.Join("\n",
                orders.Select(o =>
                $"{o.OrderId} - {o.CustomerName} - {o.Category} - Rs.{o.TotalAmount}")));

            // 2. Find delivered orders
            Console.WriteLine("\nDELIVERED ORDERS");

            var deliveredOrders = orders.Where(o => o.IsDelivered);

            Console.WriteLine(string.Join("\n",
                deliveredOrders.Select(o => o.CustomerName)));

            // 3. Find Electronics orders
            Console.WriteLine("\nELECTRONICS ORDERS");

            var electronicsOrders = orders.Where(o => o.Category == "Electronics");

            Console.WriteLine(string.Join("\n",
                electronicsOrders.Select(o => o.CustomerName)));

            // 4. Calculate total sales
            Console.WriteLine("\nTOTAL SALES");

            decimal totalSales = orders.Sum(o => o.TotalAmount);

            Console.WriteLine("Rs." + totalSales);

            // 5. Find orders above Rs.500
            Console.WriteLine("\nORDERS ABOVE Rs.500");

            var expensiveOrders = orders.Where(o => o.TotalAmount > 500);

            Console.WriteLine(string.Join("\n",
                expensiveOrders.Select(o => o.CustomerName)));

            // 6. Count total orders
            Console.WriteLine("\nTOTAL NUMBER OF ORDERS");

            Console.WriteLine(orders.Count());

            // 7. Group orders by category
            Console.WriteLine("\nCATEGORY-WISE ORDER COUNT");

            var categorySummary = orders.GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalOrders = g.Count(),
                    TotalAmount = g.Sum(o => o.TotalAmount)
                });

            Console.WriteLine(string.Join("\n",
                categorySummary.Select(g =>
                $"{g.Category}: {g.TotalOrders} orders, Rs.{g.TotalAmount}")));
        }
    }
}
