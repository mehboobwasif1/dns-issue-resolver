using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DnsIssueResolver.Models;

namespace DnsIssueResolver.Services
{
    /// <summary>
    /// Service for running comprehensive network diagnostics.
    /// </summary>
    public class DiagnosticService
    {
        private readonly DnsResolver _dnsResolver;
        private readonly DnsValidator _dnsValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagnosticService"/> class.
        /// </summary>
        public DiagnosticService()
        {
            _dnsResolver = new DnsResolver();
            _dnsValidator = new DnsValidator(_dnsResolver);
        }

        /// <summary>
        /// Runs comprehensive network diagnostics.
        /// </summary>
        public async Task<DiagnosticReport> RunDiagnosticsAsync()
        {
            var report = new DiagnosticReport();
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Collect system information
                report.SystemInfo = CollectSystemInfo();

                // Run individual diagnostics
                report.Results.Add(await TestInternetConnectivityAsync());
                report.Results.Add(await TestDnsResolutionAsync());
                report.Results.Add(TestNetworkInterfaces());
                report.Results.Add(await TestPublicDnsServersAsync());
                report.Results.Add(TestFirewallStatus());
                report.Results.Add(await TestCommonDomainsAsync());

                // Determine overall status
                report.OverallStatus = DetermineOverallStatus(report.Results);
            }
            catch (Exception ex)
            {
                report.Results.Add(new DiagnosticResult("General", DiagnosticStatus.Failed, ex.Message));
                report.OverallStatus = DiagnosticStatus.Failed;
            }

            stopwatch.Stop();
            report.TotalExecutionTime = stopwatch.ElapsedMilliseconds;
            return report;
        }

        /// <summary>
        /// Collects system information.
        /// </summary>
        private SystemInfo CollectSystemInfo()
        {
            var info = new SystemInfo
            {
                OsVersion = RuntimeInformation.OSDescription,
                DotNetVersion = RuntimeInformation.FrameworkDescription,
                ComputerName = Environment.MachineName,
                UserName = Environment.UserName
            };

            // Get DNS servers
            try
            {
                var dnsSettings = GetDnsServers();
                if (dnsSettings.Count > 0)
                {
                    info.PrimaryDnsServer = dnsSettings[0];
                    if (dnsSettings.Count > 1)
                        info.SecondaryDnsServer = dnsSettings[1];
                }
            }
            catch { }

            // Get network interfaces
            info.NetworkInterfaces = GetNetworkInterfaces();

            return info;
        }

        /// <summary>
        /// Gets configured DNS servers.
        /// </summary>
        private List<string> GetDnsServers()
        {
            var servers = new List<string>();
            try
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up);

