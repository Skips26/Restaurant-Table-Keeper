using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Restaurant_Table_Keeper.Models;

namespace Restaurant_Table_Keeper.Services
{
    /// <summary>
    /// Service class to manage restaurant operations
    /// </summary>
    public class RestaurantService
    {
        private List<Table> tables;
        private List<Reservation> reservations;
        private List<MenuItem> menu;
        private int nextReservationId;
        private const string MenuFilePath = "menu.txt";

        public RestaurantService()
        {
            tables = new List<Table>();
            reservations = new List<Reservation>();
            menu = new List<MenuItem>();
            nextReservationId = 1;
            InitializeDefaultData();
        }

        private void InitializeDefaultData()
        {
            // Initialize tables
            for (int i = 1; i <= 10; i++)
            {
                int capacity = i <= 4 ? 2 : (i <= 8 ? 4 : 6);
                tables.Add(new Table(i, capacity));
            }

            // Load menu from file
            LoadMenuFromFile();
        }

        private void LoadMenuFromFile()
        {
            try
            {
                if (!File.Exists(MenuFilePath))
                {
                    CreateDefaultMenuFile();
                }

                string[] lines = File.ReadAllLines(MenuFilePath);
                int id = 1;

                foreach (string line in lines)
                {
                    // Skip empty lines and comments
                    if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                        continue;

                    // Expected format: Name|Price|Category|Description
                    string[] parts = line.Split('|');
                    if (parts.Length >= 3)
                    {
                        string name = parts[0].Trim();
                        decimal price;
                        if (decimal.TryParse(parts[1].Trim(), out price))
                        {
                            string category = parts[2].Trim();
                            string description = parts.Length >= 4 ? parts[3].Trim() : "";

                            MenuItem item = new MenuItem(id++, name, price, category)
                            {
                                Description = description
                            };
                            menu.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // If file loading fails, use default menu
                System.Windows.Forms.MessageBox.Show(
                    $"Error loading menu from file: {ex.Message}\nUsing default menu.",
                    "Menu Loading Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                LoadDefaultMenu();
            }
        }

        private void CreateDefaultMenuFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(MenuFilePath))
                {
                    writer.WriteLine("# Restaurant Menu File");
                    writer.WriteLine("# Format: Name|Price|Category|Description");
                    writer.WriteLine("# Lines starting with # are comments");
                    writer.WriteLine();
                    writer.WriteLine("# Appetizers");
                    writer.WriteLine("Caesar Salad|8.99|Appetizers|Fresh romaine lettuce with Caesar dressing");
                    writer.WriteLine("Garlic Bread|5.99|Appetizers|Toasted bread with garlic butter");
                    writer.WriteLine("Chicken Wings|9.99|Appetizers|Spicy buffalo wings");
                    writer.WriteLine();
                    writer.WriteLine("# Main Course");
                    writer.WriteLine("Grilled Chicken|15.99|Main Course|Tender grilled chicken breast");
                    writer.WriteLine("Beef Steak|24.99|Main Course|Premium cut ribeye steak");
                    writer.WriteLine("Pasta Carbonara|13.99|Main Course|Creamy pasta with bacon");
                    writer.WriteLine("Margherita Pizza|12.99|Main Course|Classic tomato and mozzarella");
                    writer.WriteLine("Grilled Salmon|18.99|Main Course|Fresh Atlantic salmon");
                    writer.WriteLine();
                    writer.WriteLine("# Desserts");
                    writer.WriteLine("Tiramisu|6.99|Desserts|Italian coffee-flavored dessert");
                    writer.WriteLine("Chocolate Cake|7.99|Desserts|Rich chocolate layer cake");
                    writer.WriteLine("Ice Cream|4.99|Desserts|Vanilla or chocolate");
                    writer.WriteLine();
                    writer.WriteLine("# Beverages");
                    writer.WriteLine("Soda|2.99|Beverages|Coca-Cola, Sprite, or Fanta");
                    writer.WriteLine("Water|1.99|Beverages|Bottled water");
                    writer.WriteLine("Wine Glass|8.99|Beverages|Red or white wine");
                    writer.WriteLine("Coffee|3.99|Beverages|Freshly brewed coffee");
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error creating default menu file: {ex.Message}",
                    "File Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void LoadDefaultMenu()
        {
            menu.Clear();
            AddMenuItem(new MenuItem(1, "Caesar Salad", 8.99m, "Appetizers"));
            AddMenuItem(new MenuItem(2, "Garlic Bread", 5.99m, "Appetizers"));
            AddMenuItem(new MenuItem(3, "Grilled Chicken", 15.99m, "Main Course"));
            AddMenuItem(new MenuItem(4, "Beef Steak", 24.99m, "Main Course"));
            AddMenuItem(new MenuItem(5, "Pasta Carbonara", 13.99m, "Main Course"));
            AddMenuItem(new MenuItem(6, "Margherita Pizza", 12.99m, "Main Course"));
            AddMenuItem(new MenuItem(7, "Tiramisu", 6.99m, "Desserts"));
            AddMenuItem(new MenuItem(8, "Chocolate Cake", 7.99m, "Desserts"));
            AddMenuItem(new MenuItem(9, "Soda", 2.99m, "Beverages"));
            AddMenuItem(new MenuItem(10, "Water", 1.99m, "Beverages"));
            AddMenuItem(new MenuItem(11, "Wine Glass", 8.99m, "Beverages"));
        }

        public List<Table> GetAllTables()
        {
            return tables;
        }

        public Table GetTable(int tableNumber)
        {
            return tables.FirstOrDefault(t => t.TableNumber == tableNumber);
        }

        public List<MenuItem> GetMenu()
        {
            return menu.Where(m => m.IsAvailable).ToList();
        }

        public List<MenuItem> GetMenuByCategory(string category)
        {
            return menu.Where(m => m.IsAvailable && m.Category == category).ToList();
        }

        public List<string> GetCategories()
        {
            return menu.Select(m => m.Category).Distinct().OrderBy(c => c).ToList();
        }

        public void AddMenuItem(MenuItem item)
        {
            menu.Add(item);
        }

        public void ReloadMenu()
        {
            menu.Clear();
            LoadMenuFromFile();
        }

        public bool OccupyTable(int tableNumber)
        {
            var table = GetTable(tableNumber);
            if (table != null && table.Status == TableStatus.Available)
            {
                table.Status = TableStatus.Occupied;
                table.OccupiedSince = DateTime.Now;
                return true;
            }
            return false;
        }

        public bool AddItemToTable(int tableNumber, MenuItem menuItem, int quantity, string notes = "")
        {
            var table = GetTable(tableNumber);
            if (table != null && table.Status == TableStatus.Occupied)
            {
                var orderItem = new OrderItem(menuItem.Name, menuItem.Price, quantity, menuItem.Category)
                {
                    Notes = notes
                };
                table.CurrentOrder.Add(orderItem);
                return true;
            }
            return false;
        }

        public bool RemoveItemFromTable(int tableNumber, int itemIndex)
        {
            var table = GetTable(tableNumber);
            if (table != null && itemIndex >= 0 && itemIndex < table.CurrentOrder.Count)
            {
                table.CurrentOrder.RemoveAt(itemIndex);
                return true;
            }
            return false;
        }

        public decimal GetTableTotal(int tableNumber)
        {
            var table = GetTable(tableNumber);
            return table?.GetTotal() ?? 0;
        }

        public bool ClearTable(int tableNumber)
        {
            var table = GetTable(tableNumber);
            if (table != null)
            {
                table.CurrentOrder.Clear();
                table.Status = TableStatus.Available;
                table.OccupiedSince = null;
                table.CurrentReservation = null;
                return true;
            }
            return false;
        }

        public Reservation AddReservation(string customerName, string phoneNumber,
            DateTime reservationTime, int partySize, int tableNumber)
        {
            var reservation = new Reservation(nextReservationId++, customerName,
                phoneNumber, reservationTime, partySize, tableNumber);
            reservations.Add(reservation);

            var table = GetTable(tableNumber);
            if (table != null)
            {
                table.Status = TableStatus.Reserved;
                table.CurrentReservation = reservation;
            }

            return reservation;
        }

        public List<Reservation> GetAllReservations()
        {
            return reservations.OrderBy(r => r.ReservationTime).ToList();
        }

        public List<Reservation> GetReservationsForDate(DateTime date)
        {
            return reservations.Where(r => r.ReservationTime.Date == date.Date)
                              .OrderBy(r => r.ReservationTime)
                              .ToList();
        }

        public List<Reservation> GetOverdueReservations()
        {
            DateTime now = DateTime.Now;
            int gracePeriodMinutes = 15; // Grace period before notification

            return reservations.Where(r =>
                r.Status == ReservationStatus.Confirmed &&
                r.ReservationTime <= now &&
                r.ReservationTime >= now.AddMinutes(-gracePeriodMinutes))
                .ToList();
        }

        public bool CancelReservation(int reservationId)
        {
            var reservation = reservations.FirstOrDefault(r => r.ReservationId == reservationId);
            if (reservation != null)
            {
                reservation.Status = ReservationStatus.Cancelled;
                var table = GetTable(reservation.TableNumber);
                if (table != null && table.Status == TableStatus.Reserved)
                {
                    table.Status = TableStatus.Available;
                    table.CurrentReservation = null;
                }
                return true;
            }
            return false;
        }

        public bool SeatReservation(int reservationId)
        {
            var reservation = reservations.FirstOrDefault(r => r.ReservationId == reservationId);
            if (reservation != null && reservation.Status == ReservationStatus.Confirmed)
            {
                reservation.Status = ReservationStatus.Seated;
                OccupyTable(reservation.TableNumber);
                return true;
            }
            return false;
        }

        public bool MarkReservationAsNoShow(int reservationId)
        {
            var reservation = reservations.FirstOrDefault(r => r.ReservationId == reservationId);
            if (reservation != null && reservation.Status == ReservationStatus.Confirmed)
            {
                reservation.Status = ReservationStatus.NoShow;
                var table = GetTable(reservation.TableNumber);
                if (table != null && table.Status == TableStatus.Reserved)
                {
                    table.Status = TableStatus.Available;
                    table.CurrentReservation = null;
                }
                return true;
            }
            return false;
        }
    }
}