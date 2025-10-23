using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant_Table_Keeper.Services;
using Restaurant_Table_Keeper.Models;

namespace Restaurant_Table_Keeper.Forms
{
    /// <summary>
    /// Main dashboard form for the Restaurant Table Keeper application
    /// </summary>
    public partial class MainForm : Form
    {
        private RestaurantService restaurantService;
        private FlowLayoutPanel tablesPanel;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        public MainForm()
        {
            restaurantService = new RestaurantService();
            InitializeComponent();
            InitializeUI();
            LoadTables();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Restaurant Table Keeper - Dashboard";
        }

        private void InitializeUI()
        {
            // Menu Bar
            MenuStrip menuStrip = new MenuStrip();
            
            // File Menu
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());
            menuStrip.Items.Add(fileMenu);

            // Tables Menu
            ToolStripMenuItem tablesMenu = new ToolStripMenuItem("Tables");
            tablesMenu.DropDownItems.Add("Refresh Tables", null, (s, e) => LoadTables());
            tablesMenu.DropDownItems.Add("Clear All Tables", null, ClearAllTables_Click);
            menuStrip.Items.Add(tablesMenu);

            // Reservations Menu
            ToolStripMenuItem reservationsMenu = new ToolStripMenuItem("Reservations");
            reservationsMenu.DropDownItems.Add("View Reservations", null, ViewReservations_Click);
            reservationsMenu.DropDownItems.Add("New Reservation", null, NewReservation_Click);
            menuStrip.Items.Add(reservationsMenu);

            // Menu Management
            ToolStripMenuItem menuManagement = new ToolStripMenuItem("Menu");
            menuManagement.DropDownItems.Add("View Menu", null, ViewMenu_Click);
            menuStrip.Items.Add(menuManagement);

            // Reports Menu
            ToolStripMenuItem reportsMenu = new ToolStripMenuItem("Reports");
            reportsMenu.DropDownItems.Add("View Reports", null, ViewReports_Click);
            menuStrip.Items.Add(reportsMenu);

            // Help Menu
            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Help");
            helpMenu.DropDownItems.Add("About", null, (s, e) => 
                MessageBox.Show("Restaurant Table Keeper v1.0\n\nA complete restaurant management system.", 
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information));
            menuStrip.Items.Add(helpMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Toolbar
            ToolStrip toolStrip = new ToolStrip();
            toolStrip.Items.Add(new ToolStripButton("Refresh", null, (s, e) => LoadTables()));
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("Reservations", null, ViewReservations_Click));
            toolStrip.Items.Add(new ToolStripButton("Menu", null, ViewMenu_Click));
            toolStrip.Items.Add(new ToolStripButton("Reports", null, ViewReports_Click));
            this.Controls.Add(toolStrip);

            // Main Panel
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                AutoScroll = true
            };

            // Title Label
            Label titleLabel = new Label
            {
                Text = "Restaurant Tables",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };
            mainPanel.Controls.Add(titleLabel);

            // Tables Panel
            tablesPanel = new FlowLayoutPanel
            {
                Location = new Point(10, 50),
                Size = new Size(1150, 550),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            mainPanel.Controls.Add(tablesPanel);

            this.Controls.Add(mainPanel);

            // Status Bar
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Ready");
            statusStrip.Items.Add(statusLabel);
            this.Controls.Add(statusStrip);
        }

        private void LoadTables()
        {
            tablesPanel.Controls.Clear();
            var tables = restaurantService.GetAllTables();

            foreach (var table in tables)
            {
                Panel tableCard = CreateTableCard(table);
                tablesPanel.Controls.Add(tableCard);
            }

            statusLabel.Text = $"Loaded {tables.Count} tables";
        }

        private Panel CreateTableCard(Table table)
        {
            Panel card = new Panel
            {
                Size = new Size(200, 150),
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Background color based on status
            switch (table.Status)
            {
                case TableStatus.Available:
                    card.BackColor = Color.LightGreen;
                    break;
                case TableStatus.Occupied:
                    card.BackColor = Color.LightCoral;
                    break;
                case TableStatus.Reserved:
                    card.BackColor = Color.LightYellow;
                    break;
            }

            // Table Number
            Label tableNumberLabel = new Label
            {
                Text = $"Table {table.TableNumber}",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            card.Controls.Add(tableNumberLabel);

            // Capacity
            Label capacityLabel = new Label
            {
                Text = $"Capacity: {table.Capacity}",
                Location = new Point(10, 40),
                AutoSize = true
            };
            card.Controls.Add(capacityLabel);

            // Status
            Label statusLabel = new Label
            {
                Text = $"Status: {table.Status}",
                Location = new Point(10, 60),
                AutoSize = true
            };
            card.Controls.Add(statusLabel);

            // Total if occupied
            if (table.Status == TableStatus.Occupied)
            {
                Label totalLabel = new Label
                {
                    Text = $"Total: ${table.GetTotal():F2}",
                    Location = new Point(10, 80),
                    AutoSize = true,
                    Font = new Font("Arial", 9, FontStyle.Bold)
                };
                card.Controls.Add(totalLabel);
            }

            // View Details Button
            Button viewButton = new Button
            {
                Text = "View Details",
                Location = new Point(10, 110),
                Width = 180,
                Height = 30
            };
            viewButton.Click += (s, e) => ViewTableDetails(table.TableNumber);
            card.Controls.Add(viewButton);

            // Make the card clickable
            card.Cursor = Cursors.Hand;
            card.Click += (s, e) => ViewTableDetails(table.TableNumber);

            return card;
        }

        private void ViewTableDetails(int tableNumber)
        {
            TableDetailsForm detailsForm = new TableDetailsForm(restaurantService, tableNumber);
            detailsForm.ShowDialog();
            LoadTables(); // Refresh after closing details
        }

        private void ViewReservations_Click(object sender, EventArgs e)
        {
            ReservationsForm reservationsForm = new ReservationsForm(restaurantService);
            reservationsForm.ShowDialog();
            LoadTables();
        }

        private void NewReservation_Click(object sender, EventArgs e)
        {
            NewReservationForm newReservationForm = new NewReservationForm(restaurantService);
            if (newReservationForm.ShowDialog() == DialogResult.OK)
            {
                LoadTables();
            }
        }

        private void ViewMenu_Click(object sender, EventArgs e)
        {
            MenuForm menuForm = new MenuForm(restaurantService);
            menuForm.ShowDialog();
        }

        private void ViewReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm(restaurantService);
            reportsForm.ShowDialog();
        }

        private void ClearAllTables_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to clear all tables? This will remove all orders.",
                "Clear All Tables",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                foreach (var table in restaurantService.GetAllTables())
                {
                    restaurantService.ClearTable(table.TableNumber);
                }
                LoadTables();
                MessageBox.Show("All tables cleared successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
