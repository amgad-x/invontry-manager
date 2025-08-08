using System;
using System.Linq;
using Org.BouncyCastle.Crypto.Generators;
using MySql;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
using System.Net.Mail;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using loginRegisterPage.Properties;
using Google.Protobuf.WellKnownTypes;
using Microsoft.VisualBasic.ApplicationServices;
using System.Diagnostics;
using Dashboard;


namespace loginRegisterPage
{
    public partial class LoginRegisterForm : Form
    {
        public LoginRegisterForm()
        {
            InitializeComponent();                                                // Initialize the form components
            SetupPasswordFields();                                               // Set up the password fields
            AddNewColumnsIfNotExist();                                          // Add new columns to the database if they don't exist
        }

        private void register_button_Click(object sender, EventArgs e)     // Event handler for the register button click
        {
            string name = nametextBox.Text.Trim();                       // Get the user's name from the input field and remove any whitespace
            string email = emailtextBox.Text.Trim();                    // Get the user's email from the input field and remove any whitespace
            string password = passwordtextBox.Text;                    // Get the user's password from the input field
            string confirmPassword = confirmpasswordtextBox.Text;     // Get the user's confirmed password from the input field

            // Validation
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))              // Check if any of the required fields are empty
            {
                MessageBox.Show("Please fill in all fields.");                                                          // Show an error message if any field is empty
                return;
            }

            if (!IsValidEmail(email))                                                                                // Validate the email format
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (password != confirmPassword)                                                                    // Check if the password and confirm password match
            {
                MessageBox.Show("Passwords do not match.");                                                   // Show an error message if passwords don't match
                return;
            }

