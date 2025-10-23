using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Restaurant_Table_Keeper.Models;
using Restaurant_Table_Keeper.Services;
using Restaurant_Table_Keeper.Forms;

namespace Restaurant_Table_Keeper
{
    public partial class Form1 : Form
    {
        private RestaurantService restaurantService;
        private System.Windows.Forms.Timer refreshTimer;

        public Form1()
        {
            InitializeComponent();
            restaurantService = new RestaurantService();
            InitializeUI();
            SetupTimer();
        }

        private void InitializeUI()
        {
            this.Text = "Restaurant Table Keeper";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Create main panel
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            // Left panel - Tables
            Panel leftPanel = CreateTablesPanel();
            mainLayout.Controls.Add(leftPanel, 0, 0);

            // Right panel - Controls
            Panel rightPanel = CreateControlPanel();
            mainLayout.Controls.Add(rightPanel, 1, 0);

            this.Controls.Add(mainLayout);
        }

        private Panel CreateTablesPanel()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill };

            Label titleLabel = new Label
            {
                Text = "Restaurant Tables",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(titleLabel);

            FlowLayoutPanel tablesFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(0, 45, 0, 0)
            };

            foreach (var table in restaurantService.GetAllTables())
            {
                Button tableButton = CreateTableButton(table);
                tablesFlow.Controls.Add(tableButton);
            }

            panel.Controls.Add(tablesFlow);
            return panel;
        }

        private Button CreateTableButton(Table table)
        {
            Button btn = new Button
            {
                Size = new Size(150, 120),
                Margin = new Padding(10),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            UpdateTableButton(btn, table);
            btn.Click += (s, e) => OnTableClick(table.TableNumber);

            return btn;
        }

        private void UpdateTableButton(Button btn, Table table)
        {
            btn.Text = $"Table {table.TableNumber}\n" +
                      $"Capacity: {table.Capacity}\n" +
                      $"{table.Status}\n";

            if (table.Status == TableStatus.Occupied)
            {
                btn.Text += $"${table.GetTotal():F2}";
            }

            // Set colors based on status
            switch (table.Status)
            {
                case TableStatus.Available:
                    btn.BackColor = Color.LightGreen;
                    break;
                case TableStatus.Occupied:
                    btn.BackColor = Color.LightCoral;
                    break;
                case TableStatus.Reserved:
                    btn.BackColor = Color.LightYellow;
                    break;
                case TableStatus.Cleaning:
                    btn.BackColor = Color.LightGray;
                    break;
            }
        }

        private Panel CreateControlPanel()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 6,
                ColumnCount = 1,
                Padding = new Padding(5)
            };

            for (int i = 0; i < 6; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            }

            Button btnReservations = new Button
            {
                Text = "Manage Reservations",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightBlue
            };
            btnReservations.Click += BtnReservations_Click;

            Button btnMenu = new Button
            {
                Text = "View Menu",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightBlue
            };
            btnMenu.Click += BtnMenu_Click;

            Button btnReports = new Button
            {
                Text = "Reports",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightBlue
            };
            btnReports.Click += BtnReports_Click;

            Button btnRefresh = new Button
            {
                Text = "Refresh View",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightGreen
            };
            btnRefresh.Click += (s, e) => RefreshTables();

            Label infoLabel = new Label
            {
                Text = "Click on a table to manage orders",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 9, FontStyle.Italic)
            };

            layout.Controls.Add(btnReservations, 0, 0);
            layout.Controls.Add(btnMenu, 0, 1);
            layout.Controls.Add(btnReports, 0, 2);
            layout.Controls.Add(btnRefresh, 0, 3);
            layout.Controls.Add(infoLabel, 0, 4);

            panel.Controls.Add(layout);
            return panel;
        }

        private void OnTableClick(int tableNumber)
        {
            var table = restaurantService.GetTable(tableNumber);
            if (table == null) return;

            TableDetailsForm detailsForm = new TableDetailsForm(restaurantService, tableNumber);
            detailsForm.ShowDialog();
            RefreshTables();
        }

        private void BtnReservations_Click(object sender, EventArgs e)
        {
            ReservationsForm reservationsForm = new ReservationsForm(restaurantService);
            reservationsForm.ShowDialog();
            RefreshTables();
        }

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            MenuForm menuForm = new MenuForm(restaurantService);
            menuForm.ShowDialog();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm(restaurantService);
            reportsForm.ShowDialog();
        }

        private void RefreshTables()
        {
            // Find the FlowLayoutPanel containing table buttons
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TableLayoutPanel mainLayout)
                {
                    if (mainLayout.Controls.Count > 0 && mainLayout.Controls[0] is Panel leftPanel)
                    {
                        foreach (Control panelCtrl in leftPanel.Controls)
                        {
                            if (panelCtrl is FlowLayoutPanel flowPanel)
                            {
                                int index = 0;
                                foreach (var table in restaurantService.GetAllTables())
                                {
                                    if (index < flowPanel.Controls.Count && flowPanel.Controls[index] is Button btn)
                                    {
                                        UpdateTableButton(btn, table);
                                    }
                                    index++;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void SetupTimer()
        {
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 30000; // Refresh every 30 seconds
            refreshTimer.Tick += (s, e) => RefreshTables();
            refreshTimer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            refreshTimer?.Stop();
            refreshTimer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}