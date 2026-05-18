# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-05-18

### Added

- Initial release of DNS Issue Resolver
- DNS query resolution for multiple record types (A, AAAA, CNAME, MX, NS, TXT, SOA)
- DNS validation service for checking domain configurations
- Comprehensive network diagnostics system
- WPF-based graphical user interface
- Query history tracking and management
- Export functionality for diagnostic reports
- Health check for DNS resolution
- Support for custom DNS servers
- System information collection
- Network interface detection
- Public DNS server testing (Google, Cloudflare)
- Common domain resolution testing
- Real-time response time measurement
- TTL (Time To Live) information display
- Authoritative record detection
- Configuration file support (appsettings.json)
- Comprehensive error handling and logging
- Multi-threaded async operations
- Detailed documentation and examples

### Features

#### DNS Query Tab
- Enter domain name and select record type
- Retrieve detailed DNS records with response times
- View query results with TTL and server information
- Track query history with timestamps
- Export query results to file
- Clear query history

#### DNS Validation Tab
- Validate DNS configurations for domains
- Identify common DNS issues
- Check for private IP addresses in public domains
- Verify presence of required record types
- DNS health check with status indicators

#### Diagnostics Tab
- Run comprehensive network diagnostics
- Test internet connectivity
- Verify DNS resolution capability
- Check network interfaces
- Test public DNS servers
- Verify common domain accessibility
- Collect system information
- Generate detailed diagnostic reports

#### About Tab
- Display application information
- Show system requirements
- List key features

### Technical Details

- Built with .NET 6.0 and WPF
- Async/await pattern for responsive UI
- Modular service architecture
- Configurable timeout and DNS server settings
- Comprehensive error handling
- Performance monitoring with stopwatch timing
- Support for both IPv4 and IPv6

## Future Roadmap

### Planned Features
- Custom DNS record type support
- Batch domain processing
- Scheduled diagnostics
- Enhanced visualization of DNS records
- DNSSEC validation
- Reverse DNS lookup
- DNS propagation checker
- Detailed logging and debugging mode
- Unit tests and integration tests
- Portable executable version
- Command-line interface

### Potential Improvements
- Performance optimization for bulk queries
- Caching mechanism for frequently queried domains
- Multi-language support
- Theme customization
- Advanced filtering in query history
- DNS record comparison tool
- Regex pattern matching for results

---

## Versioning

This project uses [Semantic Versioning](https://semver.org/):
- MAJOR version for incompatible API changes
- MINOR version for new functionality in a backwards compatible manner
- PATCH version for backwards compatible bug fixes

## Reporting Issues

Please report issues on GitHub with:
- Detailed description
- Steps to reproduce
- System information
- Expected vs actual behavior

## Credits

Developed by **Mehboob Wasif**
Repository: https://github.com/mehboobwasif1/dns-issue-resolver
