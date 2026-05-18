# Quick Start Build Guide

## 🚀 Build Your EXE in 3 Steps

### Step 1: Install .NET
Download [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) and install

### Step 2: Run Build Script

**Windows:**
```bash
Double-click build.bat
```

**Linux/Mac:**
```bash
chmod +x build.sh
./build.sh
```

### Step 3: Find Your EXE
```
publish/dns-issue-resolver.exe
```

**Done!** Double-click to run. No installation needed.

---

## 📦 Build Options (Optional)

| Command | Size | Best For |
|---------|------|----------|
| `build.bat` (default) | 180-200MB | Most users |
| `build.bat trimmed` | 80-100MB | Small size |
| `build.bat single` | ~150MB | One file |

---

## 🆘 Troubleshooting

| Problem | Solution |
|---------|----------|
| Build fails | Run `dotnet restore` first |
| .NET not found | Install .NET 6.0 SDK |
| Antivirus blocks | Add to Windows Defender exceptions |
| Won't start | Run from Command Prompt to see error |

---

## 📤 Share Your App

1. Build the EXE (follow steps above)
2. Zip the `publish` folder
3. Share ZIP file (~80-200MB)
4. Users extract and run EXE

**No installation needed for users!**

---

For detailed instructions, see [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md)
