using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Week4_CitizenQueue_Crud
{
    public static class AppLogger
    {
        private static readonly string AppFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Week4_CitizenQueue_Crud");

        private static readonly string LogFilePath = Path.Combine(AppFolder, "app.log");
        private static readonly string SettingsFilePath = Path.Combine(AppFolder, "settings.txt");

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(AppFolder);
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {level} | v{Application.ProductVersion} | {message}{Environment.NewLine}";
                File.AppendAllText(LogFilePath, line);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Unable to write to the log folder due to permission settings.", "Log Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                MessageBox.Show("Unable to write to the log file right now.", "Log Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static void SaveSetting(string key, string value)
        {
            try
            {
                Directory.CreateDirectory(AppFolder);

                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (File.Exists(SettingsFilePath))
                {
                    foreach (string rawLine in File.ReadAllLines(SettingsFilePath))
                    {
                        int idx = rawLine.IndexOf('=');
                        if (idx > 0)
                        {
                            map[rawLine[..idx].Trim()] = rawLine[(idx + 1)..].Trim();
                        }
                    }
                }

                map[key] = value ?? string.Empty;

                var output = new List<string>();
                foreach (var pair in map)
                {
                    output.Add($"{pair.Key}={pair.Value}");
                }

                File.WriteAllLines(SettingsFilePath, output);
                Log("INFO", $"Saved setting '{key}' to AppData.");
            }
            catch (UnauthorizedAccessException)
            {
                Log("ERROR", $"Permission denied while saving setting '{key}'.");
                MessageBox.Show("Unable to save settings due to folder permissions.", "Settings Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                Log("ERROR", $"I/O error while saving setting '{key}'.");
                MessageBox.Show("Unable to save settings file right now.", "Settings Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static string LoadSetting(string key, string defaultValue = "")
        {
            try
            {
                Directory.CreateDirectory(AppFolder);
                if (!File.Exists(SettingsFilePath))
                    return defaultValue;

                foreach (string rawLine in File.ReadAllLines(SettingsFilePath))
                {
                    int idx = rawLine.IndexOf('=');
                    if (idx > 0 && rawLine[..idx].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                    {
                        return rawLine[(idx + 1)..].Trim();
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Log("ERROR", $"Permission denied while reading setting '{key}'.");
                MessageBox.Show("Unable to read settings due to folder permissions.", "Settings Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                Log("ERROR", $"I/O error while reading setting '{key}'.");
                MessageBox.Show("Unable to read settings file right now.", "Settings Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return defaultValue;
        }
    }
}