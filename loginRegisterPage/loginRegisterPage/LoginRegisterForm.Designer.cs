namespace loginRegisterPage
{
    partial class LoginRegisterForm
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
            Button exitButton;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginRegisterForm));
            panel1 = new Panel();
            minimizeButton = new Button();
            label9 = new Label();
            pictureBox1 = new PictureBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            panel4 = new Panel();
            restetPassword = new Button();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            confirmPassTextBox = new TextBox();
            newPasswordTextBox = new TextBox();
            tokenTextBox = new TextBox();
            submitButton = new Button();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            signin_button = new Button();
            label3 = new Label();
            signinEmailLabel = new Label();
            label1 = new Label();
            SigninpasswordtextBox = new TextBox();
            SigninEmailtextBox = new TextBox();
            panel3 = new Panel();
            activateButton = new Button();
            pictureBox10 = new PictureBox();
            label2 = new Label();
            activationCodeTextBox = new TextBox();
            pictureBox9 = new PictureBox();
            label8 = new Label();
            confirmpasswordtextBox = new TextBox();
            register_button = new Button();
            pictureBox8 = new PictureBox();
            label7 = new Label();
            passwordtextBox = new TextBox();
            pictureBox7 = new PictureBox();
            label6 = new Label();
            emailtextBox = new TextBox();
            pictureBox6 = new PictureBox();
            label5 = new Label();
            nametextBox = new TextBox();
            label4 = new Label();
            pictureBox5 = new PictureBox();
            exitButton = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.DarkRed;
            exitButton.FlatAppearance.BorderSize = 0;
            exitButton.Image = (Image)resources.GetObject("exitButton.Image");
            exitButton.Location = new Point(929, 3);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(42, 40);
            exitButton.TabIndex = 4;
            exitButton.TextAlign = ContentAlignment.TopCenter;
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkRed;
            panel1.Controls.Add(exitButton);
            panel1.Controls.Add(minimizeButton);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(982, 131);
            panel1.TabIndex = 2;
            // 
            // minimizeButton
            // 
            minimizeButton.BackColor = Color.DarkRed;
            minimizeButton.FlatAppearance.BorderSize = 0;
            minimizeButton.Image = (Image)resources.GetObject("minimizeButton.Image");
            minimizeButton.Location = new Point(881, 3);
            minimizeButton.Name = "minimizeButton";
            minimizeButton.Size = new Size(42, 40);
            minimizeButton.TabIndex = 3;
            minimizeButton.TextAlign = ContentAlignment.TopCenter;
            minimizeButton.UseVisualStyleBackColor = false;
            minimizeButton.Click += minimizeButton_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Ubuntu", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(401, 22);
            label9.Name = "label9";
            label9.Size = new Size(233, 55);
            label9.TabIndex = 1;
            label9.Text = "Welcome ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(193, 115);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.DarkRed;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 131);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(982, 622);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.DarkRed;
            panel2.Controls.Add(panel4);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(485, 616);
            panel2.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.DarkRed;
            panel4.Controls.Add(restetPassword);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(confirmPassTextBox);
            panel4.Controls.Add(newPasswordTextBox);
            panel4.Controls.Add(tokenTextBox);
            panel4.Controls.Add(submitButton);
            panel4.Controls.Add(pictureBox4);
            panel4.Controls.Add(pictureBox3);
            panel4.Controls.Add(pictureBox2);
            panel4.Controls.Add(signin_button);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(signinEmailLabel);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(SigninpasswordtextBox);
            panel4.Controls.Add(SigninEmailtextBox);
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(479, 610);
            panel4.TabIndex = 1;
            // 
            // restetPassword
            // 
            restetPassword.Location = new Point(221, 348);
            restetPassword.Name = "restetPassword";
            restetPassword.Size = new Size(119, 41);
            restetPassword.TabIndex = 18;
            restetPassword.Text = "Rest Password";
            restetPassword.UseVisualStyleBackColor = true;
            restetPassword.Click += restetPassword_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.ForeColor = Color.White;
            label12.Location = new Point(15, 502);
            label12.Name = "label12";
            label12.Size = new Size(146, 23);
            label12.TabIndex = 17;
            label12.Text = "Confirm Password";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.ForeColor = Color.White;
            label11.Location = new Point(15, 469);
            label11.Name = "label11";
            label11.Size = new Size(119, 23);
            label11.TabIndex = 16;
            label11.Text = "New Password";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.ForeColor = Color.White;
            label10.Location = new Point(15, 430);
            label10.Name = "label10";
            label10.Size = new Size(54, 23);
            label10.TabIndex = 15;
            label10.Text = "Token";
            // 
            // confirmPassTextBox
            // 
            confirmPassTextBox.Location = new Point(164, 502);
            confirmPassTextBox.Name = "confirmPassTextBox";
            confirmPassTextBox.Size = new Size(243, 27);
            confirmPassTextBox.TabIndex = 14;
            // 
            // newPasswordTextBox
            // 
            newPasswordTextBox.Location = new Point(164, 464);
            newPasswordTextBox.Name = "newPasswordTextBox";
            newPasswordTextBox.Size = new Size(243, 27);
            newPasswordTextBox.TabIndex = 13;
            // 
            // tokenTextBox
            // 
            tokenTextBox.Location = new Point(164, 426);
            tokenTextBox.Name = "tokenTextBox";
            tokenTextBox.Size = new Size(243, 27);
            tokenTextBox.TabIndex = 12;
            // 
            // submitButton
            // 
            submitButton.Location = new Point(221, 551);
            submitButton.Name = "submitButton";
            submitButton.Size = new Size(103, 42);
            submitButton.TabIndex = 11;
            submitButton.Text = "Submit";
            submitButton.UseVisualStyleBackColor = true;
            submitButton.Click += submitButton_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(15, 288);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(65, 42);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 10;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(15, 218);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(65, 42);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(164, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(140, 143);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // signin_button
            // 
            signin_button.Location = new Point(86, 348);
            signin_button.Name = "signin_button";
            signin_button.Size = new Size(103, 41);
            signin_button.TabIndex = 6;
            signin_button.Text = "Sign in";
            signin_button.UseVisualStyleBackColor = true;
            signin_button.Click += signin_button_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(86, 280);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 5;
            label3.Text = "Password";
            // 
            // signinEmailLabel
            // 
            signinEmailLabel.AutoSize = true;
            signinEmailLabel.BackColor = Color.Transparent;
            signinEmailLabel.Font = new Font("Segoe UI", 9F);
            signinEmailLabel.ForeColor = SystemColors.ButtonHighlight;
            signinEmailLabel.Location = new Point(86, 210);
            signinEmailLabel.Name = "signinEmailLabel";
            signinEmailLabel.Size = new Size(101, 20);
            signinEmailLabel.TabIndex = 4;
            signinEmailLabel.Text = "Sign in E-mail";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Ubuntu", 14.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(189, 149);
            label1.Name = "label1";
            label1.Size = new Size(76, 31);
            label1.TabIndex = 0;
            label1.Text = "Login";
            // 
            // SigninpasswordtextBox
            // 
            SigninpasswordtextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SigninpasswordtextBox.Location = new Point(86, 303);
            SigninpasswordtextBox.Name = "SigninpasswordtextBox";
            SigninpasswordtextBox.Size = new Size(372, 27);
            SigninpasswordtextBox.TabIndex = 1;
            SigninpasswordtextBox.TextChanged += SigninpasswordtextBox_TextChanged;
            // 
            // SigninEmailtextBox
            // 
            SigninEmailtextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SigninEmailtextBox.Location = new Point(86, 233);
            SigninEmailtextBox.Name = "SigninEmailtextBox";
            SigninEmailtextBox.Size = new Size(372, 27);
            SigninEmailtextBox.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.DarkRed;
            panel3.Controls.Add(activateButton);
            panel3.Controls.Add(pictureBox10);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(activationCodeTextBox);
            panel3.Controls.Add(pictureBox9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(confirmpasswordtextBox);
            panel3.Controls.Add(register_button);
            panel3.Controls.Add(pictureBox8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(passwordtextBox);
            panel3.Controls.Add(pictureBox7);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(emailtextBox);
            panel3.Controls.Add(pictureBox6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(nametextBox);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(pictureBox5);
            panel3.Location = new Point(494, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(485, 616);
            panel3.TabIndex = 1;
            // 
            // activateButton
            // 
            activateButton.Location = new Point(193, 555);
            activateButton.Name = "activateButton";
            activateButton.Size = new Size(99, 41);
            activateButton.TabIndex = 26;
            activateButton.Text = "Activate";
            activateButton.UseVisualStyleBackColor = true;
            activateButton.Click += Activate_Click;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(16, 490);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(65, 42);
            pictureBox10.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox10.TabIndex = 25;
            pictureBox10.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(87, 482);
            label2.Name = "label2";
            label2.Size = new Size(115, 20);
            label2.TabIndex = 24;
            label2.Text = "Activation Code";
            // 
            // activationCodeTextBox
            // 
            activationCodeTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            activationCodeTextBox.Location = new Point(87, 505);
            activationCodeTextBox.Name = "activationCodeTextBox";
            activationCodeTextBox.Size = new Size(371, 27);
            activationCodeTextBox.TabIndex = 23;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(16, 369);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(65, 42);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 22;
            pictureBox9.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 9F);
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(87, 361);
            label8.Name = "label8";
            label8.Size = new Size(127, 20);
            label8.TabIndex = 21;
            label8.Text = "Confirm Password";
            // 
            // confirmpasswordtextBox
            // 
            confirmpasswordtextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            confirmpasswordtextBox.Location = new Point(87, 384);
            confirmpasswordtextBox.Name = "confirmpasswordtextBox";
            confirmpasswordtextBox.Size = new Size(371, 27);
            confirmpasswordtextBox.TabIndex = 20;
            // 
            // register_button
            // 
            register_button.Location = new Point(193, 425);
            register_button.Name = "register_button";
            register_button.Size = new Size(99, 41);
            register_button.TabIndex = 7;
            register_button.Text = "Register";
            register_button.UseVisualStyleBackColor = true;
            register_button.Click += register_button_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(16, 306);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(65, 42);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 19;
            pictureBox8.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9F);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(87, 298);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 18;
            label7.Text = "Password";
            // 
            // passwordtextBox
            // 
            passwordtextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            passwordtextBox.Location = new Point(87, 321);
            passwordtextBox.Name = "passwordtextBox";
            passwordtextBox.Size = new Size(371, 27);
            passwordtextBox.TabIndex = 17;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(16, 251);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(65, 38);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 16;
            pictureBox7.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9F);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(87, 241);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 15;
            label6.Text = "E-mail";
            // 
            // emailtextBox
            // 
            emailtextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            emailtextBox.Location = new Point(87, 264);
            emailtextBox.Name = "emailtextBox";
            emailtextBox.Size = new Size(371, 27);
            emailtextBox.TabIndex = 14;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(16, 191);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(65, 42);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 13;
            pictureBox6.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9F);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(87, 183);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 12;
            label5.Text = " Name";
            // 
            // nametextBox
            // 
            nametextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nametextBox.Location = new Point(87, 206);
            nametextBox.Name = "nametextBox";
            nametextBox.Size = new Size(371, 27);
            nametextBox.TabIndex = 11;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Ubuntu", 14.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(183, 149);
            label4.Name = "label4";
            label4.Size = new Size(109, 31);
            label4.TabIndex = 10;
            label4.Text = "Register";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(160, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(152, 143);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 9;
            pictureBox5.TabStop = false;
            // 
            // LoginRegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(982, 753);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(1000, 800);
            Name = "LoginRegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private Label label1;
        private Panel panel4;
        private TextBox SigninpasswordtextBox;
        private TextBox SigninEmailtextBox;
        private Label signinEmailLabel;
        private Button register_button;
        private Button signin_button;
        private Label label3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private Label label4;
        private PictureBox pictureBox6;
        private Label label5;
        private TextBox nametextBox;
        private PictureBox pictureBox8;
        private Label label7;
        private TextBox passwordtextBox;
        private PictureBox pictureBox7;
        private Label label6;
        private TextBox emailtextBox;
        private PictureBox pictureBox9;
        private Label label8;
        private TextBox confirmpasswordtextBox;
        private PictureBox pictureBox10;
        private Label label2;
        private TextBox activationCodeTextBox;
        private Button activateButton;
        private PictureBox pictureBox1;
        private Label label9;
        private Button minimizeButton;
        private Button exitButton;
        private Button submitButton;
        private TextBox confirmPassTextBox;
        private TextBox newPasswordTextBox;
        private TextBox tokenTextBox;
        private Label label12;
        private Label label11;
        private Label label10;
        private Button restetPassword;
    }
}
