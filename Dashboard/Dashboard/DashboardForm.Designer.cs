namespace Dashboard
{

    partial class DashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            sidebarContainer = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            Dashboard_Button = new Button();
            DeviceManagerButton = new Button();
            ScannerButton = new Button();
            panel1 = new Panel();
            welcomeLabel = new Label();
            label2 = new Label();
            maxButton = new Button();
            miniButton = new Button();
            shutdownButton = new Button();
            mainPanel = new Panel();
            sidebarContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarContainer
            // 
            sidebarContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebarContainer.AutoSize = true;
            sidebarContainer.BackColor = Color.DarkRed;
            sidebarContainer.Controls.Add(pictureBox1);
            sidebarContainer.Controls.Add(Dashboard_Button);
            sidebarContainer.Controls.Add(DeviceManagerButton);
            sidebarContainer.Controls.Add(ScannerButton);
            sidebarContainer.Location = new Point(0, -3);
            sidebarContainer.MaximumSize = new Size(221, 834);
            sidebarContainer.MinimumSize = new Size(48, 10);
            sidebarContainer.Name = "sidebarContainer";
            sidebarContainer.Size = new Size(221, 834);
            sidebarContainer.TabIndex = 13;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = Properties.Resources.IMT_Logo;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Padding = new Padding(1, 0, 0, 0);
            pictureBox1.Size = new Size(215, 117);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Dashboard_Button
            // 
            Dashboard_Button.Anchor = AnchorStyles.None;
            Dashboard_Button.BackColor = Color.IndianRed;
            Dashboard_Button.BackgroundImageLayout = ImageLayout.None;
            Dashboard_Button.FlatAppearance.BorderSize = 0;
            Dashboard_Button.FlatStyle = FlatStyle.Flat;
            Dashboard_Button.Font = new Font("Segoe UI", 12F);
            Dashboard_Button.ForeColor = SystemColors.ButtonHighlight;
            Dashboard_Button.Image = (Image)resources.GetObject("Dashboard_Button.Image");
            Dashboard_Button.ImageAlign = ContentAlignment.MiddleLeft;
            Dashboard_Button.Location = new Point(0, 273);
            Dashboard_Button.Margin = new Padding(0, 150, 0, 0);
            Dashboard_Button.Name = "Dashboard_Button";
            Dashboard_Button.Size = new Size(218, 51);
            Dashboard_Button.TabIndex = 5;
            Dashboard_Button.Text = " Dashboard";
            Dashboard_Button.TextImageRelation = TextImageRelation.ImageBeforeText;
            Dashboard_Button.UseVisualStyleBackColor = false;
            Dashboard_Button.Click += Dashboard_Button_Click;
            // 
            // DeviceManagerButton
            // 
            DeviceManagerButton.Anchor = AnchorStyles.None;
            DeviceManagerButton.BackColor = Color.IndianRed;
            DeviceManagerButton.BackgroundImageLayout = ImageLayout.None;
            DeviceManagerButton.FlatAppearance.BorderSize = 0;
            DeviceManagerButton.FlatStyle = FlatStyle.Flat;
            DeviceManagerButton.Font = new Font("Segoe UI", 12F);
            DeviceManagerButton.ForeColor = SystemColors.ButtonHighlight;
            DeviceManagerButton.Image = (Image)resources.GetObject("DeviceManagerButton.Image");
            DeviceManagerButton.ImageAlign = ContentAlignment.MiddleLeft;
            DeviceManagerButton.Location = new Point(0, 329);
            DeviceManagerButton.Margin = new Padding(0, 5, 0, 0);
            DeviceManagerButton.Name = "DeviceManagerButton";
            DeviceManagerButton.Size = new Size(218, 51);
            DeviceManagerButton.TabIndex = 17;
            DeviceManagerButton.Text = " Device Manager";
            DeviceManagerButton.TextImageRelation = TextImageRelation.ImageBeforeText;
            DeviceManagerButton.UseVisualStyleBackColor = false;
            DeviceManagerButton.Click += DeviceManagerButton_Click;
            // 
            // ScannerButton
            // 
            ScannerButton.BackColor = Color.IndianRed;
            ScannerButton.BackgroundImageLayout = ImageLayout.None;
            ScannerButton.FlatAppearance.BorderSize = 0;
            ScannerButton.FlatStyle = FlatStyle.Flat;
            ScannerButton.Font = new Font("Segoe UI", 12F);
            ScannerButton.ForeColor = SystemColors.ButtonHighlight;
            ScannerButton.Image = (Image)resources.GetObject("ScannerButton.Image");
            ScannerButton.ImageAlign = ContentAlignment.MiddleLeft;
            ScannerButton.Location = new Point(0, 385);
            ScannerButton.Margin = new Padding(0, 5, 0, 0);
            ScannerButton.Name = "ScannerButton";
            ScannerButton.Size = new Size(218, 51);
            ScannerButton.TabIndex = 23;
            ScannerButton.Text = " Scanner";
            ScannerButton.TextImageRelation = TextImageRelation.ImageBeforeText;
            ScannerButton.UseVisualStyleBackColor = false;
            ScannerButton.Click += ScannerButton_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.DarkRed;
            panel1.Controls.Add(welcomeLabel);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(maxButton);
            panel1.Controls.Add(miniButton);
            panel1.Controls.Add(shutdownButton);
            panel1.Location = new Point(221, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1261, 834);
            panel1.TabIndex = 16;
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 15F);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(225, 76);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(118, 35);
            welcomeLabel.TabIndex = 6;
            welcomeLabel.Text = "Welcome";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Ubuntu", 30F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(210, 0);
            label2.Name = "label2";
            label2.Size = new Size(735, 59);
            label2.TabIndex = 0;
            label2.Text = "Inventory Management System";
            // 
            // maxButton
            // 
            maxButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            maxButton.BackColor = Color.DarkRed;
            maxButton.FlatAppearance.BorderSize = 0;
            maxButton.FlatStyle = FlatStyle.Flat;
            maxButton.Image = (Image)resources.GetObject("maxButton.Image");
            maxButton.Location = new Point(1156, 10);
            maxButton.Name = "maxButton";
            maxButton.Size = new Size(51, 40);
            maxButton.TabIndex = 5;
            maxButton.UseVisualStyleBackColor = false;
            maxButton.Click += maxButton_Click;
            // 
            // miniButton
            // 
            miniButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            miniButton.BackColor = Color.DarkRed;
            miniButton.FlatAppearance.BorderSize = 0;
            miniButton.FlatStyle = FlatStyle.Flat;
            miniButton.Image = (Image)resources.GetObject("miniButton.Image");
            miniButton.ImageAlign = ContentAlignment.TopCenter;
            miniButton.Location = new Point(1100, 10);
            miniButton.Name = "miniButton";
            miniButton.Size = new Size(57, 40);
            miniButton.TabIndex = 4;
            miniButton.UseVisualStyleBackColor = false;
            miniButton.Click += miniButton_Click;
            // 
            // shutdownButton
            // 
            shutdownButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            shutdownButton.FlatAppearance.BorderSize = 0;
            shutdownButton.FlatStyle = FlatStyle.Flat;
            shutdownButton.Image = (Image)resources.GetObject("shutdownButton.Image");
            shutdownButton.ImageAlign = ContentAlignment.TopCenter;
            shutdownButton.Location = new Point(1204, 9);
            shutdownButton.Name = "shutdownButton";
            shutdownButton.Size = new Size(51, 40);
            shutdownButton.TabIndex = 3;
            shutdownButton.TextImageRelation = TextImageRelation.ImageAboveText;
            shutdownButton.UseVisualStyleBackColor = true;
            shutdownButton.Click += shutdownButton_Click;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = Color.DarkRed;
            mainPanel.Location = new Point(221, 114);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1261, 720);
            mainPanel.TabIndex = 17;
          
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkRed;
            ClientSize = new Size(1482, 834);
            Controls.Add(sidebarContainer);
            Controls.Add(mainPanel);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashboardForm";
            Text = "Form1";
            sidebarContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FlowLayoutPanel sidebarContainer;
        private PictureBox pictureBox1;
        private Button Dashboard_Button;
        private Panel panel1;
        private Button DeviceManagerButton;
        private Button ScannerButton;
        private Panel mainPanel;
        private Label label1;
        private Button miniButton;
        private Button shutdownButton;
        private Button maxButton;
        private Panel panel2;
        private Label label2;
        private Label welcomeLabel;
    }
}
