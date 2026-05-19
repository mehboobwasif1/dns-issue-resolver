# ============================================================
#  DNS Issue Resolver - PowerShell Script
#  Author: Mehboob Wasif
#  Version: 1.0.0
# ============================================================

function Show-Menu {
    Clear-Host
    Write-Host "============================================" -ForegroundColor Cyan
    Write-Host "         DNS ISSUE RESOLVER v1.0           " -ForegroundColor Cyan
    Write-Host "============================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "  [1] Resolve DNS Records (A, AAAA, MX, NS, TXT, CNAME)" -ForegroundColor White
    Write-Host "  [2] Validate Domain DNS Configuration" -ForegroundColor White
    Write-Host "  [3] Run Full DNS Diagnostics" -ForegroundColor White
    Write-Host "  [4] DNS Health Check" -ForegroundColor White
    Write-Host "  [5] Ping Test" -ForegroundColor White
    Write-Host "  [6] Traceroute" -ForegroundColor White
    Write-Host "  [7] Check DNS Server Response" -ForegroundColor White
    Write-Host "  [8] Export Last Report to File" -ForegroundColor White
    Write-Host "  [9] Exit" -ForegroundColor White
    Write-Host ""
    Write-Host "============================================" -ForegroundColor Cyan
}

$global:LastReport = ""

function Resolve-DnsRecords {
    $domain = Read-Host "Enter domain name (e.g. google.com)"
    if ([string]::IsNullOrWhiteSpace($domain)) {
        Write-Host "Domain cannot be empty." -ForegroundColor Red
        return
    }

    Write-Host ""
    Write-Host "Resolving DNS records for: $domain" -ForegroundColor Yellow
    Write-Host ("-" * 50) -ForegroundColor Gray

    $report = "DNS Records for: $domain`n" + ("-" * 50) + "`n"

    $types = @("A", "AAAA", "MX", "NS", "TXT", "CNAME")
    foreach ($type in $types) {
        try {
            $results = Resolve-DnsName -Name $domain -Type $type -ErrorAction Stop
            Write-Host ""
            Write-Host "[$type Records]" -ForegroundColor Green
            $report += "`n[$type Records]`n"
            foreach ($r in $results) {
                $val = if ($r.IPAddress) { $r.IPAddress }
                       elseif ($r.NameHost) { $r.NameHost }
                       elseif ($r.NameExchange) { "$($r.NameExchange) (Priority: $($r.Preference))" }
                       elseif ($r.Strings) { $r.Strings -join " " }
                       elseif ($r.NameHost) { $r.NameHost }
                       else { $r.Name }
                Write-Host "  Value : $val" -ForegroundColor White
                Write-Host "  TTL   : $($r.TTL)s" -ForegroundColor Gray
                $report += "  Value: $val | TTL: $($r.TTL)s`n"
            }
        } catch {
            Write-Host ""
            Write-Host "[$type Records]" -ForegroundColor DarkGray
            Write-Host "  No records found or error: $($_.Exception.Message)" -ForegroundColor DarkGray
            $report += "`n[$type Records]`n  Not found`n"
        }
    }

    $global:LastReport = $report
    Write-Host ""
    Write-Host "Done." -ForegroundColor Green
}

