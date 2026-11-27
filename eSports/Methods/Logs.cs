using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // utilizamos isto para usar nas logs

namespace eSports.Methods
{
    public static class Logs
    {
        public static void LogCrash(Exception ex)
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
                // Save in bin\...\Logs
                System.IO.Directory.CreateDirectory("Logs");
                System.IO.File.AppendAllText(System.IO.Path.Combine("Logs", fileName), logEntry);


                /*
                 * string folder = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Logs");

                Directory.CreateDirectory(folder);

                string file = Path.Combine(
                    folder, $"crash_{DateTime.Now:dd-MM-yyyy}.log");

                string log =
                    $"[{DateTime.Now:HH:mm:ss}] {ex}\r\n\r\n";

                string oldContent = File.Exists(file)
                    ? File.ReadAllText(file)
                    : "";

                File.WriteAllText(file, log + oldContent);
                 */
            }
            catch (Exception logEx)
            {
                // If logging fails, show a message box as a last resort
                MessageBox.Show($"Failed to log crash: {logEx.Message}", "Logging Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
