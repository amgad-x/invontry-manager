using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loginRegisterPage
{
    //This class manages the activation process for the application Ai.Gemini+Copilot
    internal class ActivationManager
    {
        // Constant to store the name of the file used to track activation status
        private const string ActivationFile = "activation.dat";

        // Checks if the application is activated by verifying if the activation file exists
        public static bool IsActivated()
        {
            return File.Exists(ActivationFile);
        }

        // Attempts to activate the application with the provided code
        public static bool Activate(string code)
        {
            if (ValidateCode(code))
            {
                File.WriteAllText(ActivationFile, DateTime.Now.ToString());
                return true;
            }
            // If the code is invalid, return false
            return false;
        }

        // Validates the provided activation code
        private static bool ValidateCode(string code)
        {
            // Simple validation: code must be 16 characters long and contain only letters and numbers
            return code.Length == 16 && code.All(char.IsLetterOrDigit);
        }

        // Generates a random activation code
        public static string GenerateCode()
        {
            // Define the characters that can be used in the code
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();

            // Generate a 16-character code using random characters from the 'chars' string
            return new string(Enumerable.Repeat(chars, 16)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

    }
}
