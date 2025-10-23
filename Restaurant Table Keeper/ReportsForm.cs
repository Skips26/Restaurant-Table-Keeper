using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Restaurant_Table_Keeper.Models;
using Restaurant_Table_Keeper.Services;

namespace Restaurant_Table_Keeper.Forms
{
    /// <summary>
    /// Form for viewing restaurant reports and statistics
    /// </summary>
    public partial class ReportsForm : Form
    {
        private RestaurantService restaurantService;

        public ReportsForm(RestaurantService service)
        {
            restaurantService = service;
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Restaurant Reports";
        }

        private void InitializeUI()
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Padding = new Padding(20)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            // Report content
            TextBox reportTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                Font = new Font("Courier New", 10),
                ScrollBars = ScrollBars.Vertical
            };

            reportTextBox.Text = GenerateReport();
            layout.Controls.Add(reportTextBox, 0, 0);

            // Close button
            Button closeBtn = new Button
            {
                Text = "Close",
                Dock = DockStyle.Right,
                Width = 100,
                Height = 40
            };
            closeBtn.Click += (s, e) => this.Close();
            layout.Controls.Add(closeBtn, 0, 1);

            this.Controls.Add(layout);
        }

        private string GenerateReport()
        {
            var tables = restaurantService.GetAllTables();
            var reservations = restaurantService.GetAllReservations();

            System.Text.StringBuilder report = new System.Text.StringBuilder();
            report.AppendLine("========================================");
            report.AppendLine("       RESTAURANT STATUS REPORT");
            report.AppendLine("========================================");
            report.AppendLine($"Generated: {DateTime.Now:MM/dd/yyyy HH:mm:ss}");
            report.AppendLine();

            // Table Statistics
            report.AppendLine("TABLE STATISTICS");
            report.AppendLine("----------------------------------------");
            int availableTables = tables.Count(t => t.Status == TableStatus.Available);
            int occupiedTables = tables.Count(t => t.Status == TableStatus.Occupied);
            int reservedTables = tables.Count(t => t.Status == TableStatus.Reserved);
            int cleaningTables = tables.Count(t => t.Status == TableStatus.Cleaning);

            report.AppendLine($"Total Tables:     {tables.Count}");
            report.AppendLine($"Available:        {availableTables}");
            report.AppendLine($"Occupied:         {occupiedTables}");
            report.AppendLine($"Reserved:         {reservedTables}");
            report.AppendLine($"Cleaning:         {cleaningTables}");
            report.AppendLine();

            // Revenue
            report.AppendLine("CURRENT REVENUE");
            report.AppendLine("----------------------------------------");
            decimal totalRevenue = 0;
            foreach (var table in tables.Where(t => t.Status == TableStatus.Occupied))
            {
                decimal tableTotal = table.GetTotal();
                totalRevenue += tableTotal;
                if (tableTotal > 0)
                {
                    report.AppendLine($"Table {table.TableNumber}: ${tableTotal:F2}");
                }
            }
            report.AppendLine($"Total Current Revenue: ${totalRevenue:F2}");
            report.AppendLine();

            // Reservations
            report.AppendLine("RESERVATION STATISTICS");
            report.AppendLine("----------------------------------------");
            var todayReservations = reservations.Where(r => r.ReservationTime.Date == DateTime.Today).ToList();
            var upcomingReservations = reservations.Where(r => r.ReservationTime > DateTime.Now &&
                r.Status == ReservationStatus.Confirmed).ToList();

            report.AppendLine($"Total Reservations:       {reservations.Count}");
            report.AppendLine($"Today's Reservations:     {todayReservations.Count}");
            report.AppendLine($"Upcoming Reservations:    {upcomingReservations.Count}");
            report.AppendLine($"Confirmed:                {reservations.Count(r => r.Status == ReservationStatus.Confirmed)}");
            report.AppendLine($"Seated:                   {reservations.Count(r => r.Status == ReservationStatus.Seated)}");
            report.AppendLine($"Completed:                {reservations.Count(r => r.Status == ReservationStatus.Completed)}");
            report.AppendLine($"Cancelled:                {reservations.Count(r => r.Status == ReservationStatus.Cancelled)}");
            report.AppendLine();

            // Upcoming Reservations Details
            if (upcomingReservations.Any())
            {
                report.AppendLine("UPCOMING RESERVATIONS TODAY");
                report.AppendLine("----------------------------------------");
                foreach (var res in upcomingReservations.OrderBy(r => r.ReservationTime))
                {
                    report.AppendLine($"{res.ReservationTime:HH:mm} - Table {res.TableNumber} - " +
                        $"{res.CustomerName} (Party of {res.PartySize})");
                }
                report.AppendLine();
            }

            report.AppendLine("========================================");
            return report.ToString();
        }
    }
}