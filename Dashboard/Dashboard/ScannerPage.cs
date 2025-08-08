using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg.OpenPgp;

namespace Inventory_Management_System
{
    /// <summary>
    /// Represents the scanning interface of the Inventory Management System.
    /// This form handles barcode scanning, item categorization, and inventory tracking.
    /// </summary>
    public partial class ScanPage : Form
    {
        /// <summary>
        /// The MySQL database connection instance.
        /// </summary>
        private MySqlConnection conn;

        /// <summary>
        /// The connection string for the MySQL database.
        /// </summary>
        private string connectionString = "server=localhost;uid=root;pwd=87654321;database=inventoryManagerDB";

        /// <summary>
        /// Tracks the number of items scanned in the current session.
        /// </summary>
        private int sessionCount = 0;

        /// <summary>
        /// Initializes a new instance of the ScanPage form.
        /// Sets up the initial UI components and establishes the database connection.
        /// </summary>
        public ScanPage()
        {
            InitializeComponent();
            txtBarcode.KeyPress += TxtBarcode_KeyPress;
            InitializeDatabase();
        }

        /// <summary>
        /// Initializes the database connection and loads the initial scanned items.
        /// </summary>
        /// <exception cref="Exception">Thrown when the database connection fails.</exception>
        private void InitializeDatabase()
        {
            try
            {
                conn = new MySqlConnection(connectionString);
                conn.Open();
                LoadScannedItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles the KeyPress event for the barcode textbox.
        /// Processes the barcode when Enter key is pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">A KeyPressEventArgs that contains the event data.</param>
        private void TxtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                ProcessBarcode(txtBarcode.Text);
                txtBarcode.Clear();
            }
        }

        /// <summary>
        /// Processes a scanned barcode by inserting it into the database with associated category and price.
        /// </summary>
        /// <param name="barcode">The scanned barcode string to process.</param>
        /// <exception cref="Exception">Thrown when the database operation fails.</exception>
        private void ProcessBarcode(string barcode)
        {
            try
            {
                string insertQuery = "INSERT INTO scanned_items (barcode, category_id, price) VALUES (@barcode, @categoryId, @price)";
                using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                {
                    int categoryId = GetSelectedCategoryId();
                    decimal price = decimal.TryParse(txtPrice.Text, out decimal p) ? p : 0;

                    cmd.Parameters.AddWithValue("@barcode", barcode);
                    cmd.Parameters.AddWithValue("@categoryId", categoryId);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.ExecuteNonQuery();

                    sessionCount++;
                    UpdateSessionCountDisplay();

                    LoadScannedItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error scanning barcode: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates the session count display label with the current count.
        /// </summary>
        private void UpdateSessionCountDisplay()
        {
            lblSessionCount.Text = $"Count: {sessionCount}";
        }

        /// <summary>
        /// Retrieves the ID of the currently selected category from the database.
        /// </summary>
        /// <returns>The category ID if found; -1 if not found or if an error occurs.</returns>
        /// <exception cref="Exception">Thrown when the database query fails.</exception>
        private int GetSelectedCategoryId()
        {
            try
            {
                string query = "SELECT id FROM device_categories WHERE category_name = @categoryName";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@categoryName", categoriesComboBox.SelectedValue?.ToString());
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting category ID: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Loads and displays all scanned items in the DataGridView.
        /// Items are ordered by scan date in descending order.
        /// </summary>
        private void LoadScannedItems()
        {
            string query = "SELECT si.id, si.barcode, si.scan_date, dc.category_name, si.price " +
                  "FROM scanned_items si " +
                  "LEFT JOIN device_categories dc ON si.category_id = dc.id " +
                  "ORDER BY si.scan_date DESC";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        /// <summary>
        /// Handles the form closing event by ensuring the database connection is properly closed.
        /// </summary>
        /// <param name="e">A FormClosingEventArgs that contains the event data.</param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (conn?.State == ConnectionState.Open)
                conn.Close();
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Event handler for barcode text changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Loads all device categories from the database into the categories combo box.
        /// </summary>
        /// <exception cref="Exception">Thrown when the database operation fails.</exception>
        private void LoadCategories()
        {
            try
            {
                string query = "SELECT id, category_name FROM device_categories";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    DataTable dt = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                    categoriesComboBox.DataSource = dt;
                    categoriesComboBox.DisplayMember = "category_name";
                    categoriesComboBox.ValueMember = "category_name";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading items: {ex.Message}");
            }
        }

        /// <summary>
        /// Event handler for category selection changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void categoriesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (categoriesComboBox.SelectedValue != null)
            {
                string selectedCategory = categoriesComboBox.SelectedValue.ToString();
            }
        }

        /// <summary>
        /// Handles the form load event by initializing categories, loading scanned items,
        /// and resetting the session count.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void ScanPage_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadScannedItems();
            sessionCount = 0;
            UpdateSessionCountDisplay();
            //dataGridView1.AutoResizeColumns();
        }

        /// <summary>
        /// Event handler for label click events.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void label2_Click(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Handles the cell click event in the DataGridView by populating the input fields
        /// with the selected item's data for editing.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">A DataGridViewCellEventArgs that contains the event data.</param>
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtBarcode.Text = row.Cells["barcode"].Value.ToString();
                categoriesComboBox.Text = row.Cells["category_name"].Value.ToString();
                txtPrice.Text = row.Cells["price"].Value.ToString();
                txtBarcode.Tag = row.Cells["id"].Value.ToString();
            }
        }

        /// <summary>
        /// Updates the selected scanned item in the database with modified information.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        /// <exception cref="Exception">Thrown when the database update operation fails.</exception>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBarcode.Tag == null)
                {
                    MessageBox.Show("Please select a device to update:");
                    return;
                }

                string updateQuery = @"UPDATE scanned_items SET barcode = @barcode, category_id = @categoryId, price = @price WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                {
                    int categoryId = GetSelectedCategoryId();
                    decimal price = decimal.TryParse(txtPrice.Text, out decimal p) ? p : 0;

                    cmd.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                    cmd.Parameters.AddWithValue("@categoryId", categoryId);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@id", txtBarcode.Tag);

                    cmd.ExecuteNonQuery();
                    LoadScannedItems();
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating record: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes the selected scanned item from the database after confirmation.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        /// <exception cref="Exception">Thrown when the database delete operation fails.</exception>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBarcode.Tag == null)
                {
                    MessageBox.Show("Please select a device to delete:");
                    return;
                }

                if (MessageBox.Show("Are you sure you want to delete this device?", "Confirm delete!", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string deleteQuery = "DELETE FROM scanned_items WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtBarcode.Tag);
                        cmd.ExecuteNonQuery();
                        LoadScannedItems();
                        ClearInputs();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting record: {ex.Message}");
            }
        }

        /// <summary>
        /// Clears all input fields and resets the form to its initial state.
        /// </summary>
        private void ClearInputs()
        {
            txtBarcode.Clear();
            txtBarcode.Tag = null;
            txtPrice.Clear();
            categoriesComboBox.SelectedIndex = -1;
        }

        /// <summary>
        /// Event handler for label click events.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}