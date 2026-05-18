# Network Diagnostic Tool

![C#](https://img.shields.io/badge/C%23-.NET_Framework-512BD4?logo=csharp&logoColor=white)
![WinForms](https://img.shields.io/badge/GUI-Windows_Forms-0078D4?logo=windows&logoColor=white)
![Network](https://img.shields.io/badge/Network-Diagnostics-34A853)
![UNC](https://img.shields.io/badge/Storage-UNC_Paths-FF6B6B)

## Overview

Network Diagnostic Tool is a Windows Forms desktop application for network interface analysis, DNS resolution, and remote file operations via UNC paths. Built as a laboratory work. The tool provides comprehensive network information and remote file management capabilities through an intuitive tabbed interface.

## Features

### Tab 1: Network Interfaces
- System Information — Hostname, domain name, FQDN
- Network Adapters — Complete list with descriptions, types, statuses
- IP Configuration — IPv4/IPv6 addresses, subnet masks, default gateways
- MAC Addresses — Physical addresses with size information
- Special IP Addresses — Loopback, broadcast, multicast (IPv4 & IPv6)
- One-Click Refresh — Single button to load all network data

### Tab 2: DNS Queries
- Forward DNS Lookup — Resolve hostname to IPv4/IPv6 addresses
- Alias Resolution — Display all CNAME records
- Canonical Name — Show primary hostname
- Type Detection — Separate display of IPv4 and IPv6 addresses

### Tab 3: Remote Files (UNC)
- Path Validation — Check accessibility of UNC shares
- Directory Listing — Show file and folder counts
- File Creation — Create text files with auto-generated content (surname, group, timestamp)
- File Reading — Read and display remote file contents
- Error Handling — Clear messages for access denied, missing paths, etc.

## Tech Stack

| Technology | Purpose |
|------------|---------|
| .NET Framework | Application runtime |
| Windows Forms | GUI framework |
| System.Net | DNS resolution, IP addresses |
| System.Net.NetworkInformation | Network adapters, IP config |
| System.IO | UNC file operations |

## Network Information Structure

Network interface data retrieved includes:
- Adapter name, description, type, operational status
- MAC address with byte size
- IPv4 address, subnet mask, prefix length, default gateway
- IPv6 address, prefix length, address type (Link-Local, Global, Loopback)
- Special addresses: Loopback (127.0.0.1, ::1), Broadcast (255.255.255.255), Any (0.0.0.0, ::), Multicast (FF01::1, FF01::2)

## Quick Start

### Prerequisites

- Windows OS (7/8/10/11)
- .NET Framework 4.5+ (pre-installed on most Windows versions)
- Visual Studio 2017+ (for development)
- Network share access for UNC features (optional)

### Compilation and Run
```bash
git clone https://github.com/Timafei-Tratsiak/Csharp-Network-diagnostic-tool.git
cd Csharp-Network-diagnostic-tool
```
Open solution in Visual Studio:
NetworkDiagnosticTool.sln

Press F5 to build and run

Or compile via command line (Developer Command Prompt):
```cmd
csc /target:winexe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Net.dll Form1.cs
```
### Usage Instructions

1. Launch the application
2. Tab 1 — Click "Нажмите" to load all network interface information
3. Tab 2 — Enter a domain name (e.g., yandex.ru) and click "Получить DNS"
4. Tab 3 — Configure UNC path (Computer/Share) and use:
   - "Проверить путь" — Check if share exists
   - "Создать файл" — Create text file with your surname and group
   - "Прочитать файл" — Read existing file content
   - "Очистить" — Clear results list

## Screenshots

| Network Interfaces | DNS Queries | Remote Files |
|-------------------|-------------|--------------|
| (add screenshot) | (add screenshot) | (add screenshot) |

## Project Structure

```text
Csharp-Network-diagnostic-tool/
├── lab3.slnx
├── .gitignore
├── .gitattributes
├── WindowsFormsApp1/
│   ├── Form1.cs
│   ├── Form1.Designer.cs
│   ├── Form1.resx
│   ├── Program.cs
│   ├── lab3.csproj
│   └── App.config
└── README.md
```
## Key Algorithms

### Network Adapter Enumeration
- Iterates through all network interfaces
- Extracts IPv4/IPv6 addresses using AddressFamily detection
- Retrieves subnet masks and prefix lengths
- Determines IPv6 address type (Link-Local, Global, Site-Local, Loopback)

### DNS Resolution
- Uses Dns.GetHostEntry() for forward lookup
- Separates IPv4 and IPv6 addresses
- Displays aliases (CNAME records) if present

### UNC File Operations
- Constructs UNC path: ` \\computer\share\filename`
- Validates path existence with Directory.Exists()
- Creates files with UTF-8 encoding
- Handles UnauthorizedAccessException for permission issues

## Input Validation

| Input Field | Validation Rules |
|-------------|------------------|
| DNS Name | Non-empty string |
| Computer (UNC) | Non-empty string |
| Share name | Non-empty string |
| Filename | Non-empty string |
| Surname | Non-empty string |

## Error Handling

| Error Type | User Message |
|------------|---------------|
| DNS name not found | "Не удалось найти DNS имя" |
| Network information error | "Ошибка при получении информации" |
| UNC access denied | "Нет прав доступа" |
| File not found | "Файл не найден" |
| Path inaccessible | "Недоступен" |

## Test Cases

| Test Case | Expected | Status |
|-----------|----------|--------|
| Click network info button | All adapters + IPs displayed | ✅ Pass |
| Query yandex.ru DNS | Returns IPv4 + IPv6 addresses | ✅ Pass |
| Invalid DNS name | Error message | ✅ Pass |
| Check valid UNC path | "Доступен" with file count | ✅ Pass |
| Create file on UNC share | File created with content | ✅ Pass |
| Read existing UNC file | Content displayed | ✅ Pass |
| Access denied path | Permission error message | ✅ Pass |
| IPv6 type detection | Link-Local/Global correctly identified | ✅ Pass |

## Performance

| Metric | Value |
|--------|-------|
| Network info load | < 2 sec |
| DNS resolution | < 1 sec |
| UNC path check | < 1 sec |
| File create/read | < 0.5 sec |
| Memory usage | < 50 MB |

## Author

Timofey Tratsiak (Timafei-Tratsiak)

Student, group 10701224
Faculty of Information Technologies and Robotics, BNTU
📧 timatretiak@gmail.com
