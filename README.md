# DNS Issue Resolver

A comprehensive Windows desktop application for diagnosing and resolving DNS-related issues. Built with .NET 6.0 and WPF for a modern, user-friendly interface.

## Features

- **DNS Resolution Lookup** - Query DNS records (A, AAAA, CNAME, MX, NS, TXT, SOA)
- **DNS Validation** - Verify DNS configurations and detect misconfigurations
- **Network Diagnostics** - Comprehensive network connectivity tests
- **Query History** - Track and manage previous DNS queries
- **Detailed Results** - View TTL, response time, and detailed record information
- **Export Functionality** - Save diagnostic reports

## System Requirements

- Windows 10 or later
- .NET 6.0 Runtime
- 50MB disk space
- Internet connection for DNS queries

## Installation

1. Download the latest release from the Releases page
2. Extract the files
3. Run `dns-issue-resolver.exe`

## Usage

### Basic DNS Lookup

1. Enter a domain name in the search field
2. Select the record type (A, AAAA, CNAME, MX, NS, TXT, SOA)
3. Click "Resolve" to query
4. View results including:
   - IP addresses
   - Response time
   - TTL (Time To Live)
   - Additional record details

### Run Diagnostics

1. Click "Diagnostics" tab
2. Click "Run Full Diagnostics"
3. View comprehensive network connectivity reports
4. Identify potential DNS configuration issues

### Query History

- View all previous queries
- Re-run any historical query
- Clear history as needed

## Configuration

Edit `appsettings.json` to customize:

```json
{
  "dns": {
    "primaryDns": "8.8.8.8",
    "secondaryDns": "8.8.4.4",
    "timeout": 5000
  },
  "application": {
    "maxHistoryItems": 100,
    "theme": "light"
  }
}
```

## Architecture

```
src/
├── Services/          # DNS resolution and diagnostics
├── Models/            # Data models and entities
├── Views/             # WPF UI components
└── Utils/             # Utility functions
```

## Building from Source

```bash
# Clone the repository
git clone https://github.com/mehboobwasif1/dns-issue-resolver.git
cd dns-issue-resolver

# Build the project
dotnet build

# Run the application
dotnet run

# Create release build
dotnet publish -c Release
```

## API Documentation

### DnsResolver Service

Resolves DNS queries for various record types:

```csharp
var resolver = new DnsResolver();
var results = await resolver.ResolveAsync("example.com", RecordType.A);
```

### DnsValidator Service

Validates DNS configurations:

```csharp
var validator = new DnsValidator();
var validation = await validator.ValidateAsync("example.com");
```

### DiagnosticService

Runs comprehensive network diagnostics:

```csharp
var diagnostic = new DiagnosticService();
var report = await diagnostic.RunDiagnosticsAsync();
```

## Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

## License

This project is licensed under the MIT License - see [LICENSE](LICENSE) file for details.

## Support

For issues, feature requests, or questions:

1. Check existing issues on GitHub
2. Create a new issue with detailed description
3. Include your DNS configuration if relevant

## Troubleshooting

### DNS Queries Timing Out

- Check your internet connection
- Verify DNS server settings in `appsettings.json`
- Try using public DNS servers (8.8.8.8, 8.8.4.4)

### Application Won't Start

- Ensure .NET 6.0 Runtime is installed
- Check Event Viewer for detailed error messages
- Run diagnostic mode: `dns-issue-resolver.exe --diagnostic`

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for version history and updates.

## Author

**Mehboob Wasif**
- GitHub: [@mehboobwasif1](https://github.com/mehboobwasif1)

---

**Last Updated:** 2026-05-18