function Validate-Domain {
    $domain = Read-Host "Enter domain to validate (e.g. google.com)"
    if ([string]::IsNullOrWhiteSpace($domain)) { return }

    Write-Host ""
    Write-Host "Validating DNS for: $domain" -ForegroundColor Yellow
    Write-Host ("-" * 50) -ForegroundColor Gray

    $report = "DNS Validation for: $domain`n" + ("-" * 50) + "`n"
    $issues = @()

    # A Records
    try {
        $a = Resolve-DnsName -Name $domain -Type A -ErrorAction Stop
        Write-Host "[OK] A records found: $($a.IPAddress -join ', ')" -ForegroundColor Green
        $report += "[OK] A Records: $($a.IPAddress -join ', ')`n"
    } catch {
        Write-Host "[FAIL] No A records found" -ForegroundColor Red
        $report += "[FAIL] No A records found`n"
        $issues += "No A records - domain may not resolve for IPv4"
    }

    # AAAA Records
    try {
        $aaaa = Resolve-DnsName -Name $domain -Type AAAA -ErrorAction Stop
        Write-Host "[OK] AAAA records found (IPv6)" -ForegroundColor Green
        $report += "[OK] AAAA Records found`n"
    } catch {
        Write-Host "[WARN] No AAAA records (IPv6 not configured)" -ForegroundColor Yellow
        $report += "[WARN] No AAAA records`n"
    }

    # MX Records
    try {
        $mx = Resolve-DnsName -Name $domain -Type MX -ErrorAction Stop
        Write-Host "[OK] MX records found: $($mx.NameExchange -join ', ')" -ForegroundColor Green
        $report += "[OK] MX Records: $($mx.NameExchange -join ', ')`n"
    } catch {
        Write-Host "[WARN] No MX records - email may not work" -ForegroundColor Yellow
        $report += "[WARN] No MX records`n"
        $issues += "No MX records - email delivery may fail"
    }

    # NS Records
    try {
        $ns = Resolve-DnsName -Name $domain -Type NS -ErrorAction Stop
        Write-Host "[OK] NS records found: $($ns.NameHost -join ', ')" -ForegroundColor Green
        $report += "[OK] NS Records: $($ns.NameHost -join ', ')`n"
    } catch {
        Write-Host "[FAIL] No NS records found" -ForegroundColor Red
        $report += "[FAIL] No NS records`n"
        $issues += "No NS records found - DNS delegation may be broken"
    }

    Write-Host ""
    if ($issues.Count -eq 0) {
        Write-Host "Result: Domain DNS looks healthy!" -ForegroundColor Green
        $report += "`nResult: Healthy`n"
    } else {
        Write-Host "Issues Found:" -ForegroundColor Red
        $report += "`nIssues Found:`n"
        foreach ($issue in $issues) {
            Write-Host "  * $issue" -ForegroundColor Red
            $report += "  * $issue`n"
        }
    }

    $global:LastReport = $report
}

