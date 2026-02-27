using System.Diagnostics;
using SieMarket;

Market openMarket = new Market();

Item item1 = new Item { ProductName = "Laptop", Quantity = 5, PricePerUnit = 100.99m};
Item item2 = new Item { ProductName = "Tablet", Quantity = 7, PricePerUnit = 37.99m};
Item item3 = new Item { ProductName = "Phone", Quantity = 10, PricePerUnit = 24.99m};

Order order1 = new Order { CustomerName = "Sofan Laurentiu"};
order1.Items.Add(item1);
order1.Items.Add(item2);

Order order2 = new Order { CustomerName = "Ana Maria"};
order2.Items.Add(item1);
order2.Items.Add(item2);
order2.Items.Add(item3);


Console.WriteLine($"Total amount order for the first order: {order1.TotalOrder():N2} RON");
if (order1.discountApplied)
{
    Console.WriteLine("A discount has been applied on this order!");
}
Console.WriteLine("");


Console.WriteLine($"Total amount for the second order: {order2.TotalOrder():N2} RON");
if (order2.discountApplied)
{
    Console.WriteLine("A discount has been applied on this order!");
}
Console.WriteLine("");

openMarket.Orders.Add(order1);
openMarket.Orders.Add(order2);
string biggestCustomer = openMarket.BiggestOrder();
if (biggestCustomer != null)
{
    Console.WriteLine($"The name of the customer with the biggest order is: {biggestCustomer}.");
    Console.WriteLine("");
}
else
{
    Console.WriteLine("No orders have been made.");
}

List<Item> popularItems = openMarket.Popularity();
if (popularItems != null)
{
    Console.WriteLine("The top 3 popular orders are:");
    for(int i = 0; i < popularItems.Count; i++)
    {
        Console.WriteLine($"Item {i+1}: {popularItems[i].ProductName} Sold: {popularItems[i].Quantity}");
    }
}
else
{
    Console.WriteLine("No orders have been made.");
}
