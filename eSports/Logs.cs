using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // utilizamos isto para usar nas logs

namespace eSports.Methods
{
    public static class Logs
    {
        public static void LogCrash(Exception ex, bool IsTerminantig = false)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
                string fileName = $"crash_{DateTime.Now:yyyy-MM-dd}.log";
                string logEntry =
                    $"==================== CRASH REPORT ====================\r\n" +
                    $"Time:        {timestamp}\r\n" +
                    $"Exception:   {ex}\r\n" +
                    $"======================================================\r\n\r\n";

                // Save new log entry to the top of the log file, preserving previous content
                string projectPath = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName;

                string logDir = Path.Combine(projectPath, "Logs");
                string logFilePath = Path.Combine(logDir, fileName);

                Directory.CreateDirectory(logDir);

                string oldContent = File.Exists(logFilePath) ? File.ReadAllText(logFilePath) : string.Empty;
                File.WriteAllText(logFilePath, logEntry + oldContent);
            }
            catch (Exception logEx)
            {
                // If logging fails, show a message box as a last resort
                MessageBox.Show($"Failed to log crash: {logEx.Message}", "Logging Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
