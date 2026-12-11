
using System;
using System.Collections.Generic;
using System.Linq;

class Module2Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        Console.WriteLine("All Orders:");
        orders.ToList().ForEach(o =>
            Console.WriteLine(o.OrderId + " " + o.CustomerName + " " + o.Category + " " + o.TotalAmount));

        Console.WriteLine("\nDelivered Orders:");
        orders.Where(o => o.IsDelivered)
              .ToList()
              .ForEach(o => Console.WriteLine(o.CustomerName));

        Console.WriteLine("\nElectronics Orders:");
        orders.Where(o => o.Category == "Electronics")
              .ToList()
              .ForEach(o => Console.WriteLine(o.CustomerName));

        Console.WriteLine("\nOrders Above 500:");
        orders.Where(o => o.TotalAmount > 500)
              .ToList()
              .ForEach(o => Console.WriteLine(o.CustomerName + " " + o.TotalAmount));

        Console.WriteLine("\nTotal Sales:");
        Console.WriteLine(orders.Sum(o => o.TotalAmount));

        Console.WriteLine("\nAverage Order Amount:");
        Console.WriteLine(orders.Average(o => o.TotalAmount));

        Console.WriteLine("\nHighest Order:");
        Console.WriteLine(orders.Max(o => o.TotalAmount));
    }
}
