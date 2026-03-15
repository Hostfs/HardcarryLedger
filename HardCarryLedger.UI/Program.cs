using System;
using System.Windows.Forms;

namespace HardCarryLedger.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.ThreadException += (s, e) => MessageBox.Show($"Thread Error: {e.Exception.Message}\n{e.Exception.StackTrace}");
            AppDomain.CurrentDomain.UnhandledException += (s, e) => MessageBox.Show($"Unhandled Error: {e.ExceptionObject}");

            ApplicationConfiguration.Initialize();
            try 
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Startup Error: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}
