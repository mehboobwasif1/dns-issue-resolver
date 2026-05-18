using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using DnsIssueResolver.Models;
using DnsIssueResolver.Services;

namespace DnsIssueResolver
{
    public partial class MainWindow : Window
    {
        private DnsResolver _dnsResolver;
        private DnsValidator _dnsValidator;
        private DiagnosticService _diagnosticService;
        private ObservableCollection<DnsQueryRecord> _queryHistory;

        public MainWindow()
        {
            InitializeComponent();
            InitializeServices();
            AttachEventHandlers();
        }

        private void InitializeServices()
        {
            _dnsResolver = new DnsResolver();
            _dnsValidator = new DnsValidator(_dnsResolver);
            _diagnosticService = new DiagnosticService();
            _queryHistory = new ObservableCollection<DnsQueryRecord>();
            HistoryDataGrid.ItemsSource = _queryHistory;
        }

        private void AttachEventHandlers()
        {
            ResolveButton.Click += ResolveButton_Click;
            ValidateButton.Click += ValidateButton_Click;
            HealthCheckButton.Click += HealthCheckButton_Click;
            RunDiagnosticsButton.Click += RunDiagnosticsButton_Click;
            ClearHistoryButton.Click += ClearHistoryButton_Click;
            ExportButton.Click += ExportButton_Click;
        }

