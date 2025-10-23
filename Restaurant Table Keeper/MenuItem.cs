using System;

namespace Restaurant_Table_Keeper.Models
{
    /// <summary>
    /// Represents a menu item available for ordering
    /// </summary>
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }

        public MenuItem(int id, string name, decimal price, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
            IsAvailable = true;
        }
    }
}