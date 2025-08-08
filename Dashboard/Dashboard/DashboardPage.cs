using MySql.Data.MySqlClient; // MySQL-Bibliothek
using System;
using System.Windows.Forms;

namespace Dashboard // Passen Sie den Namespace entsprechend an
{
    public partial class DashboardPage : UserControl // UserControl, da es im Screenshot so aussieht
    {
        // Verbindung zu Ihrer MySQL-Datenbank
        private readonly string _connectionString = "Server=localhost;Database=inventorymanagerdb;User=root;Password=87654321;";

        public DashboardPage()
        {
            InitializeComponent();
        }

        // Event: Beim Laden des Formulars
        private void DashboardPage_Load(object sender, EventArgs e)
        {
            if (TestDatabaseConnection())
            {
                MessageBox.Show("Datenbankverbindung erfolgreich!");
            }
            else
            {
                MessageBox.Show("Datenbankverbindung fehlgeschlagen!");
            }
        }

        // Testet die Verbindung zur Datenbank
        private bool TestDatabaseConnection()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Verbindungsfehler: {ex.Message}");
                return false;
            }
        }

        // Methode: Ruft die Anzahl der Geräte nach Kategorie ab
        private int GetDeviceCountByCategory(string categoryName)
        {
            int count = 0;
            string query = @"
                SELECT COUNT(si.id) AS device_count
                FROM device_categories dc
                LEFT JOIN scanned_items si ON dc.id = si.category_id
                WHERE dc.category_name = @categoryName
                GROUP BY dc.category_name;";

            using (var connection = new MySqlConnection(_connectionString))
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@categoryName", categoryName);

                connection.Open();
                var result = command.ExecuteScalar();
                if (result != null)
                {
                    count = Convert.ToInt32(result);
                }
            }

            return count;
        }

        // Button-Click: Laptops
        private void buttonLaptops_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxResult.Clear();
                int laptopCount = GetDeviceCountByCategory("Laptop");
                textBoxResult.Text = $"Verfügbare Laptops: {laptopCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Abrufen der Laptop-Daten: {ex.Message}");
            }
        }

        // Button-Click: Tablets
        private void buttonTablets_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxResult.Clear();
                int tabletCount = GetDeviceCountByCategory("Tablet");
                textBoxResult.Text = $"Verfügbare Tablets: {tabletCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Abrufen der Tablet-Daten: {ex.Message}");
            }
        }


    }
}