        private async void ResolveButton_Click(object sender, RoutedEventArgs e)
        {
            var domain = DomainTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(domain))
            {
                MessageBox.Show("Please enter a domain name.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ResolveButton.IsEnabled = false;
            ResultsTextBox.Text = "Resolving...";

            try
            {
                var recordType = GetSelectedRecordType();
                var result = await _dnsResolver.ResolveAsync(domain, recordType);

                DisplayQueryResults(result);
                AddToQueryHistory(domain, recordType, result);
            }
            catch (Exception ex)
            {
                ResultsTextBox.Text = $"Error: {ex.Message}";
                MessageBox.Show(ex.Message, "Resolution Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                ResolveButton.IsEnabled = true;
            }
        }

        private async void ValidateButton_Click(object sender, RoutedEventArgs e)
        {
            var domain = ValidateDomainTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(domain))
            {
                MessageBox.Show("Please enter a domain name.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ValidateButton.IsEnabled = false;
            ValidationResultsTextBox.Text = "Validating...";

            try
            {
                var result = await _dnsValidator.ValidateAsync(domain);
                DisplayValidationResults(result);
            }
            catch (Exception ex)
            {
                ValidationResultsTextBox.Text = $"Error: {ex.Message}";
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                ValidateButton.IsEnabled = false;
            }
        }

        private async void HealthCheckButton_Click(object sender, RoutedEventArgs e)
        {
            var domain = ValidateDomainTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(domain))
            {
                MessageBox.Show("Please enter a domain name.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            HealthCheckButton.IsEnabled = false;
            ValidationResultsTextBox.Text = "Running health check...";

            try
            {
                var result = await _dnsValidator.CheckHealthAsync(domain);
                DisplayHealthCheckResults(result);
            }
            catch (Exception ex)
            {
                ValidationResultsTextBox.Text = $"Error: {ex.Message}";
                MessageBox.Show(ex.Message, "Health Check Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                HealthCheckButton.IsEnabled = true;
            }
        }

        private async void RunDiagnosticsButton_Click(object sender, RoutedEventArgs e)
        {
            RunDiagnosticsButton.IsEnabled = false;
            DiagnosticsResultsTextBox.Text = "Running diagnostics...";

            try
            {
                var report = await _diagnosticService.RunDiagnosticsAsync();
                DisplayDiagnosticsResults(report);
            }
            catch (Exception ex)
            {
                DiagnosticsResultsTextBox.Text = $"Error: {ex.Message}";
                MessageBox.Show(ex.Message, "Diagnostics Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                RunDiagnosticsButton.IsEnabled = true;
            }
        }

        private void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            _queryHistory.Clear();
            MessageBox.Show("Query history cleared.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var filename = $"dns_report_{timestamp}.txt";
                var content = ResultsTextBox.Text;
                System.IO.File.WriteAllText(filename, content);
                MessageBox.Show($"Report exported to {filename}", "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplayQueryResults(DnsQueryResult result)
        {
            var output = $"Domain: {result.Query.DomainName}\n";
            output += $"Record Type: {result.Query.RecordType}\n";
            output += $"Status: {(result.IsSuccessful ? "Success" : "Failed")}\n";
            output += $"Response Time: {result.TotalResponseTime}ms\n";
            output += $"Completion Time: {result.CompletionTime:G}\n";
            output += "\n" + new string('-', 60) + "\n\n";

            if (result.IsSuccessful)
            {
                output += $"Found {result.Records.Count} record(s):\n\n";
                foreach (var record in result.Records)
                {
                    output += $"Value: {record.Value}\n";
                    output += $"TTL: {record.Ttl}s\n";
                    output += $"Response Time: {record.ResponseTime}ms\n";
                    output += $"DNS Server: {record.DnsServer}\n";
                    output += $"Authoritative: {(record.IsAuthoritative ? "Yes" : "No")}\n\n";
                }
            }
            else
            {
                output += $"Error: {result.ErrorMessage}\n";
            }

            ResultsTextBox.Text = output;
        }

        private void DisplayValidationResults(DnsValidator.ValidationResult result)
        {
            var output = $"Domain: {result.Domain}\n";
            output += $"Valid: {(result.IsValid ? "Yes" : "No")}\n";
            output += $"Validation Time: {result.ValidationTime}ms\n\n";
            output += new string('-', 60) + "\n\n";

            output += "Record Status:\n";
            output += $"A Records: {(result.HasARecords ? "Present" : "Not Found")}\n";
            if (result.ARecords.Count > 0)
            {
                output += $"  Values: {string.Join(", ", result.ARecords)}\n";
            }

            output += $"AAAA Records: {(result.HasAAAARecords ? "Present" : "Not Found")}\n";
            if (result.AAAARecords.Count > 0)
            {
                output += $"  Values: {string.Join(", ", result.AAAARecords)}\n";
            }

            output += $"MX Records: {(result.HasMXRecords ? "Present" : "Not Found")}\n\n";

            if (result.Issues.Count > 0)
            {
                output += "Issues Found:\n";
                foreach (var issue in result.Issues)
                {
                    output += $"⚠ {issue}\n";
                }
            }
            else
            {
                output += "No issues detected.\n";
            }

            ValidationResultsTextBox.Text = output;
        }

        private void DisplayHealthCheckResults(DnsValidator.DnsHealthCheck result)
        {
            var output = $"Domain: {result.Domain}\n";
            output += $"Status: {result.HealthStatus}\n";
            output += $"Resolvable: {(result.IsResolvable ? "Yes" : "No")}\n";
            output += $"Resolution Time: {result.ResolutionTime}ms\n";
            output += $"Has Redundancy: {(result.HasRedundancy ? "Yes" : "No")}\n";
            output += $"Records Valid: {(result.RecordsValid ? "Yes" : "No")}\n";
            output += $"Check Time: {result.CheckTime}ms\n";

            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                output += $"\nError: {result.ErrorMessage}\n";
            }

            ValidationResultsTextBox.Text = output;
        }

        private void DisplayDiagnosticsResults(DiagnosticReport report)
        {
            var output = $"Diagnostic Report\n";
            output += $"Report ID: {report.ReportId}\n";
            output += $"Generated: {report.GeneratedAt:G}\n";
            output += $"Overall Status: {report.OverallStatus}\n";
            output += $"Total Execution Time: {report.TotalExecutionTime}ms\n\n";
            output += new string('=', 80) + "\n\n";

            output += "System Information:\n";
            output += $"OS: {report.SystemInfo.OsVersion}\n";
            output += $".NET: {report.SystemInfo.DotNetVersion}\n";
            output += $"Computer: {report.SystemInfo.ComputerName}\n";
            output += $"User: {report.SystemInfo.UserName}\n";
            output += $"Primary DNS: {report.SystemInfo.PrimaryDnsServer}\n";
            output += $"Secondary DNS: {report.SystemInfo.SecondaryDnsServer}\n\n";

            output += "Test Results:\n";
            output += new string('-', 80) + "\n";
            foreach (var result in report.Results)
            {
                output += $"[{result.Status}] {result.TestName}\n";
                output += $"  Message: {result.Message}\n";
                output += $"  Execution Time: {result.ExecutionTime}ms\n";
                if (result.Details.Count > 0)
                {
                    foreach (var detail in result.Details)
                    {
                        output += $"  {detail.Key}: {detail.Value}\n";
                    }
                }
                output += "\n";
            }

            DiagnosticsResultsTextBox.Text = output;
        }

        private void AddToQueryHistory(string domain, RecordType recordType, DnsQueryResult result)
        {
            var historyItem = new DnsQueryRecord
            {
                Domain = domain,
                RecordType = recordType.ToString(),
                Status = result.IsSuccessful ? "Success" : "Failed",
                ResponseTime = result.TotalResponseTime,
                QueryTime = DateTime.Now
            };
            _queryHistory.Insert(0, historyItem);
        }

        private RecordType GetSelectedRecordType()
        {
            var selected = (RecordTypeCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "A (IPv4)";
            return selected switch
            {
                "A (IPv4)" => RecordType.A,
                "AAAA (IPv6)" => RecordType.AAAA,
                "CNAME" => RecordType.CNAME,
                "MX" => RecordType.MX,
                "NS" => RecordType.NS,
                "TXT" => RecordType.TXT,
                _ => RecordType.A
            };
        }
    }

    public class DnsQueryRecord
    {
        public string Domain { get; set; }
        public string RecordType { get; set; }
        public string Status { get; set; }
        public long ResponseTime { get; set; }
        public DateTime QueryTime { get; set; }
    }
}
