using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant_Table_Keeper.Models;
using Restaurant_Table_Keeper.Services;

namespace Restaurant_Table_Keeper.Forms
{
    /// <summary>
    /// Form for managing table reservations
    /// </summary>
    public partial class ReservationsForm : Form
    {
        private RestaurantService restaurantService;
        private ListView reservationsListView;
        private DateTimePicker datePicker;

        public ReservationsForm(RestaurantService service)
        {
            restaurantService = service;
            InitializeComponent();
            InitializeUI();
            LoadReservations();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Manage Reservations";
            this.FormBorderStyle = FormBorderStyle.Sizable;
        }

        private void InitializeUI()
        {
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(10)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

            // Top panel with date picker
            Panel topPanel = CreateTopPanel();
            mainLayout.Controls.Add(topPanel, 0, 0);

            // Reservations list
            reservationsListView = CreateReservationsListView();
            mainLayout.Controls.Add(reservationsListView, 0, 1);

            // Bottom panel with buttons
            Panel bottomPanel = CreateBottomPanel();
            mainLayout.Controls.Add(bottomPanel, 0, 2);

            this.Controls.Add(mainLayout);
        }

        private Panel CreateTopPanel()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill };

            Label label = new Label
            {
                Text = "View reservations for:",
                Location = new Point(10, 20),
                AutoSize = true
            };

            datePicker = new DateTimePicker
            {
                Location = new Point(180, 17),
                Width = 200,
                Format = DateTimePickerFormat.Short
            };
            datePicker.ValueChanged += DatePicker_ValueChanged;

            Button todayBtn = new Button
            {
                Text = "Today",
                Location = new Point(400, 15),
                Width = 80
            };
            todayBtn.Click += (s, e) => { datePicker.Value = DateTime.Today; };

            Button allBtn = new Button
            {
                Text = "All",
                Location = new Point(490, 15),
                Width = 80
            };
            allBtn.Click += (s, e) => LoadReservations();

            panel.Controls.AddRange(new Control[] { label, datePicker, todayBtn, allBtn });
            return panel;
        }

        private ListView CreateReservationsListView()
        {
            ListView listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };

            listView.Columns.Add("ID", 50);
            listView.Columns.Add("Customer Name", 150);
            listView.Columns.Add("Phone", 120);
            listView.Columns.Add("Date & Time", 150);
            listView.Columns.Add("Party Size", 80);
            listView.Columns.Add("Table", 60);
            listView.Columns.Add("Status", 100);
            listView.Columns.Add("Notes", 150);

            return listView;
        }

        private Panel CreateBottomPanel()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill };

            FlowLayoutPanel flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(5)
            };

            Button newBtn = new Button
            {
                Text = "New Reservation",
                Size = new Size(140, 40),
                BackColor = Color.LightGreen
            };
            newBtn.Click += NewBtn_Click;

            Button seatBtn = new Button
            {
                Text = "Seat Reservation",
                Size = new Size(140, 40),
                BackColor = Color.LightBlue
            };
            seatBtn.Click += SeatBtn_Click;

            Button cancelBtn = new Button
            {
                Text = "Cancel Reservation",
                Size = new Size(140, 40),
                BackColor = Color.LightCoral
            };
            cancelBtn.Click += CancelBtn_Click;

            Button refreshBtn = new Button
            {
                Text = "Refresh",
                Size = new Size(100, 40)
            };
            refreshBtn.Click += (s, e) => LoadReservations();

            Button closeBtn = new Button
            {
                Text = "Close",
                Size = new Size(100, 40)
            };
            closeBtn.Click += (s, e) => this.Close();

            flowPanel.Controls.AddRange(new Control[] { newBtn, seatBtn, cancelBtn, refreshBtn, closeBtn });
            panel.Controls.Add(flowPanel);

            return panel;
        }

        private void LoadReservations()
        {
            reservationsListView.Items.Clear();
            var reservations = restaurantService.GetAllReservations();

            foreach (var res in reservations)
            {
                AddReservationToList(res);
            }
        }

        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            reservationsListView.Items.Clear();
            var reservations = restaurantService.GetReservationsForDate(datePicker.Value);

            foreach (var res in reservations)
            {
                AddReservationToList(res);
            }
        }

        private void AddReservationToList(Reservation res)
        {
            ListViewItem lvi = new ListViewItem(res.ReservationId.ToString());
            lvi.SubItems.Add(res.CustomerName);
            lvi.SubItems.Add(res.PhoneNumber);
            lvi.SubItems.Add(res.ReservationTime.ToString("MM/dd/yyyy HH:mm"));
            lvi.SubItems.Add(res.PartySize.ToString());
            lvi.SubItems.Add(res.TableNumber.ToString());
            lvi.SubItems.Add(res.Status.ToString());
            lvi.SubItems.Add(res.Notes ?? "");
            lvi.Tag = res;

            // Color code by status
            if (res.Status == ReservationStatus.Cancelled || res.Status == ReservationStatus.NoShow)
            {
                lvi.BackColor = Color.LightGray;
            }
            else if (res.Status == ReservationStatus.Seated)
            {
                lvi.BackColor = Color.LightBlue;
            }
            else if (res.Status == ReservationStatus.Completed)
            {
                lvi.BackColor = Color.LightGreen;
            }

            reservationsListView.Items.Add(lvi);
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            NewReservationForm newResForm = new NewReservationForm(restaurantService);
            if (newResForm.ShowDialog() == DialogResult.OK)
            {
                LoadReservations();
            }
        }

        private void SeatBtn_Click(object sender, EventArgs e)
        {
            if (reservationsListView.SelectedItems.Count > 0)
            {
                var reservation = reservationsListView.SelectedItems[0].Tag as Reservation;
                if (reservation != null)
                {
                    if (restaurantService.SeatReservation(reservation.ReservationId))
                    {
                        MessageBox.Show("Reservation seated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadReservations();
                    }
                    else
                    {
                        MessageBox.Show("Cannot seat this reservation!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a reservation!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            if (reservationsListView.SelectedItems.Count > 0)
            {
                var result = MessageBox.Show("Are you sure you want to cancel this reservation?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var reservation = reservationsListView.SelectedItems[0].Tag as Reservation;
                    if (reservation != null)
                    {
                        restaurantService.CancelReservation(reservation.ReservationId);
                        LoadReservations();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a reservation!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}