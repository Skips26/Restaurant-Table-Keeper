using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant_Table_Keeper.Services;

namespace Restaurant_Table_Keeper.Forms
{
    /// <summary>
    /// Form for viewing the restaurant menu
    /// </summary>
    public partial class MenuForm : Form
    {
        private RestaurantService restaurantService;
        private ListView menuListView;

        public MenuForm(RestaurantService service)
        {
            restaurantService = service;
            InitializeComponent();
            InitializeUI();
            LoadMenu();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Restaurant Menu";
        }

        private void InitializeUI()
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(10)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            // Header
            Label headerLabel = new Label
            {
                Text = "Menu Items",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(headerLabel, 0, 0);

            // Menu list
            menuListView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            menuListView.Columns.Add("ID", 50);
            menuListView.Columns.Add("Name", 200);
            menuListView.Columns.Add("Price", 100);
            menuListView.Columns.Add("Category", 150);
            menuListView.Columns.Add("Available", 80);
            layout.Controls.Add(menuListView, 0, 1);

            // Bottom button panel
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 5, 0, 0)
            };

            // Close button
            Button closeBtn = new Button
            {
                Text = "Close",
                Width = 100,
                Height = 40
            };
            closeBtn.Click += (s, e) => this.Close();
            buttonPanel.Controls.Add(closeBtn);

            // Reload menu button
            Button reloadBtn = new Button
            {
                Text = "Reload Menu",
                Width = 120,
                Height = 40,
                BackColor = Color.LightBlue
            };
            reloadBtn.Click += ReloadMenu_Click;
            buttonPanel.Controls.Add(reloadBtn);

            layout.Controls.Add(buttonPanel, 0, 2);

            this.Controls.Add(layout);
        }

        private void LoadMenu()
        {
            menuListView.Items.Clear();
            var menuItems = restaurantService.GetMenu();

            foreach (var item in menuItems)
            {
                ListViewItem lvi = new ListViewItem(item.Id.ToString());
                lvi.SubItems.Add(item.Name);
                lvi.SubItems.Add($"${item.Price:F2}");
                lvi.SubItems.Add(item.Category);
                lvi.SubItems.Add(item.IsAvailable ? "Yes" : "No");
                menuListView.Items.Add(lvi);
            }
        }

        private void ReloadMenu_Click(object sender, EventArgs e)
        {
            try
            {
                restaurantService.ReloadMenu();
                LoadMenu();
                MessageBox.Show("Menu reloaded successfully from menu.txt!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reloading menu: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}