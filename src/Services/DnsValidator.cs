using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using DnsIssueResolver.Models;

namespace DnsIssueResolver.Services
{
    /// <summary>
    /// Service for validating DNS configurations and records.
    /// </summary>
    public class DnsValidator
    {
        private readonly DnsResolver _resolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="DnsValidator"/> class.
        /// </summary>
        public DnsValidator(DnsResolver resolver = null)
        {
            _resolver = resolver ?? new DnsResolver();
        }

        /// <summary>
        /// Validates DNS records for a domain.
        /// </summary>
        /// <param name="domainName">The domain name to validate.</param>
        /// <returns>A validation result.</returns>
        public async Task<ValidationResult> ValidateAsync(string domainName)
        {
            if (string.IsNullOrWhiteSpace(domainName))
                throw new ArgumentNullException(nameof(domainName));

            var result = new ValidationResult { Domain = domainName };
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Check A records
                var aRecords = await _resolver.ResolveAsync(domainName, RecordType.A);
                result.HasARecords = aRecords.IsSuccessful && aRecords.Records.Count > 0;
                if (result.HasARecords)
                {
                    result.ARecords = aRecords.Records.Select(r => r.Value).ToList();
                }

                // Check AAAA records
                var aaaaRecords = await _resolver.ResolveAsync(domainName, RecordType.AAAA);
                result.HasAAAARecords = aaaaRecords.IsSuccessful && aaaaRecords.Records.Count > 0;
                if (result.HasAAAARecords)
                {
                    result.AAAARecords = aaaaRecords.Records.Select(r => r.Value).ToList();
                }

                // Check MX records
                var mxRecords = await _resolver.ResolveAsync(domainName, RecordType.MX);
                result.HasMXRecords = mxRecords.IsSuccessful && mxRecords.Records.Count > 0;

                // Validate configuration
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

        /// <summary>
        /// Identifies DNS configuration issues.
        /// </summary>
        private List<string> IdentifyIssues(ValidationResult result)
        {
            var issues = new List<string>();

            if (!result.HasARecords && !result.HasAAAARecords)
            {
                issues.Add("No address records (A or AAAA) found. Domain may not be properly configured.");
            }

            if (!result.HasMXRecords)
            {
                issues.Add("No MX records found. Email delivery may not work for this domain.");
            }

            if (result.ARecords != null && result.ARecords.Count > 1)
            {
                issues.Add($"Multiple A records found ({result.ARecords.Count}). Ensure all are intended.");
            }

            // Check for private IP addresses in public domain
            if (result.ARecords != null)
            {
                foreach (var ip in result.ARecords)
                {
                    if (IsPrivateIpAddress(ip))
                    {
                        issues.Add($"Private IP address detected: {ip}. This may not be accessible from the internet.");
                    }
                }
            }

            return issues;
        }

        /// <summary>
        /// Checks if an IP address is private.
        /// </summary>
        private bool IsPrivateIpAddress(string ipAddress)
        {
            if (IPAddress.TryParse(ipAddress, out var ip))
            {
                if (ip.IsLoopback) return true;
                if (ip.IsPrivate) return true;
                if (ip.IsLinkLocal) return true;
            }
            return false;
        }

        /// <summary>
        /// Performs comprehensive DNS health check.
        /// </summary>
        public async Task<DnsHealthCheck> CheckHealthAsync(string domainName)
        {
            var check = new DnsHealthCheck { Domain = domainName };
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Check resolution time
                var aQuery = await _resolver.ResolveAsync(domainName, RecordType.A);
                check.ResolutionTime = aQuery.TotalResponseTime;
                check.IsResolvable = aQuery.IsSuccessful;

                // Check for redundancy
                check.HasRedundancy = aQuery.Records.Count > 1;

                // Check record validity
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

        /// <summary>
        /// Validates record values.
        /// </summary>
        private bool ValidateRecordValues(List<DnsRecord> records)
        {
            return records != null && records.All(r => !string.IsNullOrWhiteSpace(r.Value));
        }

        /// <summary>
        /// Determines overall health status.
        /// </summary>
        private HealthStatus DetermineHealthStatus(DnsHealthCheck check)
        {
            if (!check.IsResolvable)
                return HealthStatus.Unhealthy;

            if (!check.HasRedundancy)
                return HealthStatus.Degraded;

            if (check.ResolutionTime > 1000)
                return HealthStatus.Degraded;

            return HealthStatus.Healthy;
        }
    }

    /// <summary>
    /// Represents the result of DNS validation.
    /// </summary>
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

    /// <summary>
    /// Represents DNS health check result.
    /// </summary>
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

    /// <summary>
    /// Enumeration of health statuses.
    /// </summary>
    public enum HealthStatus
    {
        Healthy,
        Degraded,
        Unhealthy
    }
}
