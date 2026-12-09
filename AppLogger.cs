using System;
using System.IO;
using System.Windows.Forms;

namespace Week4_CitizenQueue_Crud
{
    public static class AppLogger
    {
        public static string GetAppFolder()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Week4_CitizenQueue_Crud");
            Directory.CreateDirectory(folder);
            return folder;
        }

        public static void SaveSetting(string key, string value)
        {
            try
            {
                string path = Path.Combine(GetAppFolder(), "settings.txt");
                File.WriteAllText(path, $"{key}={value}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Log("ERROR", $"Access denied saving setting: {ex.Message}");
                MessageBox.Show("Permission denied while saving settings.");
            }
            catch (IOException ex)
            {
                Log("ERROR", $"I/O error saving setting: {ex.Message}");
                MessageBox.Show("Unable to save settings file.");
            }
        }

        public static void Log(string level, string message)
        {
            try
            {
                string logPath = Path.Combine(GetAppFolder(), "app.log");
                string line = $"{DateTime.Now:s} [{level}] v{Application.ProductVersion} {message}{Environment.NewLine}";
                File.AppendAllText(logPath, line);
            }
            catch
            {
                
            }
        }
    }
}