namespace Inventory_Management_System
{
    partial class ScanPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtBarcode = new TextBox();
            dataGridView1 = new DataGridView();
            categoriesComboBox = new ComboBox();
            txtPrice = new TextBox();
            label1 = new Label();
            label2 = new Label();
            deviceDetailsGroupBox = new GroupBox();
            lblSessionCount = new Label();
            btnDelete = new Button();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            deviceDetailsGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(427, 93);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(214, 31);
            txtBarcode.TabIndex = 0;
            txtBarcode.TextAlign = HorizontalAlignment.Center;
            txtBarcode.TextChanged += txtBarcode_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(960, 726);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // categoriesComboBox
            // 
            categoriesComboBox.Font = new Font("Segoe UI", 8F);
            categoriesComboBox.FormattingEnabled = true;
            categoriesComboBox.Location = new Point(29, 36);
            categoriesComboBox.Name = "categoriesComboBox";
            categoriesComboBox.Size = new Size(214, 29);
            categoriesComboBox.TabIndex = 2;
            categoriesComboBox.Text = "1. Choose the Category:";
            categoriesComboBox.SelectedIndexChanged += categoriesComboBox_SelectedIndexChanged;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(427, 30);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(214, 31);
            txtPrice.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkRed;
            label1.FlatStyle = FlatStyle.Flat;
            label1.ForeColor = Color.White;
            label1.Location = new Point(281, 36);
            label1.Name = "label1";
            label1.Size = new Size(140, 25);
            label1.TabIndex = 4;
            label1.Text = "2. Set the Price:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(265, 93);
            label2.Name = "label2";
            label2.Size = new Size(156, 25);
            label2.TabIndex = 5;
            label2.Text = "3. Start Scanning:";
            label2.Click += label2_Click;
            // 
            // deviceDetailsGroupBox
            // 
            deviceDetailsGroupBox.BackColor = Color.DarkRed;
            deviceDetailsGroupBox.Controls.Add(lblSessionCount);
            deviceDetailsGroupBox.Controls.Add(btnDelete);
            deviceDetailsGroupBox.Controls.Add(btnUpdate);
            deviceDetailsGroupBox.Controls.Add(txtBarcode);
            deviceDetailsGroupBox.Controls.Add(label2);
            deviceDetailsGroupBox.Controls.Add(categoriesComboBox);
            deviceDetailsGroupBox.Controls.Add(label1);
            deviceDetailsGroupBox.Controls.Add(txtPrice);
            deviceDetailsGroupBox.Dock = DockStyle.Top;
            deviceDetailsGroupBox.ForeColor = Color.White;
            deviceDetailsGroupBox.Location = new Point(0, 0);
            deviceDetailsGroupBox.Name = "deviceDetailsGroupBox";
            deviceDetailsGroupBox.Size = new Size(960, 171);
            deviceDetailsGroupBox.TabIndex = 7;
            deviceDetailsGroupBox.TabStop = false;
            deviceDetailsGroupBox.Text = "Inventory Manager";
            // 
            // lblSessionCount
            // 
            lblSessionCount.AutoSize = true;
            lblSessionCount.BorderStyle = BorderStyle.FixedSingle;
            lblSessionCount.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblSessionCount.Location = new Point(29, 77);
            lblSessionCount.Name = "lblSessionCount";
            lblSessionCount.Size = new Size(163, 67);
            lblSessionCount.TabIndex = 8;
            lblSessionCount.Text = "label3";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Yellow;
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(682, 93);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(97, 34);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.ForestGreen;
            btnUpdate.Location = new Point(682, 30);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(97, 34);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // ScanPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 0, 0);
            ClientSize = new Size(960, 726);
            Controls.Add(deviceDetailsGroupBox);
            Controls.Add(dataGridView1);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
       
            Name = "ScanPage";
            Text = "ScanPage";
            Load += ScanPage_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            deviceDetailsGroupBox.ResumeLayout(false);
            deviceDetailsGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtBarcode;
        private DataGridView dataGridView1;
        private ComboBox categoriesComboBox;
        private TextBox txtPrice;
        private Label label1;
        private Label label2;
        private GroupBox deviceDetailsGroupBox;
        private Button btnDelete;
        private Button btnUpdate;
        private Label lblSessionCount;
    }
}