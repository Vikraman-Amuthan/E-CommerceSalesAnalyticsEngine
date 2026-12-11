
using System;
using System.Collections.Generic;
using System.Linq;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

class Program
{
    static void Main()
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

        var deliveredOrders = orders.Where(o => o.IsDelivered);
        Console.WriteLine("Delivered Orders:");
        deliveredOrders.ToList().ForEach(o => Console.WriteLine(o.CustomerName + " - " + o.TotalAmount));

        var highValueOrders = orders.Where(o => o.TotalAmount > 500);
        Console.WriteLine("\nOrders Above 500:");
        highValueOrders.ToList().ForEach(o => Console.WriteLine(o.CustomerName + " - " + o.TotalAmount));

        var electronicsOrders = orders.Where(o => o.Category == "Electronics");
        Console.WriteLine("\nElectronics Orders:");
        electronicsOrders.ToList().ForEach(o => Console.WriteLine(o.CustomerName + " - " + o.TotalAmount));

        decimal totalSales = orders.Sum(o => o.TotalAmount);
        Console.WriteLine("\nTotal Sales: " + totalSales);

        var highestOrder = orders.OrderByDescending(o => o.TotalAmount).First();
        Console.WriteLine("\nHighest Order:");
        Console.WriteLine(highestOrder.CustomerName + " - " + highestOrder.TotalAmount);

        int deliveredCount = orders.Count(o => o.IsDelivered);
        Console.WriteLine("\nDelivered Order Count: " + deliveredCount);

        var categorySales = orders.GroupBy(o => o.Category);
        Console.WriteLine("\nCategory-wise Sales:");
        categorySales.ToList().ForEach(g => Console.WriteLine(g.Key + " - " + g.Sum(o => o.TotalAmount)));
    }
}