            if (password.Length < 8)                                                                       // Check if the password meets the minimum length requirement
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                return;
            }

            string hashedPassword = HashPassword(password);                                           // Hash the user's password for secure storage
            string activationCode = GenerateActivationCode();                                        // Generate an activation code for the user

            using (var conn = DbConnection.GetConnection())                                        // Make a database connection
            {
                try
                {
                    conn.Open();      // Open the database connection
                    string query = "INSERT INTO users (name, email, password, activation_code, is_active) VALUES (@name, @email, @password, @activationCode, FALSE)";  // SQL query to insert a new user into the 'users' table
                    using (var cmd = new MySqlCommand(query, conn))                            // Create a new MySqlCommand with the query and connection
                    {
                        cmd.Parameters.AddWithValue("@name", name);                          // Add the name parameter to the command
                        cmd.Parameters.AddWithValue("@email", email);                       // Add the email parameter to the command
                        cmd.Parameters.AddWithValue("@password", hashedPassword);          // Add the hashed password parameter to the command
                        cmd.Parameters.AddWithValue("@activationCode", activationCode);   // Add the activation code parameter to the command
                        cmd.ExecuteNonQuery();                                           // Execute the query to insert the new user
                    }

                    if (SendActivationEmail(email, activationCode))                  // Attempt to send an activation email to the user
                    {
                        MessageBox.Show("Registration successful! Please check your email to activate your account.");  // Show a success message if the email was sent

                        // Clear the form fields after successful registration

                        nametextBox.Clear();                                 // Clear the name input field
                        emailtextBox.Clear();                               // Clear the email input field
                        passwordtextBox.Clear();                           // Clear the password input field
                        confirmpasswordtextBox.Clear();                   // Clear the confirm password input field
                    }
                    else
                    {
                        MessageBox.Show("Registration successful, but there was an issue sending the activation email. Please contact support.");   // Show an error message if the email couldn't be sent
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)                                                       // Check if the error is due to a duplicate email (error code 1062)
                    {
                        MessageBox.Show("This email is already registered.");                  // Show an error message for duplicate email
                    }
                    else
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);               // Show a generic error message for other database errors
                    }
                }

                NotificationManager.AddNotification($"New user registered: {name}");   // Add a notification for the new user registration
            }
        }


        private string GenerateActivationCode()                                   // Method to generate a random activation code. Gemini+Copilot.Ai generated
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";        // Define a string containing all possible characters for the activation code
            var random = new Random();                                         // Create a new Random object to generate random numbers
            return new string(Enumerable.Repeat(chars, 8)                     // Create a sequence of 8 copies of the 'chars' string
                .Select(s => s[random.Next(s.Length)]).ToArray());           // Convert the selected characters to an array and then to a string}    
        }

        private bool ActivateAccount(string activationCode)               // Method to activate a user account using the provided activation code
        {
            using (var conn = DbConnection.GetConnection())             // Make a database connection using the DbConnection class
            {
                try
                {
                    conn.Open();                                                                                                             // Open the database connection
                    string query = "UPDATE users SET is_active = TRUE WHERE activation_code = @activationCode AND is_active= False";        // SQL query to update the user's account status to active      
                    using (var cmd = new MySqlCommand(query, conn))                                                                        // Create a new MySqlCommand with the query and connection
                    {
                        cmd.Parameters.AddWithValue("@activationCode", activationCode);                                                  // Add the activation code parameter to the command
                        int rowsAffected = cmd.ExecuteNonQuery();                                                                       // Execute the query and get the number of affected rows
                        return rowsAffected > 0;                                                                                       // Return true if any rows were affected (account activated), otherwise false
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);        // Display an error message if a database exception occurs
                    return false;                                              // Return false to indicate activation failure
                }
            }
        }

        private void Activate_Click(object sender, EventArgs e)           // Event handler for the Activate button click
        {
            string code = activationCodeTextBox.Text;                   // Get the activation code entered by the user
            if (ActivateAccount(code))                                 // Activate the account using the entered code
            {
                MessageBox.Show("Activation successful!");           // If activation is successful, show a success message
                activationCodeTextBox.Clear();                      // Clear the activation code text box
            }
            else
            {
                MessageBox.Show("Invalid activation code.");    // If activation fails, show an error message
            }
        }

        private bool SendActivationEmail(string email, string activationCode)                                                                           // Method to send an activation email to the user Gemini.Copilot.Ai generated Google support 
        {
            try
            {
                string subject = "Activate Your Account";                                                                                           // Set the subject of the email
                string body = $"Your activation code is: {activationCode}\n\nPlease enter this code in the application to activate your account."; // Compose the body of the email with the activation code

                using (SmtpClient smtpClient = new SmtpClient("smtp.gmail.com"))
                {
                    smtpClient.Port = 587;                                                                                            // Set the port for Gmail SMTP
                    smtpClient.Credentials = new System.Net.NetworkCredential("imtsystem010@gmail.com", "sago wmmk hffa pegk ");     // Set the credentials for the Gmail account
                    smtpClient.EnableSsl = true;                                                                                    // Enable SSL for secure communication

                    MailMessage mailMessage = new MailMessage();                                                                  // Create a new MailMessage object
                    mailMessage.From = new MailAddress("imtsystem010@gmail.com");                                                // Set the sender's email address
                    mailMessage.To.Add(email);                                                                                  // Add the recipient's email address
                    mailMessage.Subject = subject;                                                                             // Set the subject of the email
                    mailMessage.Body = body;                                                                                  // Set the body of the email

                    smtpClient.Send(mailMessage);                                                                           // Send the email
                }
                return true;                                                                                              // Return true to indicate successful email sending
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending email: " + ex.Message);                                                // If an error occurs, show an error message with the exception details
                return false;                                                                                        // Return false to indicate email sending failure
            }
        }
        private void signin_button_Click(object sender, EventArgs e)                       // Event handler for the sign-in button click
        {
            string email = SigninEmailtextBox.Text.Trim();                               // Get the email from the input field and remove any leading/trailing whitespace
            string password = SigninpasswordtextBox.Text;                               // Get the password from the input field    


            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))        // Check if email or password is empty
            {
                MessageBox.Show("Please enter both email and password.");           // Show an error message if either field is empty
                return;                                                            // Exit the method
            }

            using (var conn = DbConnection.GetConnection())                     // Create a database connection using the DbConnection class
            {
                try
                {
                    conn.Open();                                                                                        // Open the database connection
                    string query = "SELECT * FROM users WHERE email = @email";                                         // SQL query to select user data based on email
                    using (var cmd = new MySqlCommand(query, conn))                                                   // Create a new MySqlCommand with the query and connection
                    {
                        cmd.Parameters.AddWithValue("@email", email);                                               // Add email parameter to the command to prevent SQL injection
                        using (var reader = cmd.ExecuteReader())                                                   // Execute the query and get a MySqlDataReader
                        {
                            if (reader.Read())                                                                   // Check if a user with the given email exists
                            {
                                string hashedPassword = reader["password"].ToString();                         // Retrieve user data from the database
                                bool isActive = Convert.ToBoolean(reader["is_active"]);                       // Get the user's active status from the database
                                string userName = reader["name"].ToString();                                 // Retrieve the user's name from the database

                                if (BCrypt.Net.BCrypt.Verify(password, hashedPassword))                    // Verify the entered password against the stored hash 
                                {
                                    if (isActive)                                                        // Check if the account is active
                                    {

                                        MessageBox.Show("Sign in successful!");                       // Show success message on successful sign-in
                                       DashboardForm dasboardform = new DashboardForm(userName);    // Create a new dashboard form for the user
                                       dasboardform.Show();                                        // Show the dashboard form
                                        this.Hide();                                               // Hide the current sign-in form
                                    }
                                    else
                                    {
                                        MessageBox.Show("Your account is not activated. Please use the activation code to activate your account.");      // Account is not active
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Invalid email or password.");          // Show error message if password verification fails
                                }
                            }
                            else
                            {
                                MessageBox.Show("No Account found with this Email");     // Show message if no account exists with the entered email
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);                // Show an error message with the exception details
                }
            }
        }
        private void SetupPasswordFields()                                          // PasswordFields Method
        {

            passwordtextBox.UseSystemPasswordChar = true;                         // Set password fields to use asterisks for masking
            confirmpasswordtextBox.UseSystemPasswordChar = true;                 // Mask input in confirm password text box with asterisks
        }
        private bool IsValidEmail(string email)                               // Simple regex for email validation
        {

            string pattern = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";          // Define a regex pattern for validating email format
            return Regex.IsMatch(email, pattern);                         // Return true if the email matches the regex pattern, otherwise false
        }
        private string HashPassword(string password)                    // Hash the provided password using BCrypt  

        {
            return BCrypt.Net.BCrypt.HashPassword(password);         // return the hashed password
        }

        private void AddNewColumnsIfNotExist()                    // Method to add new columns if they don't already exist in the users table.
        {
            using (var conn = DbConnection.GetConnection())     // Create a connection to the database.
            {
                try
                {
                    conn.Open();                             // Open the database connection
                    string checkColumnQuery = @"            
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = 'users' 
                AND COLUMN_NAME IN ('activation_code', 'is_active');";                               // SQL query to check the count of specific columns in the 'users' table

                    using (var cmd = new MySqlCommand(checkColumnQuery, conn))                     // Create a command to execute the query
                    {
                        int existingColumns = Convert.ToInt32(cmd.ExecuteScalar());              // Execute the query and convert the result to an integer representing existing columns
                        if (existingColumns < 2)                                                // Check if less than 2 columns exist, which means at least one is missing
                        {
                            string alterQuery = @"                                      
                        ALTER TABLE users 
                        ADD COLUMN activation_code VARCHAR(50),
                        ADD COLUMN is_active BOOLEAN DEFAULT FALSE;";                       // SQL query to add new columns to the users table

                            using (var alterCmd = new MySqlCommand(alterQuery, conn))     // Create a command for the alter query
                            {
                                alterCmd.ExecuteNonQuery();                             // Execute the alteration command to add the columns
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("An error occurred while updating the database: " + ex.Message);   // Display an error message if an exception occurs while updating the database.
                }
            }
        }
        private void minimizeButton_Click(object sender, EventArgs e)                       // Event handler for the minimize button click.
        {
            this.WindowState = FormWindowState.Minimized;                                 // Minimize the current form's window.
        }
        private void exitButton_Click(object sender, EventArgs e)                       // Event handler for the exit button click
        {
            this.Close();                                                             // Close the current form, terminating the application.
        }
        private void SigninpasswordtextBox_TextChanged(object sender, EventArgs e)  // Event handler for changes in the sign-in password text box
        {
            SigninpasswordtextBox.UseSystemPasswordChar = true;                   // Set the password text box to display characters as a password (e.g., asterisks)
        }

        private void button1_Click(object sender, EventArgs e)                                              // Event handler for the button click, likely for submitting the sign-in form
        {
            string email = SigninEmailtextBox.Text.Trim();                                                // Get the email input from the sign-in email text box and remove any leading or trailing whitespace
            if (string.IsNullOrEmpty(email))                                                             // Check if the email input is empty or null. If so, show a message and exit the method early
            {
                MessageBox.Show("Please enter your email address in the Sign-in Email field.");
                return;
            }
            if (IsValidEmail(email))                                                                 // Validate the email format using a custom validation method
            {
                if (UserExists(email))                                                             // Check if a user exists in the database with the given email
                {
                    string resetToken = GenerateResetToken();                                    // Generate a reset token that will be used for password recovery
                    SaveResetToken(email, resetToken); SendResetEmail(email, resetToken);       // Send a reset email to the user containing the reset token
                    MessageBox.Show("A password reset link has been sent to your email.");     // Inform the user that a password reset link has been sent to their email
                }
                else
                {
                    MessageBox.Show("No account found with this email address.");           // Inform the user that no account was found with the given email
                }
            }
        }

        private bool UserExists(string email)                                               // Method to check if a user with the specified email exists in the database
        {
            using (var conn = DbConnection.GetConnection())                               // Create connection to the database
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM users WHERE email = @email";      // SQL query to count the number of users with the specified email
                using (var cmd = new MySqlCommand(query, conn))                       // Create a command to execute the query
                {
                    cmd.Parameters.AddWithValue("@email", email);                   // Add the email parameter to the query
                    int count = Convert.ToInt32(cmd.ExecuteScalar());              // Execute the query and convert the result to an integer count
                    return count > 0;                                             // Return true if count is greater than 0, indicating the user exists
                }
            }
        }
        private string GenerateResetToken()                                                                                                          // Method to generate a unique reset token
        {
            return Guid.NewGuid().ToString("N");                                                                                                   // Generate a new GUID and convert it to a string without hyphens
        }
        private void SaveResetToken(string email, string resetToken)                                                                             // Method to save the reset token in the database
        {
            using (var conn = DbConnection.GetConnection())                                                                                    // Get a database connection

            {
                conn.Open();                                                                                                                // Open the database connection
                string query = "UPDATE users SET reset_token = @resetToken, reset_token_expiry = @expiry WHERE email = @email";            // SQL query to update the user's reset token and expiry
                using (var cmd = new MySqlCommand(query, conn))                                                                           // Create a new MySQL command
                {
                    cmd.Parameters.AddWithValue("@resetToken", resetToken);                                                             // Add resetToken parameter to the command
                    cmd.Parameters.AddWithValue("@expiry", DateTime.Now.AddHours(1));                                                  // Add expiry parameter, set to 1 hour from now
                    cmd.Parameters.AddWithValue("@email", email);                                                                     // Add email parameter to the command
                    cmd.ExecuteNonQuery();                                                                                           // Execute the query
                }
            }
        }
        private void submitButton_Click(object sender, EventArgs e)                             // Event handler for the submit button click
        {
            string token = tokenTextBox.Text.Trim();                                          // Get the token from the text box and trim whitespace
            string newPassword = newPasswordTextBox.Text;                                    // Get the new password from the text box
            string confirmPassword = confirmPassTextBox.Text;                               // Get the confirmed password from the text box

            if (newPassword != confirmPassword)                                           // Check if the new password and confirm password match
            {
                MessageBox.Show("Passwords do not match.");                             // Show error message if passwords don't match  
                return;                                                                // Exit the method
            }
            if (newPassword.Length < 8)                                              // Check if the new password meets the minimum length requirement
            {
                MessageBox.Show("Password must be at least 8 characters long.");   // Show error message if password is too short
                return;                                                           // Exit the method
            }
            if (ResetPassword(token, newPassword))                              // Attempt to reset the password
            {
                MessageBox.Show("Password reset successful!");                // Show success message if password reset is successful
                // Clear the reset password fields
                tokenTextBox.Clear();                                       // Clear the token text box
                newPasswordTextBox.Clear();                                // Clear the new password text box
                confirmPassTextBox.Clear();                               // Clear the confirm password text box
            }
            else
            {
                MessageBox.Show("Invalid or expired reset token.");   // Show error message if reset token is invalid or expired
            }
        }

        private bool ResetPassword(string token, string newPassword)                                                                // Method to reset the password in the database
        {
            using (var conn = DbConnection.GetConnection())                                                                       // Get a database connection
            {
                conn.Open();                                                                                                    // Open the database connection   
                string query = "UPDATE users SET password = @password, reset_token = NULL, reset_token_expiry = NULL " +
                               "WHERE reset_token = @token AND reset_token_expiry > @now";                                    // SQL query to update the user's password and clear the reset token
                using (var cmd = new MySqlCommand(query, conn))                                                               // Create a new MySQL command
                {
                    cmd.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword(newPassword));                  // Add hashed password parameter to the command
                    cmd.Parameters.AddWithValue("@token", token);                                                          // Add token parameter to the command
                    cmd.Parameters.AddWithValue("@now", DateTime.Now);                                                    // Add current datetime parameter to the command
                    int rowsAffected = cmd.ExecuteNonQuery();                                                            // Execute the query and get the number of affected rows
                    return rowsAffected > 0;                                                                            // Return true if at least one row was affected (password reset successful)
                }
            }
        }
        private void restetPassword_Click(object sender, EventArgs e)                                                                    // Event handler for the reset password button click
        {
            string email = SigninEmailtextBox.Text.Trim();                                                                             // Get the email from the sign-in email text box and trim whitespace
            if (string.IsNullOrEmpty(email))                                                                                          // Check if the email is empty
            {
                MessageBox.Show("Please enter your email address in the Sign-in Email field.");                                     // Show error message if email is empty
                return;                                                                                                            // Exit the method
            }

            if (IsValidEmail(email))                                                                                             // Validate the email format
            {
                if (UserExists(email))                                                                                         // Check if the user exists in the database
                {
                    string resetToken = GenerateResetToken();                                                                // Generate a new reset token
                    SaveResetToken(email, resetToken);                                                                      // Save the reset token in the database
                    bool emailSent = SendResetEmail(email, resetToken);                                                    // Attempt to send the reset email
                    if (emailSent)                                                                                        // Check if the email was sent successfully
                    {
                        MessageBox.Show("A password reset link has been sent to your email.");                          // Show success message if email was sent
                    }
                    else
                    {
                        MessageBox.Show("There was an issue sending the reset email. Please try again later.");     // Show error message if email sending failed
                    }
                }
                else
                {
                    MessageBox.Show("No account found with this email address.");                               // Show error message if no account found with the email
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid email address.");                                     // Show error message if email format is invalid
            }
        }

      
        private bool SendResetEmail(string email, string resetToken)                                                                        // Method to sened RestEmail Gemini.Ai
        {
            string subject = "Password Reset Request";                                                                                    // Define the subject of the email
            string body = $"Your password reset token is: {resetToken}\n\nPlease use this token to reset your password.";                // Create the body of the email, including the reset token
            try
            { 
                using (SmtpClient smtpClient = new SmtpClient("smtp.gmail.com"))                                                       // Create a new SmtpClient object for Gmail
                { 
                    smtpClient.Port = 587;                                                                                           // Set the port for Gmail SMTP
                    smtpClient.Credentials = new System.Net.NetworkCredential("imtsystem010@gmail.com", "sago wmmk hffa pegk ");    // Set the credentials for the Gmail account
                    smtpClient.EnableSsl = true;                                                                                   // Enable SSL for secure connection
                    MailMessage mailMessage = new MailMessage();                                                                  // Create a new MailMessage object
                    mailMessage.From = new MailAddress("imtsystem010@gmail.com");                                                // Set the sender's email address
                    mailMessage.To.Add(email);                                                                                  // Add the recipient's email address
                    mailMessage.Subject = subject;                                                                             // Set the subject of the email
                    mailMessage.Body = body;                                                                                  // Set the email body                                                     
                    smtpClient.Send(mailMessage);                                                                            // Send the email
                } 

                return true;                                                                                             // True if the email was sent successfully
            } 

            catch (Exception ex)        
            { 
                MessageBox.Show("Error sending email: " + ex.Message);                                              // Display an error message if an exception occurs
                return false;                                                                                     
            }
        }
    
        }
    }


