using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace DNSErrorResolver.Services
{
    public class DiagnosticsService
    {
        private readonly DNSService _dnsService;

        public DiagnosticsService()
        {
            _dnsService = new DNSService();
        }

        public async Task<DiagnosticReport> RunFullDiagnostics()
        {
            var report = new DiagnosticReport
            {
                Timestamp = DateTime.Now
            };

            report.InternetConnected = await _dnsService.TestInternetConnectivity();
            report.DNSServerStatus = await _dnsService.TestAllDNSServers();
            report.NetworkAdapters = GetNetworkAdaptersInfo();
            report.FirewallEnabled = IsFirewallEnabled();
            report.SystemInfo = GetSystemInfo();
            report.Recommendations = GenerateRecommendations(report);

            return report;
        }

        private List<NetworkAdapterInfo> GetNetworkAdaptersInfo()
        {
            var adapters = new List<NetworkAdapterInfo>();

            try
            {
                foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    var ipProps = adapter.GetIPProperties();
                    adapters.Add(new NetworkAdapterInfo
                    {
                        Name = adapter.Name,
                        Status = adapter.OperationalStatus.ToString(),
                        IPAddress = ipProps.UnicastAddresses.FirstOrDefault()?.Address.ToString(),
                        DNS = string.Join(", ", ipProps.DnsAddresses.Select(d => d.ToString()))
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting network adapters: {ex.Message}");
            }

            return adapters;
        }

        private bool IsFirewallEnabled()
        {
            try
            {
                var process = new ProcessStartInfo()
                {
                    FileName = "netsh",
                    Arguments = "advfirewall show allprofiles",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var proc = Process.Start(process))
                {
                    var output = proc?.StandardOutput.ReadToEnd();
                    return output?.Contains("State   ON") ?? false;
                }
            }
            catch
            {
                return false;
            }
        }

        private SystemInfoModel GetSystemInfo()
        {
            return new SystemInfoModel
            {
                OSVersion = Environment.OSVersion.ToString(),
                ProcessorCount = Environment.ProcessorCount,
                TotalMemory = GC.GetTotalMemory(false) / (1024 * 1024) + " MB",
                MachineName = Environment.MachineName,
                UserName = Environment.UserName,
                IsAdministrator = IsRunningAsAdmin()
            };
        }

        private bool IsRunningAsAdmin()
        {
            try
            {
                var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
                var principal = new System.Security.Principal.WindowsPrincipal(identity);
                return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }

        private List<string> GenerateRecommendations(DiagnosticReport report)
        {
            var recommendations = new List<string>();

            if (!report.InternetConnected)
                recommendations.Add("No internet connection detected. Check your network cable or WiFi.");

            if (report.DNSServerStatus?.All(d => !d.IsReachable) ?? false)
                recommendations.Add("All DNS servers are unreachable. Your network may be blocking DNS queries.");

            if (report.FirewallEnabled)
                recommendations.Add("Windows Firewall is enabled. Ensure it's not blocking DNS (port 53).");

            if (!report.SystemInfo?.IsAdministrator ?? false)
                recommendations.Add("Run this application as Administrator for full diagnostics and repair capabilities.");

            if ((report.NetworkAdapters?.Count ?? 0) == 0)
                recommendations.Add("No active network adapters found. Check your network configuration.");

            if (recommendations.Count == 0)
                recommendations.Add("Your system appears to be configured correctly. Try clearing your DNS cache.");

            return recommendations;
        }
    }

    public class DiagnosticReport
    {
        public DateTime Timestamp { get; set; }
        public bool InternetConnected { get; set; }
        public List<DNSServerStatus>? DNSServerStatus { get; set; }
        public List<NetworkAdapterInfo>? NetworkAdapters { get; set; }
        public bool FirewallEnabled { get; set; }
        public SystemInfoModel? SystemInfo { get; set; }
        public List<string>? Recommendations { get; set; }
    }

    public class NetworkAdapterInfo
    {
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? IPAddress { get; set; }
        public string? DNS { get; set; }
    }

    public class SystemInfoModel
    {
        public string? OSVersion { get; set; }
        public int ProcessorCount { get; set; }
        public string? TotalMemory { get; set; }
        public string? MachineName { get; set; }
        public string? UserName { get; set; }
        public bool IsAdministrator { get; set; }
    }
}
