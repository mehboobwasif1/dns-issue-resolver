# Complete Build Instructions - DNS Issue Resolver

## 📋 Table of Contents

1. [Prerequisites](#prerequisites)
2. [Windows Build](#windows-build)
3. [Linux/Mac Build](#linuxmac-build)
4. [Build Options](#build-options)
5. [Troubleshooting](#troubleshooting)
6. [Advanced Options](#advanced-options)

---

## Prerequisites

### Required Software

**All Platforms:**
- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) (latest version)
- Git (optional, for cloning repository)

**Version Check:**
```bash
dotnet --version
```

Should show version 6.x.x or higher

### System Requirements

**Minimum:**
- Windows 10, macOS 10.15, or Ubuntu 18.04+
- 2GB RAM
- 1GB free disk space
- Internet connection (for downloading dependencies)

**Recommended:**
- Windows 10/11 or latest macOS/Ubuntu
- 4GB+ RAM
- 5GB free disk space

---

## Windows Build

### Step 1: Get the Code

**Option A: Using Git**
```bash
git clone https://github.com/mehboobwasif1/dns-issue-resolver.git
cd dns-issue-resolver
```

**Option B: Download ZIP**
- Visit: https://github.com/mehboobwasif1/dns-issue-resolver
- Click "Code" → "Download ZIP"
- Extract and open folder

### Step 2: Build the Project

**Option A: Automated (Easiest)**

Double-click `build.bat` in the project folder. It will:
- Clean previous builds
- Restore packages
- Compile code
- Create self-contained EXE

**Option B: Command Line**

Open Command Prompt or PowerShell in project folder:

```bash
# Restore dependencies
dotnet restore

# Build in Release mode
dotnet build -c Release

# Publish as self-contained executable
dotnet publish -c Release -o publish --self-contained --runtime win-x64
```

### Step 3: Run the Application

Navigate to `publish` folder:
```bash
cd publish
dns-issue-resolver.exe
```

Or double-click `dns-issue-resolver.exe` from File Explorer

---

## Linux/Mac Build

### Step 1: Get the Code

```bash
git clone https://github.com/mehboobwasif1/dns-issue-resolver.git
cd dns-issue-resolver
```

Or download ZIP and extract.

### Step 2: Make Build Script Executable

```bash
chmod +x build.sh
```

### Step 3: Build the Project

**Option A: Automated**
```bash
./build.sh
```

**Option B: Manual**
```bash
dotnet restore
dotnet build -c Release
dotnet publish -c Release -o publish --self-contained
```

### Step 4: Run the Application

```bash
./publish/dns-issue-resolver
```

**Note:** On Linux, you may need to install WPF dependencies:
```bash
# Ubuntu/Debian
sudo apt-get install libicu-dev libfontconfig1

# Fedora
sudo dnf install libicu fontconfig

# macOS (homebrew)
brew install icu4c fontconfig
```

---

## Build Options

### Standard Build (Default)
```bash
dotnet publish -c Release -o publish --self-contained --runtime win-x64
```

**Output:** ~180-200MB folder with all files
**Best for:** Maximum compatibility

### Optimized Build (Faster Startup)
```bash
dotnet publish -c Release -o publish --self-contained --runtime win-x64 -p:PublishReadyToRun=true
```

**Output:** ~190-210MB
**Best for:** Better performance on first run

### Trimmed Build (Smaller Size)
```bash
dotnet publish -c Release -o publish --self-contained --runtime win-x64 -p:PublishTrimmed=true
```

**Output:** ~80-100MB
**Best for:** Bandwidth-limited distribution

**Note:** Trimmed builds may exclude some reflection-based features

### Single File EXE
```bash
dotnet publish -c Release -o publish-single --self-contained --runtime win-x64 -p:PublishSingleFile=true
```

**Output:** Single EXE file (~150MB)
**Best for:** Simple distribution, extracts itself on first run

### 32-bit Version (For Older Systems)
```bash
dotnet publish -c Release -o publish-x86 --self-contained --runtime win-x86
```

**Output:** 32-bit compatible build
**Best for:** Legacy Windows systems

---

## Advanced Build Options

### Debug Build (For Development)

```bash
dotnet build -c Debug
dotnet run
```

Runs without publishing, useful for:
- Development and testing
- Debugging with breakpoints
- Quick iteration

### Publish to Custom Location

```bash
dotnet publish -c Release -o "C:\Program Files\DNS-Resolver" --self-contained --runtime win-x64
```

### Produce Symbols for Debugging

```bash
dotnet publish -c Release -o publish --self-contained --runtime win-x64 --include-symbols
```

Creates PDB files for debugging (increases size)

### Runtime Identifier (RID) Options

| Identifier | Platform |
|-----------|----------|
| `win-x64` | Windows 64-bit (recommended) |
| `win-x86` | Windows 32-bit |
| `linux-x64` | Linux 64-bit |
| `osx-x64` | macOS Intel |
| `osx-arm64` | macOS Apple Silicon |

Example:
```bash
dotnet publish -c Release -o publish --self-contained --runtime linux-x64
```

---

## Build Output Structure

After successful build:

```
publish/
├── dns-issue-resolver.exe          ← Main executable
├── dns-issue-resolver.dll          ← Application library
├── Microsoft.*.dll                 ← Framework libraries (don't modify)
├── System.*.dll                    ← System libraries
├── WindowsBase.dll                 ← WPF libraries
├── PresentationCore.dll
├── PresentationFramework.dll
├── appsettings.json               ← Configuration file
├── hostfxr.dll                    ← Host resolver
├── hostpolicy.dll                 ← Host policy
├── dotnet.exe                     ← .NET runtime
└── [other runtime files]
```

---

## Troubleshooting

### Issue: `dotnet: command not found`

**Solution:**
1. Install .NET 6.0 SDK: https://dotnet.microsoft.com/download/dotnet/6.0
2. Restart terminal/command prompt
3. Verify: `dotnet --version`

### Issue: Build fails with "unresolved reference"

**Solution:**
```bash
dotnet restore
```

This downloads all NuGet packages. Retry build.

### Issue: Application won't start

**Windows:**
```bash
cd publish
dns-issue-resolver.exe
```

If error message appears, post it to GitHub Issues.

**Linux/Mac:**
```bash
./publish/dns-issue-resolver
```

### Issue: Antivirus blocks execution

**Solution:**
1. Add to Windows Defender exclusions
2. Run from Command Prompt first to see error
3. Re-scan with VirusTotal.com before distribution

### Issue: "No matching delegate found" error

**Solution:** This may indicate .NET runtime mismatch. Try:
```bash
dotnet --list-runtimes
```

Ensure you have `Microsoft.WindowsDesktop.App` 6.0.x or later

### Issue: Out of disk space during build

**Solution:**
Build requires ~5GB temporary space for downloading packages and building.
- Free up disk space
- Try clean build: `dotnet clean`

### Issue: Slow build process

**Normal times:**
- First build: 10-15 minutes (downloads dependencies)
- Subsequent builds: 2-5 minutes
- Publish: 5-10 minutes

**To speed up:**
- Use SSD instead of HDD
- Close other applications
- Use optimized build settings

---

## Verification Steps

After build completes:

1. **Check for executable:**
   ```bash
   dir publish\dns-issue-resolver.exe
   ```
   Should show the file (if not found, build failed)

2. **Test the executable:**
   ```bash
   publish\dns-issue-resolver.exe
   ```
   Application should launch

3. **Verify size:**
   - Standard build: 180-200MB ✓
   - Trimmed: 80-100MB ✓
   - Single file: ~150MB ✓

4. **Test features:**
   - Enter domain name
   - Click "Resolve"
   - Should show DNS results

---

## Version-Specific Notes

### .NET 6.0.x
- Supported LTS version
- Recommended for stability
- Receives security updates until Nov 2024

### .NET 7.x
- Latest version but shorter support
- Better performance in some scenarios
- Update project file: `<TargetFramework>net7.0-windows</TargetFramework>`

### .NET 8.x
- Latest LTS (recommended if available)
- Long-term support
- Update project file: `<TargetFramework>net8.0-windows</TargetFramework>`

---

## Continuous Builds

### Setting up GitHub Actions

Create `.github/workflows/build.yml`:

```yaml
name: Build

on: [push, pull_request]

jobs:
  build:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v2
      - uses: actions/setup-dotnet@v1
        with:
          dotnet-version: '6.0.x'
      - run: dotnet build -c Release
      - run: dotnet publish -c Release -o publish --self-contained --runtime win-x64
      - uses: actions/upload-artifact@v2
        with:
          name: dns-issue-resolver
          path: publish/
```

Automatically builds on every commit!

---

## Next Steps

1. **Build the EXE:** Follow steps above
2. **Test thoroughly:** Try all features
3. **Create release package:** Zip the publish folder
4. **Upload:** To GitHub Releases or cloud storage
5. **Share:** Distribute ZIP link to users

---

## Additional Resources

- [.NET 6 Documentation](https://docs.microsoft.com/dotnet/core/)
- [WPF Documentation](https://docs.microsoft.com/dotnet/desktop/wpf/)
- [GitHub Releases](https://docs.github.com/en/repositories/releasing-projects-on-github/about-releases)
- [Self-contained Deployments](https://docs.microsoft.com/en-us/dotnet/core/deploying/single-file/overview)

---

## Support

Having issues? 

1. Check [Troubleshooting](#troubleshooting) section
2. Review [GitHub Issues](https://github.com/mehboobwasif1/dns-issue-resolver/issues)
3. Create new issue with:
   - Error message
   - Operating system
   - .NET version
   - Build command used

---

**Happy building!** 🚀
