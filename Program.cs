using System;
using System.Windows;

namespace DnsIssueResolver
{
    /// <summary>
    /// Entry point for the DNS Issue Resolver application.
    /// </summary>
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            var app = new App();
            app.InitializeComponent();
            app.Run();
        }
    }
}
