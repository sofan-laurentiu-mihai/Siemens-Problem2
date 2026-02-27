using SieMarket;
using System.Collections.Generic;

// itemA: 1000; itemB: 500; itemC: 200;
// UserA -> comanda 200 itemA, 100 itemB;    UserB -> comanda 200 itemB, 100 itemC;
// ["itemA": 200, "itemB": 300, "itemC": 100]
// cout << q["itemA"] => 200
// dictionaru ii o lista de key-value pairs ("itemA": 200)


public class Order
{
    public bool discountApplied;
    public string CustomerName { get; set; }
    public List<Item> Items { get; set;} = new List<Item>();


    public decimal TotalOrder()
    {
        decimal total = 0;

        foreach(var item in Items)
        {
            total += item.PriceOfItem;
        }

        if (total > 500)
        {
            total = total - (total * 0.1m);
            discountApplied = true;
            
        }
        else
        {
            discountApplied = false;
        }

        return total;
    }



public int TotalAmount()
    {
        int totalQuantity = 0;

        foreach(var item in Items)
        {
            if (item.Quantity > totalQuantity && totalQuantity == 0)
            {
                totalQuantity += item.Quantity;

            }
            else
            { 
                totalQuantity += item.Quantity;
            }
            
            
        }

         return totalQuantity;
    }
    
}