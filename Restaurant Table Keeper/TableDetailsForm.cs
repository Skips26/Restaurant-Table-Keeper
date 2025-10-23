using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant_Table_Keeper.Models;
using Restaurant_Table_Keeper.Services;

namespace Restaurant_Table_Keeper.Forms
{
    /// <summary>
    /// Form for managing individual table details and orders
    /// </summary>
    public partial class TableDetailsForm : Form
    {
        private RestaurantService restaurantService;
        private int tableNumber;
        private ListView orderListView;
        private Label totalLabel;
        private ComboBox categoryCombo;
        private ComboBox itemCombo;
        private NumericUpDown quantityUpDown;

        public TableDetailsForm(RestaurantService service, int tableNum)
        {
            restaurantService = service;
            tableNumber = tableNum;
            InitializeComponent();
            InitializeUI();
            LoadTableData();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = $"Table {tableNumber} - Details";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void InitializeUI()
        {
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                Padding = new Padding(10)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            // Header
            Panel headerPanel = CreateHeaderPanel();
            mainLayout.Controls.Add(headerPanel, 0, 0);

            // Order list
            orderListView = CreateOrderListView();
            mainLayout.Controls.Add(orderListView, 0, 1);

            // Add item panel
            Panel addItemPanel = CreateAddItemPanel();
            mainLayout.Controls.Add(addItemPanel, 0, 2);

            // Footer with total and buttons
            Panel footerPanel = CreateFooterPanel();
            mainLayout.Controls.Add(footerPanel, 0, 3);

            this.Controls.Add(mainLayout);
        }

        private Panel CreateHeaderPanel()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill };

            var table = restaurantService.GetTable(tableNumber);
            Label headerLabel = new Label
            {
                Text = $"Table {tableNumber} - {table.Status} - Capacity: {table.Capacity}",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(headerLabel);

            return panel;
        }

        private ListView CreateOrderListView()
        {
            ListView listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };

            listView.Columns.Add("Item", 200);
            listView.Columns.Add("Price", 100);
            listView.Columns.Add("Qty", 60);
            listView.Columns.Add("Subtotal", 100);
            listView.Columns.Add("Time", 150);
            listView.Columns.Add("Notes", 150);

            return listView;
        }

        private Panel CreateAddItemPanel()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill };

            GroupBox groupBox = new GroupBox
            {
                Text = "Add Item",
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

            // Labels
            layout.Controls.Add(new Label { Text = "Category:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            layout.Controls.Add(new Label { Text = "Item:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 1, 0);
            layout.Controls.Add(new Label { Text = "Quantity:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 2, 0);

            // Category combo
            categoryCombo = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            categoryCombo.Items.AddRange(restaurantService.GetCategories().ToArray());
            if (categoryCombo.Items.Count > 0) categoryCombo.SelectedIndex = 0;
            categoryCombo.SelectedIndexChanged += CategoryCombo_SelectedIndexChanged;
            layout.Controls.Add(categoryCombo, 0, 1);

            // Item combo
            itemCombo = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            layout.Controls.Add(itemCombo, 1, 1);

            // Quantity
            quantityUpDown = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = 50,
                Value = 1
            };
            layout.Controls.Add(quantityUpDown, 2, 1);

            // Add button
            Button addButton = new Button
            {
                Text = "Add Item",
                Dock = DockStyle.Fill,
                BackColor = Color.LightGreen
            };
            addButton.Click += AddButton_Click;
            layout.Controls.Add(addButton, 3, 1);

            groupBox.Controls.Add(layout);
            panel.Controls.Add(groupBox);

            return panel;
        }

        private Panel CreateFooterPanel()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1
            };

            totalLabel = new Label
            {
                Text = "Total: $0.00",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(totalLabel, 0, 0);

            Button occupyBtn = new Button
            {
                Text = "Occupy Table",
                Dock = DockStyle.Fill,
                BackColor = Color.LightBlue
            };
            occupyBtn.Click += OccupyBtn_Click;
            layout.Controls.Add(occupyBtn, 1, 0);

            Button removeBtn = new Button
            {
                Text = "Remove Item",
                Dock = DockStyle.Fill,
                BackColor = Color.LightCoral
            };
            removeBtn.Click += RemoveBtn_Click;
            layout.Controls.Add(removeBtn, 2, 0);

            Button clearBtn = new Button
            {
                Text = "Clear Table",
                Dock = DockStyle.Fill,
                BackColor = Color.Orange
            };
            clearBtn.Click += ClearBtn_Click;
            layout.Controls.Add(clearBtn, 3, 0);

            Button closeBtn = new Button
            {
                Text = "Close",
                Dock = DockStyle.Fill
            };
            closeBtn.Click += (s, e) => this.Close();
            layout.Controls.Add(closeBtn, 4, 0);

            panel.Controls.Add(layout);
            return panel;
        }

        private void LoadTableData()
        {
            var table = restaurantService.GetTable(tableNumber);
            if (table == null) return;

            orderListView.Items.Clear();
            foreach (var item in table.CurrentOrder)
            {
                ListViewItem lvi = new ListViewItem(item.Name);
                lvi.SubItems.Add($"${item.Price:F2}");
                lvi.SubItems.Add(item.Quantity.ToString());
                lvi.SubItems.Add($"${item.GetSubtotal():F2}");
                lvi.SubItems.Add(item.OrderedAt.ToString("HH:mm:ss"));
                lvi.SubItems.Add(item.Notes);
                orderListView.Items.Add(lvi);
            }

            totalLabel.Text = $"Total: ${table.GetTotal():F2}";

            if (categoryCombo.Items.Count > 0 && categoryCombo.SelectedIndex >= 0)
            {
                CategoryCombo_SelectedIndexChanged(null, null);
            }
        }

        private void CategoryCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (categoryCombo.SelectedItem == null) return;

            string category = categoryCombo.SelectedItem.ToString();
            itemCombo.Items.Clear();

            var items = restaurantService.GetMenuByCategory(category);
            foreach (var item in items)
            {
                itemCombo.Items.Add(item);
            }
            itemCombo.DisplayMember = "Name";
            if (itemCombo.Items.Count > 0) itemCombo.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var table = restaurantService.GetTable(tableNumber);

            if (table.Status != TableStatus.Occupied)
            {
                MessageBox.Show("Please occupy the table first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Restaurant_Table_Keeper.Models.MenuItem menuItem = itemCombo.SelectedItem as Restaurant_Table_Keeper.Models.MenuItem;
            if (menuItem != null)
            {
                restaurantService.AddItemToTable(tableNumber, menuItem, (int)quantityUpDown.Value);
                LoadTableData();
            }
        }

        private void OccupyBtn_Click(object sender, EventArgs e)
        {
            if (restaurantService.OccupyTable(tableNumber))
            {
                MessageBox.Show("Table occupied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTableData();
            }
            else
            {
                MessageBox.Show("Cannot occupy this table!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            if (orderListView.SelectedIndices.Count > 0)
            {
                int index = orderListView.SelectedIndices[0];
                restaurantService.RemoveItemFromTable(tableNumber, index);
                LoadTableData();
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to clear this table?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                restaurantService.ClearTable(tableNumber);
                LoadTableData();
                MessageBox.Show("Table cleared successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}