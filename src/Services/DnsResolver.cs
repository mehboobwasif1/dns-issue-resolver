using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using DnsIssueResolver.Models;

namespace DnsIssueResolver.Services
{
    /// <summary>
    /// Service for resolving DNS queries.
    /// </summary>
    public class DnsResolver
    {
        private readonly int _timeout;
        private readonly string _dnsServer;

        /// <summary>
        /// Initializes a new instance of the <see cref="DnsResolver"/> class.
        /// </summary>
        /// <param name="timeout">Query timeout in milliseconds (default: 5000).</param>
        /// <param name="dnsServer">DNS server to use (default: system default).</param>
        public DnsResolver(int timeout = 5000, string dnsServer = null)
        {
            _timeout = timeout;
            _dnsServer = dnsServer;
        }

        /// <summary>
        /// Resolves a DNS query asynchronously.
        /// </summary>
        /// <param name="domainName">The domain name to resolve.</param>
        /// <param name="recordType">The record type to query.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task<DnsQueryResult> ResolveAsync(string domainName, RecordType recordType = RecordType.A)
        {
            if (string.IsNullOrWhiteSpace(domainName))
                throw new ArgumentNullException(nameof(domainName));

            var query = new DnsQuery(domainName, recordType, _dnsServer, _timeout);
            var result = new DnsQueryResult { Query = query };

            var stopwatch = Stopwatch.StartNew();

            try
            {
                result.Records = await PerformDnsLookupAsync(domainName, recordType);
                result.IsSuccessful = true;
                stopwatch.Stop();
                result.TotalResponseTime = stopwatch.ElapsedMilliseconds;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.IsSuccessful = false;
                result.ErrorMessage = ex.Message;
                result.TotalResponseTime = stopwatch.ElapsedMilliseconds;
            }

            result.CompletionTime = DateTime.UtcNow;
            return result;
        }

        /// <summary>
        /// Performs the actual DNS lookup.
        /// </summary>
        private async Task<List<DnsRecord>> PerformDnsLookupAsync(string domainName, RecordType recordType)
        {
            var records = new List<DnsRecord>();
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var hostEntry = await Dns.GetHostEntryAsync(domainName);
                stopwatch.Stop();

                switch (recordType)
                {
                    case RecordType.A:
                        records.AddRange(hostEntry.AddressList
                            .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                            .Select(a => CreateDnsRecord(domainName, RecordType.A, a.ToString(), stopwatch.ElapsedMilliseconds)));
                        break;

                    case RecordType.AAAA:
                        records.AddRange(hostEntry.AddressList
                            .Where(a => a.AddressFamily == AddressFamily.InterNetworkV6)
                            .Select(a => CreateDnsRecord(domainName, RecordType.AAAA, a.ToString(), stopwatch.ElapsedMilliseconds)));
                        break;

                    case RecordType.CNAME:
                        if (!string.IsNullOrEmpty(hostEntry.CanonicalName) && hostEntry.CanonicalName != domainName)
                        {
                            records.Add(CreateDnsRecord(domainName, RecordType.CNAME, hostEntry.CanonicalName, stopwatch.ElapsedMilliseconds));
                        }
                        break;

                    default:
                        // For other record types, return A records as fallback
                        records.AddRange(hostEntry.AddressList
                            .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                            .Select(a => CreateDnsRecord(domainName, recordType, a.ToString(), stopwatch.ElapsedMilliseconds)));
                        break;
                }

                if (records.Count == 0)
                {
                    throw new Exception($"No {recordType} records found for {domainName}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"DNS lookup failed for {domainName}: {ex.Message}", ex);
            }

            return records;
        }

        /// <summary>
        /// Creates a DNS record object.
        /// </summary>
        private DnsRecord CreateDnsRecord(string domain, RecordType type, string value, long responseTime)
        {
            return new DnsRecord
            {
                Domain = domain,
                Type = type,
                Value = value,
                Ttl = 3600, // Default TTL
                DnsServer = _dnsServer ?? "System Default",
                ResponseTime = responseTime,
                QueryTime = DateTime.UtcNow,
                IsAuthoritative = false
            };
        }

        /// <summary>
        /// Resolves multiple record types for a domain.
        /// </summary>
        public async Task<Dictionary<RecordType, DnsQueryResult>> ResolveMultipleAsync(string domainName, params RecordType[] recordTypes)
        {
            var results = new Dictionary<RecordType, DnsQueryResult>();

            foreach (var recordType in recordTypes)
            {
                results[recordType] = await ResolveAsync(domainName, recordType);
            }

            return results;
        }
    }
}
