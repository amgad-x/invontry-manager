namespace Dashboard
{
    partial class DashboardPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardPage));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            textBoxResult = new TextBox();
            buttonTablets = new Button();
            buttonLaptops = new Button();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(114, 102);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.DarkRed;
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(textBoxResult);
            panel1.Controls.Add(buttonTablets);
            panel1.Controls.Add(buttonLaptops);
            panel1.Location = new Point(120, 100);
            panel1.Name = "panel1";
            panel1.Size = new Size(1010, 438);
            panel1.TabIndex = 1;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(359, 325);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.Size = new Size(294, 27);
            textBoxResult.TabIndex = 2;
            // 
            // buttonTablets
            // 
            buttonTablets.Location = new Point(784, 323);
            buttonTablets.Name = "buttonTablets";
            buttonTablets.Size = new Size(94, 29);
            buttonTablets.TabIndex = 1;
            buttonTablets.Text = "Tablets";
            buttonTablets.UseVisualStyleBackColor = true;
            buttonTablets.Click += buttonTablets_Click;
            // 
            // buttonLaptops
            // 
            buttonLaptops.Location = new Point(109, 325);
            buttonLaptops.Name = "buttonLaptops";
            buttonLaptops.Size = new Size(94, 29);
            buttonLaptops.TabIndex = 0;
            buttonLaptops.Text = "Laptops";
            buttonLaptops.UseVisualStyleBackColor = true;
            buttonLaptops.Click += buttonLaptops_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(59, 52);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(215, 216);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(734, 52);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(226, 216);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkRed;
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Margin = new Padding(3, 0, 3, 3);
            Name = "DashboardPage";
            Size = new Size(1152, 558);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private TextBox textBoxResult;
        private Button buttonTablets;
        private Button buttonLaptops;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}
