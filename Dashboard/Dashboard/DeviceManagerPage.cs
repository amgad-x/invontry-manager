
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.IO;
using Microsoft.Extensions.Configuration;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.Types;
using MySql.Data.MySqlClient;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.Kernel.Sketches;
using SkiaSharp;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.SkiaSharpView.VisualElements;
using LiveChartsCore.SkiaSharpView.SKCharts;



namespace Dashboard
{
    public partial class DeviceManagerPage : UserControl
    {
        private BindingSource bindingSource = new BindingSource();      // BindingSource field for data binding

        private Dictionary<int, string> categories = new Dictionary<int, string>(); // Dictionary to store device categories

        public DataGridView DevicesDataGridView => dataGridView1;  // Property to access the DataGridView
        public List<decimal> GetDevicesData()                   // Access the DataSource of dataGridView1 Gemini.Ai.supported
        {
            return (dataGridView1.DataSource as BindingSource)?.List.Cast<decimal>().ToList() ?? new List<decimal>();   // Cast DataSource to BindingSource, then to List<decimal>, or return empty list if null
        }


        public DeviceManagerPage()
        {
            {
                InitializeComponent();                  // Initialize components
                this.Load += DeviceManagerPage_Load;   // Event handler for form load
                UpdatePieChart();                     // Initialize the pie chart when the form loads
                InitializePieChart();                // Initialize the pie chart series
                LoadCategories();                   // Load device categories

            }
        }

        // Initialize the pie chart with empty data
        private void InitializePieChart()       
        {
            pieChart.Series = new ISeries[]   // Set up pie chart series with initial empty values
            {
                new PieSeries<double> { Values = new List<double> { 0 }, Name = "Desktop" },
                new PieSeries<double> { Values = new List<double> { 0 }, Name = "Laptop" },
                new PieSeries<double> { Values = new List<double> { 0 }, Name = "Monitor" },
                new PieSeries<double> { Values = new List<double> { 0 }, Name = "Tablet" },
                new PieSeries<double> { Values = new List<double> { 0 }, Name = "USB Stick" }
            };
        
        }

        // Event handler for Add Button
        private void buttonaAdd_Click(object sender, EventArgs e)
        {
            AddDataToDataGridView();
            UpdatePieChart();
            pieChart.Refresh();
        }

        // Event handler for DataGridView cell click
        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {
            LoadDataToDataGridView();
        }


        // Database connection string
        string connectionString = "server=127.0.0.1;user=root;database=inventorymanagerdb;port=3306;password=87654321;";

