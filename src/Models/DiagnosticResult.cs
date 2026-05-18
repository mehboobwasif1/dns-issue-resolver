using System;
using System.Collections.Generic;

namespace DnsIssueResolver.Models
{
    /// <summary>
    /// Represents the result of a diagnostic test.
    /// </summary>
    public class DiagnosticResult
    {
        /// <summary>
        /// Gets or sets the test name.
        /// </summary>
        public string TestName { get; set; }

        /// <summary>
        /// Gets or sets the test status.
        /// </summary>
        public DiagnosticStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the test message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the test execution time in milliseconds.
        /// </summary>
        public long ExecutionTime { get; set; }

        /// <summary>
        /// Gets or sets the test execution timestamp.
        /// </summary>
        public DateTime ExecutionTime_Stamp { get; set; }

        /// <summary>
        /// Gets or sets additional details.
        /// </summary>
        public Dictionary<string, string> Details { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagnosticResult"/> class.
        /// </summary>
        public DiagnosticResult()
        {
            Details = new Dictionary<string, string>();
            ExecutionTime_Stamp = DateTime.UtcNow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagnosticResult"/> class with parameters.
        /// </summary>
        public DiagnosticResult(string testName, DiagnosticStatus status, string message)
        {
            TestName = testName;
            Status = status;
            Message = message;
            Details = new Dictionary<string, string>();
            ExecutionTime_Stamp = DateTime.UtcNow;
        }

        /// <summary>
        /// Returns a string representation of the diagnostic result.
        /// </summary>
        public override string ToString()
        {
            return $"[{Status}] {TestName}: {Message} ({ExecutionTime}ms)";
        }
    }

    /// <summary>
    /// Enumeration of diagnostic test statuses.
    /// </summary>
    public enum DiagnosticStatus
    {
        /// <summary>Test passed</summary>
        Passed,

        /// <summary>Test failed</summary>
        Failed,

        /// <summary>Test encountered a warning</summary>
        Warning,

        /// <summary>Test is in progress</summary>
        Running,

        /// <summary>Test was skipped</summary>
        Skipped
    }

    /// <summary>
    /// Represents a comprehensive diagnostic report.
    /// </summary>
    public class DiagnosticReport
    {
        /// <summary>
        /// Gets or sets the report ID.
        /// </summary>
        public string ReportId { get; set; }

        /// <summary>
        /// Gets or sets the report generation timestamp.
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        /// <summary>
        /// Gets or sets the list of diagnostic results.
        /// </summary>
        public List<DiagnosticResult> Results { get; set; }

        /// <summary>
        /// Gets or sets the overall status.
        /// </summary>
        public DiagnosticStatus OverallStatus { get; set; }

        /// <summary>
        /// Gets or sets system information.
        /// </summary>
        public SystemInfo SystemInfo { get; set; }

        /// <summary>
        /// Gets or sets the total execution time in milliseconds.
        /// </summary>
        public long TotalExecutionTime { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DiagnosticReport"/> class.
        /// </summary>
        public DiagnosticReport()
        {
            ReportId = Guid.NewGuid().ToString();
            GeneratedAt = DateTime.UtcNow;
            Results = new List<DiagnosticResult>();
            SystemInfo = new SystemInfo();
            OverallStatus = DiagnosticStatus.Running;
        }
    }

    /// <summary>
    /// Represents system information for diagnostics.
    /// </summary>
    public class SystemInfo
    {
        /// <summary>
        /// Gets or sets the OS version.
        /// </summary>
        public string OsVersion { get; set; }

        /// <summary>
        /// Gets or sets the .NET version.
        /// </summary>
        public string DotNetVersion { get; set; }

        /// <summary>
        /// Gets or sets the computer name.
        /// </summary>
        public string ComputerName { get; set; }

        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the primary DNS server.
        /// </summary>
        public string PrimaryDnsServer { get; set; }

        /// <summary>
        /// Gets or sets the secondary DNS server.
        /// </summary>
        public string SecondaryDnsServer { get; set; }

        /// <summary>
        /// Gets or sets the network interface information.
        /// </summary>
        public List<string> NetworkInterfaces { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemInfo"/> class.
        /// </summary>
        public SystemInfo()
        {
            NetworkInterfaces = new List<string>();
        }
    }
}
