using System;

namespace DnsIssueResolver.Models
{
    /// <summary>
    /// Represents a DNS record with all relevant information.
    /// </summary>
    public class DnsRecord
    {
        /// <summary>
        /// Gets or sets the domain name.
        /// </summary>
        public string Domain { get; set; }

        /// <summary>
        /// Gets or sets the record type (A, AAAA, CNAME, MX, NS, TXT, SOA).
        /// </summary>
        public RecordType Type { get; set; }

        /// <summary>
        /// Gets or sets the record value (IP address, hostname, etc.).
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the Time To Live in seconds.
        /// </summary>
        public uint Ttl { get; set; }

        /// <summary>
        /// Gets or sets the DNS server that provided this record.
        /// </summary>
        public string DnsServer { get; set; }

        /// <summary>
        /// Gets or sets the response time in milliseconds.
        /// </summary>
        public long ResponseTime { get; set; }

        /// <summary>
        /// Gets or sets the query timestamp.
        /// </summary>
        public DateTime QueryTime { get; set; }

        /// <summary>
        /// Gets or sets additional record information.
        /// </summary>
        public string AdditionalInfo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the record is authoritative.
        /// </summary>
        public bool IsAuthoritative { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DnsRecord"/> class.
        /// </summary>
        public DnsRecord()
        {
            QueryTime = DateTime.UtcNow;
            IsAuthoritative = false;
        }

        /// <summary>
        /// Returns a string representation of the DNS record.
        /// </summary>
        public override string ToString()
        {
            return $"{Domain} ({Type}): {Value} [TTL: {Ttl}s, Response: {ResponseTime}ms]";
        }
    }

    /// <summary>
    /// Enumeration of supported DNS record types.
    /// </summary>
    public enum RecordType
    {
        /// <summary>IPv4 Address Record</summary>
        A,

        /// <summary>IPv6 Address Record</summary>
        AAAA,

        /// <summary>Canonical Name Record</summary>
        CNAME,

        /// <summary>Mail Exchange Record</summary>
        MX,

        /// <summary>Name Server Record</summary>
        NS,

        /// <summary>Text Record</summary>
        TXT,

        /// <summary>Start of Authority Record</summary>
        SOA,

        /// <summary>Service Record</summary>
        SRV,

        /// <summary>Pointer Record</summary>
        PTR
    }
}