        // load data into DataGridView
        private void LoadDataToDataGridView()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))             // Create a new MySqlConnection
                {
                    connection.Open();                                                               // Open the connection
                    string query = @" SELECT si.id, si.barcode, si.scan_date, dc.category_name, si.price FROM scanned_items si JOIN device_categories dc ON si.category_id = dc.id";    // SQL query to select data
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))     // Create MySqlDataAdapter
                    {
                        DataTable dataTable = new DataTable();      // Create DataTable and fill it with data
                        adapter.Fill(dataTable); 
                        dataGridView1.DataSource = dataTable;      // Set DataGridView DataSource
                    }
                }
            }

            catch (MySqlException ex)
            {
                MessageBox.Show("MySQL Error: " + ex.Message);     // Show error message for MySQL errors
            }

            catch (Exception ex)
            {
                MessageBox.Show("General Error: " + ex.Message);    // Show error message for general errors
            }
        }

        // Add new data to DataGridView
        private void AddDataToDataGridView()
        {
            if (!ValidateBarcodeInput()) { return; }                        // Validate barcode input
            if (!ValidatePriceInput()) { return; }                         // Validate price input
            bool idEntered = !string.IsNullOrWhiteSpace(textBox30.Text);  // Check if ID is entered
            if (idEntered)                                               // Show message if ID is entered (as it's auto-generated)
            {
                MessageBox.Show("ID is automatically generated. The entered ID will be ignored.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox30.Clear(); // Clear the ID textbox
            }

            using (MySqlConnection connection = new MySqlConnection(connectionString))  // Create MySqlConnection
            {
                try
                {
                    connection.Open();  // Open the connection
                    string query = @"INSERT INTO scanned_items (barcode, scan_date, category_id, price) VALUES (@barcode, @scan_date, @category_id, @price);SELECT LAST_INSERT_ID();";  // SQL query to insert data and get last insert ID
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))   // Create MySqlCommand
                    {
                        cmd.Parameters.AddWithValue("@barcode", textBox28.Text);    // Add parameters to the command
                        cmd.Parameters.AddWithValue("@scan_date", DateTime.Now);
                        if (comboBoxCategory.SelectedItem != null)                 // Check if category is selected
                        {
                            DataRowView selectedRow = comboBoxCategory.SelectedItem as DataRowView;    // Get selected category ID
                            int categoryId = Convert.ToInt32(selectedRow["id"]);                      // Get category ID
                            cmd.Parameters.AddWithValue("@category_id", categoryId);                 // Add category ID parameter
                        }
                        else
                        {
                            MessageBox.Show("Please select a category."); return;                           // If no category selected
                        }
                        decimal price; if (Decimal.TryParse(textBox26.Text.Replace(',', '.'), out price)) // Try to parse price
                        {
                            cmd.Parameters.AddWithValue("@price", price);                               // Add price parameter
                        }
                        else
                        {
                            MessageBox.Show("Invalid price format. Please enter a valid number.");   // If price parsing fails
                            return;
                        }
                        int newItemId = Convert.ToInt32(cmd.ExecuteScalar());   // Execute the command and get the new item ID
                        // Fetch the newly inserted row with category name
                        string selectQuery = @" SELECT si.id, si.barcode, si.scan_date, dc.category_name, si.price FROM scanned_items si JOIN device_categories dc ON si.category_id = dc.id                   
                        WHERE si.id = @id"; using (MySqlCommand selectCmd = new MySqlCommand(selectQuery, connection)) // SQL query to select the newly inserted row
                        {
                            selectCmd.Parameters.AddWithValue("@id", newItemId);         // Add parameter for the new item ID
                            using (MySqlDataReader reader = selectCmd.ExecuteReader())  // Execute the select command
                            {
                                if (reader.Read())                                    // If a row is returned
                                {
                                    DataTable dt = (DataTable)dataGridView1.DataSource;     // Get the DataTable from the DataGridView
                                    DataRow newRow = dt.NewRow();                           // Create a new row
                                    newRow["id"] = reader["id"];                            // Set ID
                                    newRow["barcode"] = reader["barcode"];                  // Set barcode
                                    newRow["scan_date"] = reader["scan_date"];              // Set scan date
                                    newRow["category_name"] = reader["category_name"];      // Set category name
                                    newRow["price"] = reader["price"];                      // Set price
                                    dt.Rows.Add(newRow);                                    // Add the new row to the DataTable
                                }
                            }
                        }
                    }

                    // Clear the form fields after successful addition
                    textBox28.Clear();                        // Clear barcode textbox
                    textBox26.Clear();                       // Clear price textbox
                    comboBoxCategory.SelectedIndex = -1;    // Reset category selection
                    UpdatePieChart();                      // Update pie chart
                    pieChart.Refresh();                   // Refresh pie chart
                }
                catch (MySqlException ex)           // Catch MySQL specific exceptions
                {
                    MessageBox.Show($"MySQL Error: {ex.Message}\nError Code: {ex.Number}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);    // Show error message for MySQL errors
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);        // Show error message for general errors
                }

            }
        }
           
        //loading Data in DevicemanagerPage 
        private void DeviceManagerPage_Load(object sender, EventArgs e)
        {
            {
                try
                {
                    var builder = new ConfigurationBuilder()            // Set up configuration builder
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                    IConfiguration config = builder.Build();
                    connectionString = config.GetConnectionString("inventorymanagerdb") // Get connection string from configuration
                    ?? throw new InvalidOperationException("Connection string 'inventorymanagerdb' not found.");
                }
                catch (Exception ex)                        // Catch any exceptions during configuration loading
                {
                    MessageBox.Show("Error loading categories: " + ex.Message);
                }

                LoadCategories();
                LoadDataToDataGridView();
                InitializePieChart();
                UpdatePieChart();
            }
        }

        //  load device categories
        private void LoadCategories()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))      // Create MySqlConnection
            {
                try
                {
                    connection.Open();                                                        
                    // Open the connection
                    string query = "SELECT id, category_name FROM device_categories";         // SQL query to select categories
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))           // Create MySqlCommand
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())               // Execute the command and get reader                        
                        {
                            if (reader.HasRows)                                          // If rows are returned
                            {
                                DataTable table = new DataTable();                     // Create DataTable
                                table.Load(reader);                                   // Load data into DataTable
                                comboBoxCategory.DataSource = table;                 // Set ComboBox DataSource
                                comboBoxCategory.DisplayMember = "category_name";   // Set DisplayMember
                                comboBoxCategory.ValueMember = "id";               // Set ValueMember
                            }
                            else
                            {
                                MessageBox.Show("No categories found in the database.");        // If no rows returned
                            }
                        }

                    }
                }
                catch (Exception ex) 
                {
                    MessageBox.Show($"Error loading categories: {ex.Message}");     // Catch and show any exceptions            }
                }  
            }
        }

        // Event handler for DataGridView cell click..Copilot.Ai.supported
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)                                                                 // Check if a valid row is clicked
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];                          // Get the clicked row
                textBox30.Text = row.Cells["id"].Value.ToString();                            // Set ID textbox
                textBox28.Text = row.Cells["barcode"].Value.ToString();                      // Set barcode textbox
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["scan_date"].Value);   // Set date picker value
                comboBoxCategory.Text = row.Cells["category_name"].Value.ToString();       // Set category combobox
                textBox26.Text = row.Cells["price"].Value.ToString();                     // Set price textbox
            }
        }

        // Event handler for Edit button
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateBarcodeInput()) { return; }        // Validate barcode input
            if (!ValidateIDInput()) { return; }            // Validate ID input
            if (!ValidatePriceInput()) { return; }        // Validate price input

            if (string.IsNullOrEmpty(textBox30.Text))   // Check if an ID is selected
            {
                MessageBox.Show("Please select a row to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Show warning message if no ID selected
                return;                                                                                                      
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))  // Create MySqlConnection
                {
                    connection.Open();   // Open the connection
                    string query = @"
                UPDATE scanned_items 
                SET barcode = @barcode, scan_date = @scan_date, category_id = @category_id, price = @price 
                WHERE id = @id";                                                                 // SQL query to update the record

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))             // Create MySqlCommand
                    {
                        cmd.Parameters.AddWithValue("@id", textBox30.Text);                  // Add ID parameter
                        cmd.Parameters.AddWithValue("@barcode", textBox28.Text);            // Add barcode parameter
                        cmd.Parameters.AddWithValue("@scan_date", dateTimePicker1.Value);  // Add scan date parameter

                        if (decimal.TryParse(textBox26.Text.Replace(',', '.'), out decimal price))  // Try to parse price
                        {
                            cmd.Parameters.AddWithValue("@price", price);                          // Add price parameter
                        }
                        else
                        {
                            MessageBox.Show("Invalid price format. Please enter a valid number.");  // If price parsing fails
                            return;
                        }

                        if (comboBoxCategory.SelectedItem != null)                                     // If category is selected
                        {
                            DataRowView selectedRow = comboBoxCategory.SelectedItem as DataRowView;  // Get selected row
                            if (selectedRow != null && selectedRow["id"] != null)                   // If row and ID are not null
                            {
                                int categoryId = Convert.ToInt32(selectedRow["id"]);              // Get category ID
                                cmd.Parameters.AddWithValue("@category_id", categoryId);         // Add category ID parameter                            }
                            }
                            else
                            {
                                MessageBox.Show("Invalid category selection.");              // If selection is invalid
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Please select a category.");                // If no category selected
                            return;
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();                   // Execute the command and get number of affected rows

                        if (rowsAffected > 0)                                     // If rows were affected (update successful)
                        {
                            // Update was successful, now update the DataGridView
                            DataGridViewRow[] rows = dataGridView1.Rows       // Find the updated row in the DataGridView
                                .Cast<DataGridViewRow>()
                                .Where(r => r.Cells["id"].Value?.ToString() == textBox30.Text)
                                .ToArray();

                            if (rows.Length > 0)                                                 // If the row is found
                            {
                                DataGridViewRow row = rows[0];                                 // Get the first (and should be only) matching row
                                row.Cells["barcode"].Value = textBox28.Text;                  // Update barcode in DataGridView
                                row.Cells["scan_date"].Value = dateTimePicker1.Value;        // Update scan date in DataGridView
                                row.Cells["category_name"].Value = comboBoxCategory.Text;   // Update category name in DataGridView
                                row.Cells["price"].Value = price;                          // Update price in DataGridView

                                MessageBox.Show("Record updated successfully.", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information);      // Show success message
                            }
                            else
                            {
                                MessageBox.Show("Updated record not found in the grid. Please refresh the data.", "Update Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);     // If the updated row is not found in the grid
                            }
                        }
                        else
                        {
                            MessageBox.Show("No records were updated. The ID may not exist.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);   // If no rows were affected by the update
                        }
                    }
                }

                UpdatePieChart();       // Update the pie chart with new data
                pieChart.Refresh();     // Refresh the pie chart Display
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Show MySQL error message
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);    // Show general error message
            }
        }

        // validate barcode input
        private bool ValidateBarcodeInput()
        {
            if (string.IsNullOrWhiteSpace(textBox28.Text))   // Check if barcode is empty or whitespace
            {
                MessageBox.Show("Please provide a barcode.", "Invalid Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning);  // Show warning message
                return false;                                                                                                  //Return false if invalid
            }

            // Add a check for barcode length
            const int maxBarcodeLength = 20;                                                                              // Define maximum barcode length
            if (textBox28.Text.Length > maxBarcodeLength)                                                                // Check if barcode is too long
            {
                MessageBox.Show($"Barcode is too long. Maximum length is {maxBarcodeLength} characters.", "Invalid Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;                                                                                          // Return false if invalid
            }

            return true;
        }

        //  validate ID input
        private bool ValidateIDInput()
        {       
            if (string.IsNullOrEmpty(textBox30.Text))                 // Check if ID is empty
            {
                MessageBox.Show("Please enter an ID.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(textBox30.Text, out int id))        // Try to parse ID as integer
            {
                MessageBox.Show("Please enter a valid numeric ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            bool idExists = false;                                  // Check if the ID exists in the DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)    // Loop through all rows in DataGridView
            {
                if (row.Cells["id"].Value != null && row.Cells["id"].Value.ToString() == textBox30.Text)     // Check if ID matches
                {
                    idExists = true;                                                                        // True if ID found
                    break;                                                                                 // Exit loop
                }
            }

            if (!idExists)                                    // If ID doesn't exist in the DataGridView
            {
                MessageBox.Show("The entered ID does not exist in the table.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;                              // Return false if invalid
            }

            return true;                                //Return true if ID is valid
        }

        // validate price input
        private bool ValidatePriceInput()
        {
            if (!decimal.TryParse(textBox26.Text, out decimal price))   //  parse the text in textBox26 as a decimal
            {
                MessageBox.Show("Please enter a valid decimal value for price.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);     // If parsing fails
                return false;                                                                                                                       // Return false for validation failure
            }
            return true;                                                                                                                          // If parsing succeeds, return true
        }

        // Event handler for Add button
        private void buttonAdd_Click(object sender, EventArgs e)
        { 
            AddDataToDataGridView();            // Call method to add data to the DataGridView
        }


        // Event handler for Remove button
        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)                                               // Check if any row is selected in the DataGridView
            { //Get the selected row
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];                      // Get the selected row
                int id = Convert.ToInt32(selectedRow.Cells["id"].Value);                         // Get the ID of the selected row
                using (MySqlConnection connection = new MySqlConnection(connectionString))      // Create a new MySQL connection using the connection string
                {
                    connection.Open();                                                        // Open the connection
                    string query = "DELETE FROM scanned_items WHERE id = @id";               // SQL query to delete the item with the specified ID
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))          // Create a new MySQL command
                    { 
                        cmd.Parameters.AddWithValue("@id", id);                           // Add the ID parameter to the command
                        cmd.ExecuteNonQuery();                                           // Execute the query
                    }
                }
               
                dataGridView1.Rows.Remove(selectedRow);                              //Remove the row from the DataGridView 
            }

            else
            {
                MessageBox.Show("Please select a row to remove.");              // message if no row is selected
            }

            UpdatePieChart();                                               // Update the pie chart with the new data
            pieChart.Refresh();                                            // Refresh the pie chart display
        }

        // Event handler for Print button Copilot+Gemini.Ai..generated
        private void buttonPrint_Click(object sender, EventArgs e)
        {
            // Important: Reset currentPage before each print job
            currentPage = 0; // Reset pagination

            PrintDialog printDialog = new PrintDialog();          // Create a new PrintDialog
            printDialog.Document = printDocument1;               // Set the document to be printed

            if (printDialog.ShowDialog() == DialogResult.OK)   // Show the print dialog and check if the user clicked OK
            {
                try
                {
                    printDocument1.Print();                 // print the document
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during printing: " + ex.Message);    // error message if printing fails
                }
            }
        }

        //  get column widths for printing .Gemini.Ai.Supported
        private int[] GetColumnWidths()
        {
            int[] widths = new int[dataGridView1.Columns.Count];        // Create an array to store column widths
            for (int i = 0; i < dataGridView1.Columns.Count; i++)      // Iterate through all columns and store their widths
            {
                widths[i] = dataGridView1.Columns[i].Width;          // Iterate through all columns and store their widths
            }
            return widths;                                         // Return the array of column widths
        }

        // Method to print headers Gemini.Ai+Copilot.Ai
        private void PrintHeaders(Graphics graphics, int x, int y, int[] columnWidths, int rowHeight)
        {
            using (StringFormat sf = new StringFormat())            // Create a new StringFormat and Pen for drawing
            using (Pen pen = new Pen(Color.Black))
            {
                sf.Alignment = StringAlignment.Center;          // Set text alignment to center
                sf.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < dataGridView1.Columns.Count; i++)   // Iterate through all columns
                {
                    Rectangle cellRect = new Rectangle(x, y, columnWidths[i], rowHeight);   // Create a rectangle for the current cell
                    graphics.DrawString(dataGridView1.Columns[i].HeaderText, dataGridView1.Font, Brushes.Black, cellRect, sf);  // Draw the column header text
                    graphics.DrawRectangle(pen, cellRect);  // Draw the cell border
                    x += columnWidths[i];   // Move x to the next column
                }
            }
        }

        // Printing Page Ai Generated Copilot+Gemini Ai
        private int currentPage = 0;                         // Tracks the current page being printed
        private int rowsPerPage = 0;                        // Number of rows that can fit on a page
        private int[] columnWidths;                        // Stores the width of each column for printing

        // Event handler for printing a page .. Copilot+Gemini.Ai generated
        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {
            if (columnWidths == null)                                 // If column widths haven't been calculated,
            {
                columnWidths = GetColumnWidths();
            }

            int x = e.MarginBounds.Left;                          // Set initial x and y positions for printing
            int y = e.MarginBounds.Top; 
            int rowHeight = dataGridView1.RowTemplate.Height;   // Get the height of a single row

            using (StringFormat sf = new StringFormat())      // Create a new StringFormat and Pen for drawing
            using (Pen pen = new Pen(Color.Black))
            {
                if (currentPage == 0)                      // If this is the first page, calculate how many rows can fit on a page
                {
                    rowsPerPage = (int)(e.MarginBounds.Height / rowHeight) - 1;
                }
               
                int totalWidth = columnWidths.Sum();    // Calculate total width of all columns

                
                float scaleFactor = (float)e.MarginBounds.Width / totalWidth;                  // Calculate scaling factor

                
                sf.Alignment = StringAlignment.Center;                                      // Print Header (on each page)
                sf.LineAlignment = StringAlignment.Center;
                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    int columnWidth = (int)(columnWidths[i] * scaleFactor);              // Calculate scaled column width
                    Rectangle cellRect = new Rectangle(x, y, columnWidth, rowHeight);   // Create a rectangle for the current cell
                    e.Graphics.DrawString(dataGridView1.Columns[i].HeaderText, dataGridView1.Font, Brushes.Black, cellRect, sf);    // Draw the cell border
                    e.Graphics.DrawRectangle(pen, cellRect);
                    x += columnWidth;       // Move x to the next column
                }

                y += rowHeight; // Move y down after header
                x = e.MarginBounds.Left; // Reset x for the rows

                // Print Rows
                int startRow = currentPage * rowsPerPage;
                int endRow = Math.Min(startRow + rowsPerPage, dataGridView1.Rows.Count);

                for (int i = startRow; i < endRow; i++)
                {
                    x = e.MarginBounds.Left;                                                          // Reset x for each row
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        if (dataGridView1.Rows[i].Cells[j].Value != null)                          // Check if the cell value is not null
                        {
                            int columnWidth = (int)(columnWidths[j] * scaleFactor);              // Calculate scaled column width
                            Rectangle cellRect = new Rectangle(x, y, columnWidth, rowHeight);   // Create a rectangle for the current cell

                            sf.Alignment = StringAlignment.Center;                            // Set text alignment to center
                            sf.LineAlignment = StringAlignment.Center;

                            e.Graphics.DrawString(dataGridView1.Rows[i].Cells[j].Value.ToString(), dataGridView1.Font, Brushes.Black, cellRect, sf);    // Draw the cell value
                        }

                        int columnWidthFilled = (int)(columnWidths[j] * scaleFactor);           // Calculate scaled column width
                        e.Graphics.DrawRectangle(pen, x, y, columnWidthFilled, rowHeight);     // Draw the cell border
                        x += columnWidthFilled;                                               // Move x to the next column
                    }
                    y += rowHeight;
                }

                currentPage++;                                           // Increment the current page
                e.HasMorePages = endRow < dataGridView1.Rows.Count;     // Set HasMorePages to true if there are more rows to print

                if (!e.HasMorePages)                                  // If there are no more pages, reset variables
                {
                    currentPage = 0;
                    columnWidths = null;
                }
            }
        }

        // Update the pie chart with current data
        public void UpdatePieChart()
        {
            var categoryCounts = dataGridView1.Rows.Cast<DataGridViewRow>()         // Group data by category and count occurrences
                .Where(r => r.Cells["category_name"].Value != null)                // Filter out null values
                .GroupBy(r => r.Cells["category_name"].Value.ToString())
                .ToDictionary(g => g.Key, g => g.Count());
            var series = new List<PieSeries<double>>();                         // Create a list to hold pie chart series
            foreach (var category in categoryCounts)                           // Create a series for each category
            { 
                series.Add(new PieSeries<double> 
                {
                    Values = new List<double> { category.Value }, 
                    Name = category.Key, 
                    DataLabelsSize = 15, 
                    DataLabelsPaint = new SolidColorPaint(SKColors.White), 
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = (chartPoint) => $"{category.Key}: {category.Value}" 
                }); 
            }

            pieChart.Series = series;                           // Set the series for the pie chart
            pieChart.Title = new LabelVisual                    // Set the title for the pie chart
            { 
                Text = "Device Categories", 
                TextSize = 25, Padding = new LiveChartsCore.Drawing.Padding(15), 
                Paint = new SolidColorPaint(SKColors.WhiteSmoke) 
            };
        }
    }
}





