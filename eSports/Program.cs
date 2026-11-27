using eSports.Methods;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports
{
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 2. Background Thread / Fatal AppDomain crashes
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception
                    ?? new Exception($"Non-CLS fatal error: {e.ExceptionObject}");
                Logs.LogCrash(ex, e.IsTerminating);
            };

            // 3. Unobserved Task / Async crashes (collected by GC)
            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                Logs.LogCrash( e.Exception);
                e.SetObserved(); // Prevents the process from crashing on unobserved task errors
            };

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => Logs.LogCrash(e.Exception);

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                Logs.LogCrash(e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString()));


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        private static readonly object _logLock = new object();

    }
}