function Run-Diagnostics {
    Write-Host ""
    Write-Host "Running Full DNS Diagnostics..." -ForegroundColor Yellow
    Write-Host ("-" * 50) -ForegroundColor Gray

    $report = "Full DNS Diagnostics`n" + ("=" * 50) + "`n"
    $report += "Date: $(Get-Date)`n"
    $report += "Computer: $env:COMPUTERNAME | User: $env:USERNAME`n`n"

    # System DNS Servers
    Write-Host "[1] Checking configured DNS servers..." -ForegroundColor Cyan
    $adapters = Get-DnsClientServerAddress -AddressFamily IPv4 | Where-Object { $_.ServerAddresses.Count -gt 0 }
    $report += "[DNS Servers]`n"
    foreach ($a in $adapters) {
        Write-Host "  Interface: $($a.InterfaceAlias) -> $($a.ServerAddresses -join ', ')" -ForegroundColor White
        $report += "  $($a.InterfaceAlias): $($a.ServerAddresses -join ', ')`n"
    }

    # Test common domains
    Write-Host ""
    Write-Host "[2] Testing resolution of common domains..." -ForegroundColor Cyan
    $report += "`n[Resolution Tests]`n"
    $testDomains = @("google.com", "cloudflare.com", "github.com", "microsoft.com")
    foreach ($d in $testDomains) {
        try {
            $sw = [System.Diagnostics.Stopwatch]::StartNew()
            $r = Resolve-DnsName -Name $d -Type A -ErrorAction Stop
            $sw.Stop()
            Write-Host "  [OK] $d -> $($r[0].IPAddress) ($($sw.ElapsedMilliseconds)ms)" -ForegroundColor Green
            $report += "  [OK] $d -> $($r[0].IPAddress) ($($sw.ElapsedMilliseconds)ms)`n"
        } catch {
            Write-Host "  [FAIL] $d -> $($_.Exception.Message)" -ForegroundColor Red
            $report += "  [FAIL] $d`n"
        }
    }

    # Test well-known DNS servers
    Write-Host ""
    Write-Host "[3] Testing public DNS servers..." -ForegroundColor Cyan
    $report += "`n[Public DNS Server Tests]`n"
    $dnsServers = @(
        @{Name="Google Primary";     IP="8.8.8.8"},
        @{Name="Google Secondary";   IP="8.8.4.4"},
        @{Name="Cloudflare Primary"; IP="1.1.1.1"},
        @{Name="Cloudflare Secondary"; IP="1.0.0.1"},
        @{Name="OpenDNS Primary";    IP="208.67.222.222"}
    )
    foreach ($dns in $dnsServers) {
        try {
            $sw = [System.Diagnostics.Stopwatch]::StartNew()
            $r = Resolve-DnsName -Name "google.com" -Type A -Server $dns.IP -ErrorAction Stop
            $sw.Stop()
            Write-Host "  [OK] $($dns.Name) ($($dns.IP)) -> $($sw.ElapsedMilliseconds)ms" -ForegroundColor Green
            $report += "  [OK] $($dns.Name) ($($dns.IP)): $($sw.ElapsedMilliseconds)ms`n"
        } catch {
            Write-Host "  [FAIL] $($dns.Name) ($($dns.IP))" -ForegroundColor Red
            $report += "  [FAIL] $($dns.Name) ($($dns.IP))`n"
        }
    }

    # DNS Cache
    Write-Host ""
    Write-Host "[4] DNS Cache entries (top 10)..." -ForegroundColor Cyan
    $report += "`n[DNS Cache - Top 10]`n"
    try {
        $cache = Get-DnsClientCache | Select-Object -First 10
        foreach ($c in $cache) {
            Write-Host "  $($c.Entry) -> $($c.Data)" -ForegroundColor White
            $report += "  $($c.Entry) -> $($c.Data)`n"
        }
    } catch {
        Write-Host "  Could not read DNS cache" -ForegroundColor DarkGray
    }

    $global:LastReport = $report
    Write-Host ""
    Write-Host "Diagnostics complete." -ForegroundColor Green
}

function Check-DnsHealth {
    $domain = Read-Host "Enter domain for health check (e.g. google.com)"
    if ([string]::IsNullOrWhiteSpace($domain)) { return }

    Write-Host ""
    Write-Host "DNS Health Check for: $domain" -ForegroundColor Yellow
    Write-Host ("-" * 50) -ForegroundColor Gray

    $report = "DNS Health Check: $domain`n" + ("-" * 50) + "`n"
    $score = 0
    $maxScore = 5

    # Resolvable
    try {
        $sw = [System.Diagnostics.Stopwatch]::StartNew()
        $a = Resolve-DnsName -Name $domain -Type A -ErrorAction Stop
        $sw.Stop()
        Write-Host "[OK] Resolvable in $($sw.ElapsedMilliseconds)ms" -ForegroundColor Green
        $report += "[OK] Resolvable: $($sw.ElapsedMilliseconds)ms`n"
        $score++

        # Response time
        if ($sw.ElapsedMilliseconds -lt 100) {
            Write-Host "[OK] Excellent response time (<100ms)" -ForegroundColor Green
            $report += "[OK] Response time: Excellent`n"
            $score++
        } elseif ($sw.ElapsedMilliseconds -lt 500) {
            Write-Host "[OK] Good response time (<500ms)" -ForegroundColor Yellow
            $report += "[OK] Response time: Good`n"
            $score++
        } else {
            Write-Host "[WARN] Slow response time (>500ms)" -ForegroundColor Red
            $report += "[WARN] Response time: Slow`n"
        }

        # Redundancy
        if ($a.Count -gt 1) {
            Write-Host "[OK] Multiple A records found (redundancy: $($a.Count) IPs)" -ForegroundColor Green
            $report += "[OK] Redundancy: $($a.Count) A records`n"
            $score++
        } else {
            Write-Host "[WARN] Only 1 A record (no redundancy)" -ForegroundColor Yellow
            $report += "[WARN] No redundancy (single A record)`n"
        }
    } catch {
        Write-Host "[FAIL] Domain not resolvable!" -ForegroundColor Red
        $report += "[FAIL] Not resolvable`n"
    }

    # MX
    try {
        Resolve-DnsName -Name $domain -Type MX -ErrorAction Stop | Out-Null
        Write-Host "[OK] MX records present" -ForegroundColor Green
        $report += "[OK] MX records present`n"
        $score++
    } catch {
        Write-Host "[WARN] No MX records" -ForegroundColor Yellow
        $report += "[WARN] No MX records`n"
    }

    # NS
    try {
        Resolve-DnsName -Name $domain -Type NS -ErrorAction Stop | Out-Null
        Write-Host "[OK] NS records present" -ForegroundColor Green
        $report += "[OK] NS records present`n"
        $score++
    } catch {
        Write-Host "[WARN] No NS records" -ForegroundColor Yellow
        $report += "[WARN] No NS records`n"
    }

    Write-Host ""
    $pct = [math]::Round(($score / $maxScore) * 100)
    $color = if ($pct -ge 80) { "Green" } elseif ($pct -ge 50) { "Yellow" } else { "Red" }
    Write-Host "Health Score: $score/$maxScore ($pct%)" -ForegroundColor $color
    $status = if ($pct -ge 80) { "Healthy" } elseif ($pct -ge 50) { "Degraded" } else { "Unhealthy" }
    Write-Host "Status: $status" -ForegroundColor $color
    $report += "`nHealth Score: $score/$maxScore ($pct%) - $status`n"

    $global:LastReport = $report
}

