namespace Dashboard
{
    partial class DeviceManagerPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeviceManagerPage));
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            label1 = new Label();
            tabControlDeviceManager = new TabControl();
            tabPage1 = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            pieChart = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            panel2 = new Panel();
            tableLayoutPanel5 = new TableLayoutPanel();
            panel3 = new Panel();
            splitContainer1 = new SplitContainer();
            label28 = new Label();
            buttonEdit = new Button();
            dateTimePicker1 = new DateTimePicker();
            buttonRemove = new Button();
            label30 = new Label();
            buttonPrint = new Button();
            buttonaAdd = new Button();
            textBox26 = new TextBox();
            label27 = new Label();
            label31 = new Label();
            textBox30 = new TextBox();
            comboBoxCategory = new ComboBox();
            label29 = new Label();
            textBox28 = new TextBox();
            dataGridView1 = new DataGridView();
            tableLayoutPanel27 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tabControlDeviceManager.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tableLayoutPanel27.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.DarkRed;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(tabControlDeviceManager, 0, 1);
            tableLayoutPanel1.Location = new Point(113, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.029197F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 91.9708F));
            tableLayoutPanel1.Size = new Size(698, 548);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(692, 38);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(165, -8);
            label1.Name = "label1";
            label1.Size = new Size(277, 46);
            label1.TabIndex = 0;
            label1.Text = "Device Manager";
            // 
            // tabControlDeviceManager
            // 
            tabControlDeviceManager.Appearance = TabAppearance.FlatButtons;
            tabControlDeviceManager.Controls.Add(tabPage1);
            tabControlDeviceManager.Dock = DockStyle.Fill;
            tabControlDeviceManager.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControlDeviceManager.Location = new Point(3, 47);
            tabControlDeviceManager.Name = "tabControlDeviceManager";
            tabControlDeviceManager.SelectedIndex = 0;
            tabControlDeviceManager.Size = new Size(692, 498);
            tabControlDeviceManager.SizeMode = TabSizeMode.Fixed;
            tabControlDeviceManager.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.DarkRed;
            tabPage1.Controls.Add(tableLayoutPanel2);
            tabPage1.Location = new Point(4, 32);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(684, 462);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Laptop Manager";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.OrangeRed;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 68.19172F));
            tableLayoutPanel2.Size = new Size(678, 456);
            tableLayoutPanel2.TabIndex = 5;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.Maroon;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel3.Controls.Add(dataGridView1, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 47.0198669F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 52.9801331F));
            tableLayoutPanel3.Size = new Size(672, 450);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.BackColor = Color.DarkRed;
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.7057076F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.2942924F));
            tableLayoutPanel4.Controls.Add(pieChart, 1, 0);
            tableLayoutPanel4.Controls.Add(panel2, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 214);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(666, 233);
            tableLayoutPanel4.TabIndex = 2;
            // 
            // pieChart
            // 
            pieChart.BackColor = Color.DarkRed;
            pieChart.Dock = DockStyle.Fill;
            pieChart.InitialRotation = 0D;
            pieChart.IsClockwise = true;
            pieChart.Location = new Point(374, 3);
            pieChart.MaxAngle = 360D;
            pieChart.MaxValue = null;
            pieChart.MinValue = 0D;
            pieChart.Name = "pieChart";
            pieChart.Size = new Size(289, 227);
            pieChart.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(tableLayoutPanel5);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(365, 227);
            panel2.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.BackColor = Color.DarkRed;
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.27273F));
            tableLayoutPanel5.Controls.Add(panel3, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(0, 0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 36.363636F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.Size = new Size(365, 227);
            tableLayoutPanel5.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Controls.Add(splitContainer1);
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(359, 221);
            panel3.TabIndex = 0;
            // 
            // splitContainer1
            // 
            splitContainer1.BackColor = Color.DarkRed;
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(label28);
            splitContainer1.Panel1.Controls.Add(buttonEdit);
            splitContainer1.Panel1.Controls.Add(dateTimePicker1);
            splitContainer1.Panel1.Controls.Add(buttonRemove);
            splitContainer1.Panel1.Controls.Add(label30);
            splitContainer1.Panel1.Controls.Add(buttonPrint);
            splitContainer1.Panel1.Controls.Add(buttonaAdd);
            splitContainer1.Panel1.Controls.Add(textBox26);
            splitContainer1.Panel1.Controls.Add(label27);
            splitContainer1.Panel1.Controls.Add(label31);
            splitContainer1.Panel1.Controls.Add(textBox30);
            splitContainer1.Panel1.Controls.Add(comboBoxCategory);
            splitContainer1.Panel1.Controls.Add(label29);
            splitContainer1.Panel1.Controls.Add(textBox28);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.Transparent;
            splitContainer1.Size = new Size(359, 221);
            splitContainer1.SplitterDistance = 329;
            splitContainer1.TabIndex = 15;
            // 
            // label28
            // 
            label28.BackColor = Color.Orange;
            label28.Font = new Font("Segoe UI", 10F);
            label28.Location = new Point(5, 108);
            label28.Name = "label28";
            label28.Size = new Size(100, 27);
            label28.TabIndex = 15;
            label28.Text = "Category Id";
            // 
            // buttonEdit
            // 
            buttonEdit.Location = new Point(83, 170);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(72, 38);
            buttonEdit.TabIndex = 1;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dateTimePicker1.Location = new Point(96, 76);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(230, 27);
            dateTimePicker1.TabIndex = 17;
            // 
            // buttonRemove
            // 
            buttonRemove.Location = new Point(160, 170);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(76, 38);
            buttonRemove.TabIndex = 2;
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = true;
            buttonRemove.Click += buttonRemove_Click;
            // 
            // label30
            // 
            label30.BackColor = Color.Orange;
            label30.Font = new Font("Segoe UI", 10F);
            label30.Location = new Point(5, 77);
            label30.Name = "label30";
            label30.Size = new Size(148, 27);
            label30.TabIndex = 17;
            label30.Text = " Scan Date";
            // 
            // buttonPrint
            // 
            buttonPrint.Location = new Point(242, 170);
            buttonPrint.Name = "buttonPrint";
            buttonPrint.Size = new Size(80, 38);
            buttonPrint.TabIndex = 1;
            buttonPrint.Text = "Print";
            buttonPrint.UseVisualStyleBackColor = true;
            buttonPrint.Click += buttonPrint_Click;
            // 
            // buttonaAdd
            // 
            buttonaAdd.Location = new Point(5, 170);
            buttonaAdd.MaximumSize = new Size(100, 0);
            buttonaAdd.Name = "buttonaAdd";
            buttonaAdd.Size = new Size(74, 38);
            buttonaAdd.TabIndex = 0;
            buttonaAdd.Text = "Add";
            buttonaAdd.UseVisualStyleBackColor = true;
            buttonaAdd.Click += buttonaAdd_Click;
            // 
            // textBox26
            // 
            textBox26.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox26.Location = new Point(66, 139);
            textBox26.Name = "textBox26";
            textBox26.Size = new Size(260, 27);
            textBox26.TabIndex = 20;
            // 
            // label27
            // 
            label27.BackColor = Color.Orange;
            label27.Font = new Font("Segoe UI", 10F);
            label27.Location = new Point(5, 139);
            label27.Name = "label27";
            label27.Size = new Size(61, 27);
            label27.TabIndex = 19;
            label27.Text = "Price";
            // 
            // label31
            // 
            label31.BackColor = Color.Orange;
            label31.Font = new Font("Segoe UI", 10F);
            label31.Location = new Point(5, 13);
            label31.Name = "label31";
            label31.Size = new Size(61, 28);
            label31.TabIndex = 15;
            label31.Text = "ID";
            // 
            // textBox30
            // 
            textBox30.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox30.Location = new Point(65, 13);
            textBox30.Name = "textBox30";
            textBox30.Size = new Size(261, 27);
            textBox30.TabIndex = 16;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(105, 107);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(221, 28);
            comboBoxCategory.TabIndex = 16;
            // 
            // label29
            // 
            label29.BackColor = Color.Orange;
            label29.Font = new Font("Segoe UI", 10F);
            label29.Location = new Point(5, 45);
            label29.Name = "label29";
            label29.Size = new Size(79, 27);
            label29.TabIndex = 12;
            label29.Text = "Barcode";
            // 
            // textBox28
            // 
            textBox28.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox28.Location = new Point(82, 45);
            textBox28.Name = "textBox28";
            textBox28.Size = new Size(244, 27);
            textBox28.TabIndex = 13;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.DarkRed;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(666, 205);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_2;
            // 
            // tableLayoutPanel27
            // 
            tableLayoutPanel27.BackColor = Color.DarkRed;
            tableLayoutPanel27.ColumnCount = 1;
            tableLayoutPanel27.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel27.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanel27.Dock = DockStyle.Left;
            tableLayoutPanel27.Location = new Point(0, 0);
            tableLayoutPanel27.Name = "tableLayoutPanel27";
            tableLayoutPanel27.RowCount = 2;
            tableLayoutPanel27.RowStyles.Add(new RowStyle(SizeType.Percent, 23.4200745F));
            tableLayoutPanel27.RowStyles.Add(new RowStyle(SizeType.Percent, 76.5799255F));
            tableLayoutPanel27.Size = new Size(114, 548);
            tableLayoutPanel27.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(108, 122);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage_1;
            // 
            // DeviceManagerPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkRed;
            Controls.Add(tableLayoutPanel27);
            Controls.Add(tableLayoutPanel1);
            Name = "DeviceManagerPage";
            Size = new Size(811, 548);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControlDeviceManager.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            panel2.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            panel3.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tableLayoutPanel27.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion



        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private TabControl tabControlDeviceManager;
        private TabPage tabPage1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private DataGridView dataGridView1;
        private TableLayoutPanel tableLayoutPanel4;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChart;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel5;
        private Panel panel3;
        private Button buttonRemove;
        private Button buttonPrint;
        private Button buttonEdit;
        private Button buttonaAdd;
        private SplitContainer splitContainer1;
        private Label label28;
        private TextBox textBox28;
        private Label label29;
        private TextBox textBox26;
        private Label label27;
        private Label label30;
        private Label label31;
        private TableLayoutPanel tableLayoutPanel27;
        private PictureBox pictureBox1;
        private TextBox textBox30;
        private ComboBox comboBoxCategory;
        private DateTimePicker dateTimePicker1;
        private System.Drawing.Printing.PrintDocument printDocument1;

       
    }
}
