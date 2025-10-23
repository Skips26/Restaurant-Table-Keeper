using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant_Table_Keeper.Services;

namespace Restaurant_Table_Keeper.Forms
{
    /// <summary>
    /// Form for creating a new reservation
    /// </summary>
    public partial class NewReservationForm : Form
    {
        private RestaurantService restaurantService;
        private TextBox nameTextBox;
        private TextBox phoneTextBox;
        private DateTimePicker datePicker;
        private DateTimePicker timePicker;
        private NumericUpDown partySizeUpDown;
        private NumericUpDown tableNumberUpDown;
        private TextBox notesTextBox;

        public NewReservationForm(RestaurantService service)
        {
            restaurantService = service;
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "New Reservation";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void InitializeUI()
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 8,
                Padding = new Padding(20)
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // Customer Name
            layout.Controls.Add(new Label
            {
                Text = "Customer Name:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            }, 0, 0);
            nameTextBox = new TextBox { Dock = DockStyle.Fill };
            layout.Controls.Add(nameTextBox, 1, 0);

            // Phone Number
            layout.Controls.Add(new Label
            {
                Text = "Phone Number:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            }, 0, 1);
            phoneTextBox = new TextBox { Dock = DockStyle.Fill };
            layout.Controls.Add(phoneTextBox, 1, 1);

            // Date
            layout.Controls.Add(new Label
            {
                Text = "Date:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            }, 0, 2);
            datePicker = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
            layout.Controls.Add(datePicker, 1, 2);

            // Time
            layout.Controls.Add(new Label
            {
                Text = "Time:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            }, 0, 3);
            timePicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            layout.Controls.Add(timePicker, 1, 3);

            // Party Size
            layout.Controls.Add(new Label
            {
                Text = "Party Size:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            }, 0, 4);
            partySizeUpDown = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 20, Value = 2 };
            layout.Controls.Add(partySizeUpDown, 1, 4);

            // Table Number
            layout.Controls.Add(new Label
            {
                Text = "Table Number:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            }, 0, 5);
            tableNumberUpDown = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 50, Value = 1 };
            layout.Controls.Add(tableNumberUpDown, 1, 5);

            // Notes
            layout.Controls.Add(new Label
            {
                Text = "Notes:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopRight
            }, 0, 6);
            notesTextBox = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 60 };
            layout.Controls.Add(notesTextBox, 1, 6);

            // Buttons
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };

            Button cancelButton = new Button { Text = "Cancel", Width = 80, Height = 30 };
            cancelButton.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            Button saveButton = new Button
            {
                Text = "Save",
                Width = 80,
                Height = 30,
                BackColor = Color.LightGreen
            };
            saveButton.Click += SaveButton_Click;

            buttonPanel.Controls.Add(cancelButton);
            buttonPanel.Controls.Add(saveButton);

            layout.Controls.Add(buttonPanel, 1, 7);

            this.Controls.Add(layout);
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Please enter customer name!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(phoneTextBox.Text))
            {
                MessageBox.Show("Please enter phone number!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Combine date and time
            DateTime reservationDateTime = datePicker.Value.Date + timePicker.Value.TimeOfDay;

            // Create reservation
            var reservation = restaurantService.AddReservation(
                nameTextBox.Text.Trim(),
                phoneTextBox.Text.Trim(),
                reservationDateTime,
                (int)partySizeUpDown.Value,
                (int)tableNumberUpDown.Value
            );

            reservation.Notes = notesTextBox.Text.Trim();

            MessageBox.Show("Reservation created successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}