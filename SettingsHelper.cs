using System;
using System.IO;

namespace Week4_CRUD
{
    public static class SettingsHelper
    {
        private static readonly string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            "Week4_CRUD");

        private static readonly string file =
            Path.Combine(folder, "settings.txt");

        public static void SaveCourse(string course)
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(file, course);
        }

        public static string LoadCourse()
        {
            if (File.Exists(file))
            {
                return File.ReadAllText(file);
            }

            return "";
        }
    }
}