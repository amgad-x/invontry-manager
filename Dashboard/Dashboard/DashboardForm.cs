using LiveChartsCore.Themes;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using System.Windows.Forms;
using LiveChartsCore.SkiaSharpView.WinForms;
using MySql.Data.MySqlClient;
using System.Data;
using Dashboard.Properties;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Dashboard;
using Inventory_Management_System;

namespace Dashboard
{
    public partial class DashboardForm : Form
    {
        // Database connection string for MySQL
        private string connectionString = "server=127.0.0.1;user=root;database=inventorymanagerdb;port=3306;password=87654321;";

        // Fields for form dragging functionality..Gemini.Ai
        private bool isDragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

      
        public DashboardForm()
        {
            InitializeComponent();

            // Create and display the DashboardPage as the initial view
            DashboardPage dashboardPage = new DashboardPage();
            SwitchUserControl(dashboardPage);

            // Set up the form to be draggable. Ai-supported
            SetupDraggableControls();

            // Initialize welcome Label
            welcomeLabel.Visible = false;

            //SetWelcomeMessage(_username);
            SetupDashboard("Guest");
        }

        // Constructor with username parameter
        public DashboardForm(string username) 
        { 
            InitializeComponent(); 
            SetupDashboard(username); 
        }
        private void SetupDashboard(string username)
        {
            _username = username;        
            // Create and display the DashboardPage as the initial view
            DashboardPage dashboardPage = new DashboardPage();        
            SwitchUserControl(dashboardPage);        
            // Set up the form to be draggable
            SetupDraggableControls();       
            // Set the welcome message
            SetWelcomeMessage(_username);    
        }

        // Set up mouse events for all controls to enable form dragging..Gemini.Ai.supported
        private void SetupDraggableControls()
        {
            foreach (Control control in this.Controls)
            {
                control.MouseDown += (s, e) => this.OnMouseDown(e);
                control.MouseMove += (s, e) => this.OnMouseMove(e);
                control.MouseUp += (s, e) => this.OnMouseUp(e);
            }
        }

        // Event handler for Device Manager button
        private void DeviceManagerButton_Click(object sender, EventArgs e)
        {
            SwitchUserControl(new DeviceManagerPage());
        }

        // Event handler for Dashboard button
        private void Dashboard_Button_Click(object sender, EventArgs e)
        {
            SwitchUserControl(new DashboardPage());
        }

        // Event handler for Scanner button
        private void ScannerButton_Click(object sender, EventArgs e)
        {
            ScanPage scanPage = new ScanPage(); 
            scanPage.TopLevel = false; 
            scanPage.FormBorderStyle = FormBorderStyle.None; 
            scanPage.Dock = DockStyle.Fill; mainPanel.Controls.Clear(); 
            mainPanel.Controls.Add(scanPage); 
            scanPage.Show();
        }

        // Switch UserControls in the main panel
        private void SwitchUserControl(UserControl userControl)
        {     
                mainPanel.Controls.Clear(); 
                mainPanel.Controls.Add(userControl); 
                userControl.Dock = DockStyle.Fill;       
        }

        // Event handler for minimize button
        private void miniButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Event handler for maximize/restore button
        private void maxButton_Click(object sender, EventArgs e)
        {
            this.WindowState = (this.WindowState == FormWindowState.Maximized)
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        // Event handler for close button
        private void shutdownButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Override OnMouseDown for form dragging..Gemini.Ai-supported
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragCursorPoint = Cursor.Position;
                dragFormPoint = this.Location;
            }
        }

        // Override OnMouseMove for form dragging..Gemini.Ai-supported
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (isDragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        // Override OnMouseUp to stop form dragging.. Gemini.Ai-supported
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            isDragging = false;
        }

        public string _username;
        public void SetWelcomeMessage(string username)
        {
            if (welcomeLabel != null)
            {
                welcomeLabel.Text = $"Welcome, " + $"{username}!";
                welcomeLabel.Visible = true;
            }
        }

        // Override OnLoad to ensure SetupDashboard is called even when using the default constructor
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (string.IsNullOrEmpty(_username))
            {
                _username = "Guest";
                // Default username if not provided
            }         
        }
    }
}


