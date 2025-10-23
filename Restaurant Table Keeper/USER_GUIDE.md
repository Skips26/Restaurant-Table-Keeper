# Restaurant Table Keeper - User Guide

## Table of Contents
1. [Getting Started](#getting-started)
2. [Main Dashboard](#main-dashboard)
3. [Table Management](#table-management)
4. [Order Management](#order-management)
5. [Reservations](#reservations)
6. [Menu Management](#menu-management)
7. [Reports](#reports)
8. [Tips and Best Practices](#tips-and-best-practices)

## Getting Started

### Launching the Application
1. Double-click the application executable or run from Visual Studio
2. The main dashboard will appear showing all restaurant tables

### Understanding Table Status Colors
- **Green**: Table is available for seating
- **Red**: Table is currently occupied with customers
- **Yellow**: Table has a reservation

## Main Dashboard

The main dashboard provides a bird's-eye view of all restaurant operations.

### Menu Bar Options

#### File Menu
- **Exit**: Close the application

#### Tables Menu
- **Refresh Tables**: Update table status display
- **Clear All Tables**: Reset all tables (confirmation required)

#### Reservations Menu
- **View Reservations**: Open reservations management
- **New Reservation**: Create a new reservation

#### Menu
- **View Menu**: Browse all menu items

#### Reports Menu
- **View Reports**: Access analytics and reports

#### Help Menu
- **About**: Application information

### Toolbar Quick Actions
- **Refresh**: Update table display
- **Reservations**: Quick access to reservations
- **Menu**: Quick access to menu
- **Reports**: Quick access to reports

## Table Management

### Viewing Table Details
1. Click on any table card in the dashboard
2. Table details window opens showing:
   - Table number and capacity
   - Current status
   - Occupied time (if applicable)
   - Current order items and total

### Occupying a Table
1. Click on an **available** (green) table
2. Click the **"Occupy Table"** button
3. Table status changes to **Occupied** (red)
4. You can now start adding orders

### Clearing a Table
1. Open an occupied table's details
2. Review the final order and total
3. Click **"Clear Table"** button
4. Confirm the action
5. Table returns to **Available** status

## Order Management

### Adding Items to an Order

1. **Open Table Details**
   - Click on an occupied table

2. **Browse Menu**
   - Menu items are displayed by category
   - Categories: Appetizers, Main Course, Desserts, Beverages

3. **Select Item**
   - Click on desired menu item in the list
   - Item details appear in the right panel

4. **Set Quantity**
   - Use the numeric up/down control
   - Range: 1-20 items

5. **Add Special Notes** (Optional)
   - Enter any special requests or modifications
   - Examples: "No onions", "Extra cheese", "Allergy: nuts"

6. **Add to Order**
   - Click **"Add to Order"** button
   - Item appears in the order list

### Removing Items from an Order

1. Open the table with the order
2. Select the item in the order list
3. Click **"Remove Selected"** button
4. Item is removed and total is recalculated

### Viewing Order Details

Each order item shows:
- Item name
- Quantity
- Unit price
- Subtotal (quantity × price)
- Special notes (if any)

**Order total** is automatically calculated and displayed at the bottom.

## Reservations

### Creating a New Reservation

1. **Open Reservation Form**
   - Menu: Reservations ? New Reservation
   - Or click **Reservations** in toolbar

2. **Enter Customer Information**
   - **Customer Name**: Full name (required)
   - **Phone Number**: Contact number (required)

3. **Set Date and Time**
   - **Date**: Select reservation date
   - **Time**: Select reservation time

4. **Party Details**
   - **Party Size**: Number of guests (1-20)
   - **Table Number**: Assigned table (1-50)

5. **Add Notes** (Optional)
   - Special occasions (birthday, anniversary)
   - Dietary restrictions
   - Seating preferences

6. **Save Reservation**
   - Click **"Save"** button
   - Confirmation message appears

### Managing Reservations

1. **View All Reservations**
   - Go to: Reservations ? View Reservations

2. **Filter Reservations**
   - Use date picker to filter by date
   - Click **"Filter"** button

3. **Seat a Reservation**
   - Select reservation in the list
   - Click **"Seat Reservation"** button
   - Table status changes to Occupied

4. **Cancel a Reservation**
   - Select reservation in the list
   - Click **"Cancel Reservation"** button
   - Confirm the cancellation

5. **Refresh List**
   - Click **"Refresh"** to update the display

### Reservation Status Indicators
- **Pending**: Waiting for guest arrival
- **Seated**: Guests have arrived and been seated
- **Cancelled**: Reservation has been cancelled

## Menu Management

### Browsing the Menu

1. **Open Menu Form**
   - Menu: Menu ? View Menu
   - Or click **Menu** in toolbar

2. **Filter by Category**
   - Click **"All Categories"** dropdown
   - Select a specific category
   - Click **"Filter"** button

3. **View Item Details**
   - Select any item in the list
   - Details appear in the right panel:
     - Name
     - Price
     - Category
     - Description
     - Availability status

### Menu Categories

- **Appetizers**: Starters and small plates
- **Main Course**: Primary dishes
- **Desserts**: Sweet treats
- **Beverages**: Drinks and refreshments

## Reports

### Accessing Reports

1. Go to: Reports ? View Reports
2. Select report type from dropdown
3. Click **"Generate Report"**

### Available Reports

#### 1. Daily Revenue Report
Shows total revenue for the current day:
- Number of orders processed
- Total revenue amount
- Average order value

#### 2. Table Utilization Report
Displays table usage statistics:
- Number of occupied tables
- Number of available tables
- Number of reserved tables
- Utilization percentage

#### 3. Popular Items Report
Lists top menu items by quantity sold:
- Item name
- Times ordered
- Total revenue from item
- Sorted by popularity

#### 4. Reservations Summary
Overview of reservation status:
- Total reservations
- Pending reservations
- Seated reservations
- Cancelled reservations

### Exporting Reports

1. Generate desired report
2. Click **"Export to CSV"** button
3. Choose save location
4. Open in Excel or other spreadsheet software

## Tips and Best Practices

### For Efficient Table Management

1. **Regular Refresh**
   - Refresh table display frequently during busy hours
   - Use keyboard shortcut or toolbar button

2. **Clear Tables Promptly**
   - Clear tables immediately after guests leave
   - Keeps availability accurate

3. **Check Reservations**
   - Review reservations at start of shift
   - Check upcoming reservations throughout service

### For Accurate Orders

1. **Verify Items Before Adding**
   - Double-check item selection
   - Confirm quantity

2. **Use Notes Effectively**
   - Add all special requests
   - Note dietary restrictions clearly
   - Include cooking preferences

3. **Review Before Clearing**
   - Verify order total with customer
   - Check all items are accounted for

### For Reservation Management

1. **Confirm Reservations**
   - Call customers to confirm large parties
   - Note confirmation in reservation notes

2. **Buffer Time**
   - Leave buffer between reservations
   - Account for table turnover time

3. **Update Status Promptly**
   - Seat reservations when guests arrive
   - Cancel no-shows after grace period

### For Reporting

1. **Daily Reports**
   - Generate daily revenue report at end of shift
   - Compare with previous days

2. **Weekly Analysis**
   - Review popular items weekly
   - Adjust inventory accordingly

3. **Export Regularly**
   - Export reports for record-keeping
   - Share with management

## Keyboard Shortcuts

- **F5**: Refresh (when available)
- **Ctrl+R**: Open Reservations
- **Ctrl+M**: Open Menu
- **Alt+F4**: Exit Application

## Troubleshooting

### Table Won't Occupy
- Ensure table is in Available status
- Check if table has a pending reservation

### Can't Add Items to Order
- Verify table is in Occupied status
- Ensure menu item is available

### Reservation Not Saving
- Check all required fields are filled
- Verify phone number and customer name

### Report Not Generating
- Ensure there is data for the selected date
- Try refreshing and generating again

## Support

For technical issues or questions:
1. Check this user guide first
2. Review the README.md file
3. Contact system administrator

---

**Happy Table Management!** ???
