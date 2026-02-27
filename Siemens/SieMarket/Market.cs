namespace SieMarket;
using System.Collections.Generic;

// functii lambda

public class Market
{
    public List<Order> Orders { get; set; } = new List<Order>();

    public string BiggestOrder()
    {
        if (Orders.Count == 0) return null;

        Order topOrder = Orders[0];

        foreach(var currentOrder in Orders)
        {
            decimal currentTotal = currentOrder.TotalOrder();
            decimal topTotal = topOrder.TotalOrder();
            
            if (currentTotal> topTotal)
            {
                topOrder = currentOrder;
            }
        }
        
        return topOrder.CustomerName;
    }

    public List<Item> Popularity()
    {

        Dictionary<string, int> totalQuantities = new Dictionary<string, int>(0);

        foreach (var currentOrder in Orders)
        {
            foreach(var item in currentOrder.Items)
            {
                totalQuantities[item.ProductName] = totalQuantities.GetValueOrDefault(item.ProductName) + item.Quantity;
            }

        }

        var top3 = totalQuantities.OrderByDescending(pair => pair.Value).Take(3).Select(pair => new Item
        {
            ProductName = pair.Key,
            Quantity = pair.Value
        }).ToList();

        return top3;

    }
}