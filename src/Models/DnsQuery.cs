using System;
using System.Collections.Generic;

namespace DnsIssueResolver.Models
{
    /// <summary>
    /// Represents a DNS query request.
    /// </summary>
    public class DnsQuery
    {
        /// <summary>
        /// Gets or sets the domain name to query.
        /// </summary>
        public string DomainName { get; set; }

        /// <summary>
        /// Gets or sets the record type to query.
        /// </summary>
        public RecordType RecordType { get; set; }

        /// <summary>
        /// Gets or sets the DNS server to query. If null, uses system default.
        /// </summary>
        public string DnsServer { get; set; }

        /// <summary>
        /// Gets or sets the query timeout in milliseconds.
        /// </summary>
        public int Timeout { get; set; }

        /// <summary>
        /// Gets or sets the query timestamp.
        /// </summary>
        public DateTime QueryTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to use recursive resolution.
        /// </summary>
        public bool UseRecursion { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DnsQuery"/> class.
        /// </summary>
        public DnsQuery()
        {
            QueryTime = DateTime.UtcNow;
            Timeout = 5000;
            UseRecursion = true;
            RecordType = RecordType.A;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DnsQuery"/> class with parameters.
        /// </summary>
        public DnsQuery(string domainName, RecordType recordType = RecordType.A, string dnsServer = null, int timeout = 5000)
        {
            DomainName = domainName;
            RecordType = recordType;
            DnsServer = dnsServer;
            Timeout = timeout;
            QueryTime = DateTime.UtcNow;
            UseRecursion = true;
        }

        /// <summary>
        /// Returns a string representation of the DNS query.
        /// </summary>
        public override string ToString()
        {
            return $"Query: {DomainName} ({RecordType}) via {DnsServer ?? "System DNS"}";
        }
    }

    /// <summary>
    /// Represents the result of a DNS query.
    /// </summary>
    public class DnsQueryResult
    {
        /// <summary>
        /// Gets or sets the original query.
        /// </summary>
        public DnsQuery Query { get; set; }

        /// <summary>
        /// Gets or sets the list of DNS records returned.
        /// </summary>
        public List<DnsRecord> Records { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the query was successful.
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Gets or sets the error message if the query failed.
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the total response time in milliseconds.
        /// </summary>
        public long TotalResponseTime { get; set; }

        /// <summary>
        /// Gets or sets the query completion time.
        /// </summary>
        public DateTime CompletionTime { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DnsQueryResult"/> class.
        /// </summary>
        public DnsQueryResult()
        {
            Records = new List<DnsRecord>();
            IsSuccessful = false;
            CompletionTime = DateTime.UtcNow;
        }

        /// <summary>
        /// Returns a string representation of the query result.
        /// </summary>
        public override string ToString()
        {
            if (IsSuccessful)
                return $"Success: {Records.Count} record(s) returned in {TotalResponseTime}ms";
            else
                return $"Failed: {ErrorMessage}";
        }
    }
}
