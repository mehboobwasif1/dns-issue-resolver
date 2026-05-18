using System;
using System.IO;
using System.Windows;

namespace DnsIssueResolver
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            try
            {
                var app = new App();
                app.DispatcherUnhandledException += (s, e) =>
                {
                    File.WriteAllText("crash.log", $"UI Error:\n{e.Exception}");
                    MessageBox.Show($"Error: {e.Exception.Message}\n\nDetails saved to crash.log",
                        "DNS Resolver Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    e.Handled = true;
                };
                app.InitializeComponent();
                app.Run();
            }
            catch (Exception ex)
            {
                File.WriteAllText("crash.log", $"Startup Error:\n{ex}");
                MessageBox.Show($"Failed to start:\n{ex.Message}\n\nDetails saved to crash.log",
                    "DNS Resolver - Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