function Run-Ping {
    $target = Read-Host "Enter domain or IP to ping"
    if ([string]::IsNullOrWhiteSpace($target)) { return }
    Write-Host ""
    ping $target
}

function Run-Traceroute {
    $target = Read-Host "Enter domain or IP for traceroute"
    if ([string]::IsNullOrWhiteSpace($target)) { return }
    Write-Host ""
    tracert $target
}

function Check-DnsServer {
    $domain = Read-Host "Enter domain to test"
    $server = Read-Host "Enter DNS server IP (e.g. 8.8.8.8)"
    if ([string]::IsNullOrWhiteSpace($domain) -or [string]::IsNullOrWhiteSpace($server)) { return }

    Write-Host ""
    Write-Host "Querying $server for $domain..." -ForegroundColor Yellow
    try {
        $r = Resolve-DnsName -Name $domain -Server $server -ErrorAction Stop
        Write-Host "Results:" -ForegroundColor Green
        $r | Format-Table -AutoSize
    } catch {
        Write-Host "Failed: $($_.Exception.Message)" -ForegroundColor Red
    }
}

function Export-Report {
    if ([string]::IsNullOrWhiteSpace($global:LastReport)) {
        Write-Host "No report to export yet. Run a check first." -ForegroundColor Yellow
        return
    }
    $filename = "DNS-Report-$(Get-Date -Format 'yyyyMMdd-HHmmss').txt"
    $global:LastReport | Out-File -FilePath $filename -Encoding UTF8
    Write-Host "Report saved to: $((Get-Item $filename).FullName)" -ForegroundColor Green
}

# ── Main Loop ──────────────────────────────────────────────
while ($true) {
    Show-Menu
    $choice = Read-Host "Select an option"
    switch ($choice) {
        "1" { Resolve-DnsRecords }
        "2" { Validate-Domain }
        "3" { Run-Diagnostics }
        "4" { Check-DnsHealth }
        "5" { Run-Ping }
        "6" { Run-Traceroute }
        "7" { Check-DnsServer }
        "8" { Export-Report }
        "9" { Write-Host "Goodbye!" -ForegroundColor Cyan; exit }
        default { Write-Host "Invalid option. Please try again." -ForegroundColor Red }
    }
    Write-Host ""
    Read-Host "Press Enter to continue"
}
