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
    public class DnsResolver
    {
        private readonly int _timeout;
        private readonly string _dnsServer;

        public DnsResolver(int timeout = 5000, string dnsServer = null)
        {
            _timeout = timeout;
            _dnsServer = dnsServer;
        }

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
                        // IPHostEntry.HostName holds the canonical name returned by the DNS server
                        var canonical = hostEntry.HostName;
                        if (!string.IsNullOrEmpty(canonical) && !canonical.Equals(domainName, StringComparison.OrdinalIgnoreCase))
                        {
                            records.Add(CreateDnsRecord(domainName, RecordType.CNAME, canonical, stopwatch.ElapsedMilliseconds));
                        }
                        else
                        {
                            // No distinct CNAME — return A records as fallback
                            records.AddRange(hostEntry.AddressList
                                .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                                .Select(a => CreateDnsRecord(domainName, RecordType.CNAME, a.ToString(), stopwatch.ElapsedMilliseconds)));
                        }
                        break;

                    default:
                        records.AddRange(hostEntry.AddressList
                            .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                            .Select(a => CreateDnsRecord(domainName, recordType, a.ToString(), stopwatch.ElapsedMilliseconds)));
                        break;
                }

                if (records.Count == 0)
                    throw new Exception($"No {recordType} records found for {domainName}");
            }
            catch (Exception ex)
            {
                throw new Exception($"DNS lookup failed for {domainName}: {ex.Message}", ex);
            }

            return records;
        }

        private DnsRecord CreateDnsRecord(string domain, RecordType type, string value, long responseTime)
        {
            return new DnsRecord
            {
                Domain = domain,
                Type = type,
                Value = value,
                Ttl = 3600,
                DnsServer = _dnsServer ?? "System Default",
                ResponseTime = responseTime,
                QueryTime = DateTime.UtcNow,
                IsAuthoritative = false
            };
        }

        public async Task<Dictionary<RecordType, DnsQueryResult>> ResolveMultipleAsync(string domainName, params RecordType[] recordTypes)
        {
            var results = new Dictionary<RecordType, DnsQueryResult>();
            foreach (var recordType in recordTypes)
                results[recordType] = await ResolveAsync(domainName, recordType);
            return results;
        }
    }
}
