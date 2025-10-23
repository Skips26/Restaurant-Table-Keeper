using System;
using System.Collections.Generic;

namespace Restaurant_Table_Keeper.Models
{
    /// <summary>
    /// Represents a restaurant table
    /// </summary>
    public class Table
    {
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        public TableStatus Status { get; set; }
        public List<OrderItem> CurrentOrder { get; set; }
        public Reservation CurrentReservation { get; set; }
        public DateTime? OccupiedSince { get; set; }

        public Table(int tableNumber, int capacity)
        {
            TableNumber = tableNumber;
            Capacity = capacity;
            Status = TableStatus.Available;
            CurrentOrder = new List<OrderItem>();
        }

        public decimal GetTotal()
        {
            decimal total = 0;
            foreach (var item in CurrentOrder)
            {
                total += item.Price * item.Quantity;
            }
            return total;
        }
    }

    public enum TableStatus
    {
        Available,
        Occupied,
        Reserved,
        Cleaning
    }
}