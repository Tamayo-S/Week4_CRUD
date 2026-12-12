using System;
using System.IO;
using System.Windows.Forms;

namespace Week4_CRUD
{
    public static class AppLogger
    {
        private static readonly string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            "Week4_CRUD");

        private static readonly string file =
            Path.Combine(folder, "app.log");

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(folder);

                message = message.Replace("\r", " ")
                                 .Replace("\n", " ");

                string entry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                    $"{level} | " +
                    $"Version {Application.ProductVersion} | " +
                    $"{message}";

                File.AppendAllText(
                    file, entry + Environment.NewLine);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Unable to access the log file.");
            }
            catch (IOException)
            {
                MessageBox.Show("Unable to write to the log file.");
            }
        }
    }
}