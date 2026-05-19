# DNS Issue Resolver — PowerShell Script

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-lightgrey)
![PowerShell](https://img.shields.io/badge/PowerShell-5.1%2B-blue)
![License](https://img.shields.io/badge/license-MIT-green)

A lightweight, zero-installation PowerShell tool for diagnosing and resolving DNS issues on Windows. No .NET runtime, no setup — just run and go.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Menu Options](#menu-options)
- [Screenshots](#screenshots)
- [Common DNS Errors & Fixes](#common-dns-errors--fixes)
- [Author](#author)
- [License](#license)

---

## Overview

DNS Issue Resolver is a PowerShell-based command-line tool designed to help users and IT professionals quickly diagnose DNS problems, validate domain configurations, run full network diagnostics, and export reports — all without installing any software.

It was built as a practical alternative to GUI-based DNS tools, offering the same functionality with zero overhead.

---

## Features

| Feature | Description |
|---|---|
| DNS Record Lookup | Resolve A, AAAA, MX, NS, TXT, and CNAME records |
| Domain Validation | Check if a domain is correctly configured |
| Full Diagnostics | Test system DNS, public DNS servers, and cache |
| Health Check | Score your domain's DNS health (0–100%) |
| Ping Test | Test reachability of any domain or IP |
| Traceroute | Trace the network path to a destination |
| Custom DNS Server Query | Test any domain against a specific DNS server |
| Export Reports | Save results to a timestamped `.txt` file |

---

## Requirements

- **OS:** Windows 10 or Windows 11
- **PowerShell:** Version 5.1 or later (pre-installed on Windows 10/11)
- **Internet connection** (for DNS lookups)
- **Administrator privileges** (recommended for full diagnostics)

---

## Installation

No installation required. Just download and run.

1. Download `DNS-Issue-Resolver.ps1`
2. Save it anywhere on your PC (e.g. `Desktop` or `C:\Tools\`)
3. First time only — allow PowerShell scripts to run:
   - Open **PowerShell as Administrator**
   - Run the following command and press `Y` when prompted:
   ```powershell
   Set-ExecutionPolicy RemoteSigned -Scope CurrentUser
   ```

---

## Usage

### Method 1 — Right-click (Easiest)
Right-click `DNS-Issue-Resolver.ps1` → **"Run with PowerShell"**

### Method 2 — From PowerShell
```powershell
cd "C:\path\to\script"
.\DNS-Issue-Resolver.ps1
```

### Method 3 — As Administrator (Recommended for full diagnostics)
- Press `Win` → type `PowerShell`
- Right-click → **"Run as Administrator"**
- Navigate to the script folder and run:
```powershell
.\DNS-Issue-Resolver.ps1
```

---

## Menu Options

Once running, you will see an interactive menu:

```
============================================
         DNS ISSUE RESOLVER v1.0
============================================

  [1] Resolve DNS Records (A, AAAA, MX, NS, TXT, CNAME)
  [2] Validate Domain DNS Configuration
  [3] Run Full DNS Diagnostics
  [4] DNS Health Check
  [5] Ping Test
  [6] Traceroute
  [7] Check DNS Server Response
  [8] Export Last Report to File
  [9] Exit
```

### Option 1 — Resolve DNS Records
Enter any domain name to look up all its DNS record types. Shows values, TTL, and record count.

**Example:**
```
Enter domain name: google.com
[A Records]
  Value : 142.250.185.46
  TTL   : 300s
[MX Records]
  Value : smtp.google.com (Priority: 10)
  TTL   : 3600s
```

### Option 2 — Validate Domain DNS Configuration
Checks whether a domain has correct A, AAAA, MX, and NS records. Flags any missing or misconfigured records.

### Option 3 — Run Full DNS Diagnostics
Performs a complete diagnostic including:
- Your configured DNS servers (from network adapter)
- Resolution tests against 4 major domains
- Response time tests against 5 public DNS servers (Google, Cloudflare, OpenDNS)
- Top 10 DNS cache entries

### Option 4 — DNS Health Check
Scores your domain's DNS health from 0–5 and reports status as:
- **Healthy** — All checks passed
- **Degraded** — Some issues detected
- **Unhealthy** — Critical issues found

### Option 5 — Ping Test
Standard ping to any domain or IP address to test reachability.

### Option 6 — Traceroute
Runs `tracert` to show every network hop between your PC and the destination.

### Option 7 — Check DNS Server Response
Query a specific DNS server (e.g. `8.8.8.8`) for a domain to compare results between servers.

**Example:**
```
Enter domain to test: example.com
Enter DNS server IP: 1.1.1.1
```

### Option 8 — Export Last Report
Saves the output from your last operation to a `.txt` file in the same folder:
```
DNS-Report-20260519-143022.txt
```

---

## Common DNS Errors & Fixes

| Error | Meaning | Fix |
|---|---|---|
| **11002** | DNS server did not respond | Flush DNS cache, switch to Google DNS (8.8.8.8) |
| **NXDOMAIN** | Domain does not exist | Check spelling, or domain may be internal/private |
| **Server failed** | DNS server returned an error | Try a different DNS server |
| **Timed out** | No response from DNS server | Check internet connection or firewall |
| **Non-authoritative** | Answer came from cache, not primary server | Flush cache and retry |

### Quick Fix Commands
Open Command Prompt as Administrator and run:
```
ipconfig /flushdns
ipconfig /registerdns
ipconfig /release
ipconfig /renew
netsh winsock reset
```
Then restart your PC.

---

## Author

**Mehboob Wasif**
- GitHub: [github.com/mehboobwasif1](https://github.com/mehboobwasif1)

---

## License

This project is licensed under the MIT License — you are free to use, modify, and distribute it.

```
MIT License
Copyright (c) 2026 Mehboob Wasif
Permission is hereby granted, free of charge, to any person obtaining a copy
of this software to deal in the Software without restriction.
```
