using System;

namespace Restaurant_Table_Keeper.Models
{
    /// <summary>
    /// Represents an item ordered at a table
    /// </summary>
    public class OrderItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderedAt { get; set; }
        public string Category { get; set; }
        public string Notes { get; set; }

        public OrderItem(string name, decimal price, int quantity, string category = "")
        {
            Name = name;
            Price = price;
            Quantity = quantity;
            OrderedAt = DateTime.Now;
            Category = category;
        }

        public decimal GetSubtotal()
        {
            return Price * Quantity;
        }
    }
}