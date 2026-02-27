namespace SieMarket;

public class Item
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal PricePerUnit { get; set; }

    public decimal PriceOfItem => Quantity * PricePerUnit;

  

}