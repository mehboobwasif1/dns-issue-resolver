using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using DnsIssueResolver.Models;

namespace DnsIssueResolver.Services
{
    public class DnsValidator
    {
        private readonly DnsResolver _resolver;

        public DnsValidator(DnsResolver resolver = null)
        {
            _resolver = resolver ?? new DnsResolver();
        }

        public async Task<ValidationResult> ValidateAsync(string domainName)
        {
            if (string.IsNullOrWhiteSpace(domainName))
                throw new ArgumentNullException(nameof(domainName));

            var result = new ValidationResult { Domain = domainName };
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var aRecords = await _resolver.ResolveAsync(domainName, RecordType.A);
                result.HasARecords = aRecords.IsSuccessful && aRecords.Records.Count > 0;
                if (result.HasARecords)
                    result.ARecords = aRecords.Records.Select(r => r.Value).ToList();

                var aaaaRecords = await _resolver.ResolveAsync(domainName, RecordType.AAAA);
                result.HasAAAARecords = aaaaRecords.IsSuccessful && aaaaRecords.Records.Count > 0;
                if (result.HasAAAARecords)
                    result.AAAARecords = aaaaRecords.Records.Select(r => r.Value).ToList();

                var mxRecords = await _resolver.ResolveAsync(domainName, RecordType.MX);
                result.HasMXRecords = mxRecords.IsSuccessful && mxRecords.Records.Count > 0;

                result.IsValid = result.HasARecords || result.HasAAAARecords;
                result.Issues = IdentifyIssues(result);
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.ErrorMessage = ex.Message;
                result.Issues.Add($"Validation error: {ex.Message}");
            }

            stopwatch.Stop();
            result.ValidationTime = stopwatch.ElapsedMilliseconds;
            return result;
        }

        private List<string> IdentifyIssues(ValidationResult result)
        {
            var issues = new List<string>();

            if (!result.HasARecords && !result.HasAAAARecords)
                issues.Add("No address records (A or AAAA) found. Domain may not be properly configured.");

            if (!result.HasMXRecords)
                issues.Add("No MX records found. Email delivery may not work for this domain.");

            if (result.ARecords != null && result.ARecords.Count > 1)
                issues.Add($"Multiple A records found ({result.ARecords.Count}). Ensure all are intended.");

            if (result.ARecords != null)
            {
                foreach (var ip in result.ARecords)
                {
                    if (IsPrivateIpAddress(ip))
                        issues.Add($"Private IP address detected: {ip}. This may not be accessible from the internet.");
                }
            }

            return issues;
        }

        private bool IsPrivateIpAddress(string ipAddress)
        {
            if (!IPAddress.TryParse(ipAddress, out var ip))
                return false;

            // Check loopback (127.x.x.x or ::1)
            if (IPAddress.IsLoopback(ip))
                return true;

            // Check link-local: 169.254.x.x (IPv4) or fe80::/10 (IPv6)
            var bytes = ip.GetAddressBytes();
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                // 10.x.x.x
                if (bytes[0] == 10) return true;
                // 172.16.x.x - 172.31.x.x
                if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
                // 192.168.x.x
                if (bytes[0] == 192 && bytes[1] == 168) return true;
                // 169.254.x.x (link-local)
                if (bytes[0] == 169 && bytes[1] == 254) return true;
            }
            else if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
            {
                // fe80::/10 link-local
                if (bytes[0] == 0xfe && (bytes[1] & 0xc0) == 0x80) return true;
                // fc00::/7 unique local
                if ((bytes[0] & 0xfe) == 0xfc) return true;
            }

            return false;
        }

        public async Task<DnsHealthCheck> CheckHealthAsync(string domainName)
        {
            var check = new DnsHealthCheck { Domain = domainName };
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var aQuery = await _resolver.ResolveAsync(domainName, RecordType.A);
                check.ResolutionTime = aQuery.TotalResponseTime;
                check.IsResolvable = aQuery.IsSuccessful;
                check.HasRedundancy = aQuery.Records.Count > 1;
                check.RecordsValid = ValidateRecordValues(aQuery.Records);
                check.HealthStatus = DetermineHealthStatus(check);
            }
            catch (Exception ex)
            {
                check.HealthStatus = HealthStatus.Unhealthy;
                check.ErrorMessage = ex.Message;
            }

            stopwatch.Stop();
            check.CheckTime = stopwatch.ElapsedMilliseconds;
            return check;
        }

        private bool ValidateRecordValues(List<DnsRecord> records)
        {
            return records != null && records.All(r => !string.IsNullOrWhiteSpace(r.Value));
        }

        private HealthStatus DetermineHealthStatus(DnsHealthCheck check)
        {
            if (!check.IsResolvable) return HealthStatus.Unhealthy;
            if (!check.HasRedundancy) return HealthStatus.Degraded;
            if (check.ResolutionTime > 1000) return HealthStatus.Degraded;
            return HealthStatus.Healthy;
        }
    }

    public class ValidationResult
    {
        public string Domain { get; set; }
        public bool IsValid { get; set; }
        public bool HasARecords { get; set; }
        public bool HasAAAARecords { get; set; }
        public bool HasMXRecords { get; set; }
        public List<string> ARecords { get; set; } = new();
        public List<string> AAAARecords { get; set; } = new();
        public List<string> Issues { get; set; } = new();
        public string ErrorMessage { get; set; }
        public long ValidationTime { get; set; }
    }

    public class DnsHealthCheck
    {
        public string Domain { get; set; }
        public bool IsResolvable { get; set; }
        public long ResolutionTime { get; set; }
        public bool HasRedundancy { get; set; }
        public bool RecordsValid { get; set; }
        public HealthStatus HealthStatus { get; set; }
        public long CheckTime { get; set; }
        public string ErrorMessage { get; set; }
    }

    public enum HealthStatus
    {
        Healthy,
        Degraded,
        Unhealthy
    }
}