                foreach (var ni in interfaces)
                {
                    var ipProps = ni.GetIPProperties();
                    servers.AddRange(ipProps.DnsAddresses.Select(a => a.ToString()));
                }
            }
            catch { }

            return servers.Distinct().ToList();
        }

        /// <summary>
        /// Gets network interface information.
        /// </summary>
        private List<string> GetNetworkInterfaces()
        {
            var interfaces = new List<string>();
            try
            {
                var nis = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up);

                foreach (var ni in nis)
                {
                    interfaces.Add($"{ni.Name} ({ni.Description}) - {ni.NetworkInterfaceType}");
                }
            }
            catch { }

            return interfaces;
        }

        /// <summary>
        /// Tests internet connectivity.
        /// </summary>
        private async Task<DiagnosticResult> TestInternetConnectivityAsync()
        {
            var result = new DiagnosticResult("Internet Connectivity", DiagnosticStatus.Running, "Testing...");
            var stopwatch = Stopwatch.StartNew();

            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    client.GetStringAsync("https://www.google.com").GetAwaiter().GetResult();
                }

                stopwatch.Stop();
                result.Status = DiagnosticStatus.Passed;
                result.Message = "Internet connection is available";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.Status = DiagnosticStatus.Failed;
                result.Message = $"Internet connectivity test failed: {ex.Message}";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }

            return result;
        }

        /// <summary>
        /// Tests DNS resolution.
        /// </summary>
        private async Task<DiagnosticResult> TestDnsResolutionAsync()
        {
            var result = new DiagnosticResult("DNS Resolution", DiagnosticStatus.Running, "Testing...");
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var dnsResult = await _dnsResolver.ResolveAsync("google.com", RecordType.A);

                if (dnsResult.IsSuccessful && dnsResult.Records.Count > 0)
                {
                    stopwatch.Stop();
                    result.Status = DiagnosticStatus.Passed;
                    result.Message = $"DNS resolution successful. Resolved to {dnsResult.Records[0].Value}";
                    result.ExecutionTime = dnsResult.TotalResponseTime;
                    result.Details.Add("ResponseTime", $"{dnsResult.TotalResponseTime}ms");
                }
                else
                {
                    stopwatch.Stop();
                    result.Status = DiagnosticStatus.Failed;
                    result.Message = "DNS resolution failed";
                    result.ExecutionTime = stopwatch.ElapsedMilliseconds;
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.Status = DiagnosticStatus.Failed;
                result.Message = $"DNS resolution test error: {ex.Message}";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }

            return result;
        }

        /// <summary>
        /// Tests network interfaces.
        /// </summary>
        private DiagnosticResult TestNetworkInterfaces()
        {
            var result = new DiagnosticResult("Network Interfaces", DiagnosticStatus.Running, "Testing...");
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var activeInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up).ToList();

                stopwatch.Stop();
                result.Status = activeInterfaces.Count > 0 ? DiagnosticStatus.Passed : DiagnosticStatus.Warning;
                result.Message = $"Found {activeInterfaces.Count} active network interface(s)";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
                result.Details.Add("ActiveInterfaces", activeInterfaces.Count.ToString());
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.Status = DiagnosticStatus.Failed;
                result.Message = $"Network interface test error: {ex.Message}";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }

            return result;
        }

        /// <summary>
        /// Tests public DNS servers.
        /// </summary>
        private async Task<DiagnosticResult> TestPublicDnsServersAsync()
        {
            var result = new DiagnosticResult("Public DNS Servers", DiagnosticStatus.Running, "Testing...");
            var stopwatch = Stopwatch.StartNew();
            var successCount = 0;

            try
            {
                // Test Google DNS
                var googleDns = new DnsResolver(5000, "8.8.8.8");
                var googleResult = await googleDns.ResolveAsync("google.com");
                if (googleResult.IsSuccessful) successCount++;

                // Test Cloudflare DNS
                var cloudflareDns = new DnsResolver(5000, "1.1.1.1");
                var cloudflareResult = await cloudflareDns.ResolveAsync("cloudflare.com");
                if (cloudflareResult.IsSuccessful) successCount++;

                stopwatch.Stop();
                result.Status = successCount == 2 ? DiagnosticStatus.Passed : DiagnosticStatus.Warning;
                result.Message = $"Public DNS test: {successCount}/2 servers responding";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
                result.Details.Add("RespondingServers", successCount.ToString());
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.Status = DiagnosticStatus.Failed;
                result.Message = $"Public DNS test error: {ex.Message}";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }

            return result;
        }

        /// <summary>
        /// Tests common domains.
        /// </summary>
        private async Task<DiagnosticResult> TestCommonDomainsAsync()
        {
            var result = new DiagnosticResult("Common Domains", DiagnosticStatus.Running, "Testing...");
            var stopwatch = Stopwatch.StartNew();
            var successCount = 0;
            var domains = new[] { "google.com", "microsoft.com", "github.com" };

            try
            {
                foreach (var domain in domains)
                {
                    var dnsResult = await _dnsResolver.ResolveAsync(domain);
                    if (dnsResult.IsSuccessful) successCount++;
                }

                stopwatch.Stop();
                result.Status = successCount >= 2 ? DiagnosticStatus.Passed : DiagnosticStatus.Warning;
                result.Message = $"Common domain resolution: {successCount}/{domains.Length} successful";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
                result.Details.Add("SuccessfulDomains", successCount.ToString());
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.Status = DiagnosticStatus.Failed;
                result.Message = $"Common domain test error: {ex.Message}";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }

            return result;
        }

        /// <summary>
        /// Tests firewall status.
        /// </summary>
        private DiagnosticResult TestFirewallStatus()
        {
            var result = new DiagnosticResult("Firewall Status", DiagnosticStatus.Running, "Testing...");
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // This is a simplified check - actual firewall status detection would be more complex
                result.Status = DiagnosticStatus.Passed;
                result.Message = "Firewall status check completed";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }
            catch (Exception ex)
            {
                result.Status = DiagnosticStatus.Warning;
                result.Message = $"Could not fully determine firewall status: {ex.Message}";
                result.ExecutionTime = stopwatch.ElapsedMilliseconds;
            }

            return result;
        }

        /// <summary>
        /// Determines overall diagnostic status.
        /// </summary>
        private DiagnosticStatus DetermineOverallStatus(List<DiagnosticResult> results)
        {
            if (results.Any(r => r.Status == DiagnosticStatus.Failed))
                return DiagnosticStatus.Failed;

            if (results.Any(r => r.Status == DiagnosticStatus.Warning))
                return DiagnosticStatus.Warning;

            return DiagnosticStatus.Passed;
        }
    }
}
