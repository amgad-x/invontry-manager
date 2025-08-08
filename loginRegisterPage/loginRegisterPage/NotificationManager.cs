using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loginRegisterPage
{
    // class manages the notifications for the application Gemini+copilot.Ai
    internal class NotificationManager
    {
        // Constant to store the name of the file used to save notifications
        private const string NotificationFile = "notifications.dat";

        // Method to add a new notification
        public static void AddNotification(string message)
        {
            // Append the new notification to the file with a timestamp
            File.AppendAllText(NotificationFile, $"{DateTime.Now}: {message}\n");
        }

        // Method to retrieve all notifications
        public static List<string> GetNotifications()
        {
            // Check if the notification file exists
            if (File.Exists(NotificationFile))
            {
                // If it exists, read all lines and return them as a List<string>
                return File.ReadAllLines(NotificationFile).ToList();
            }
            // If the file doesn't exist, return an empty list
            return new List<string>();
        }

    }
}
