<p align="center">
  <img src="Assets/zapduo.png" width="120" alt="ZapDuo logo">
</p>

<h1 align="center">ZapDuo — Multiple WhatsApp Accounts on One PC</h1>

<p align="center">
  Free, open-source Windows desktop app to use personal and work WhatsApp Web accounts together, with split-screen, visual privacy and smart memory management.
</p>

<p align="center">
  <a href="https://zapduo.com.br/?utm_source=github&amp;utm_medium=referral&amp;utm_campaign=readme&amp;utm_content=download_en"><img alt="Download ZapDuo for Windows" src="https://img.shields.io/badge/Download%20for%20Windows-16803C?style=for-the-badge"></a>
  <a href="docs/README.pt-BR.md"><img alt="Read in Portuguese" src="https://img.shields.io/badge/Portugu%C3%AAs-BR-555555?style=for-the-badge"></a>
</p>

<p align="center">
  <img alt="Windows 10 and 11 x64" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4">
  <a href="LICENSE"><img alt="GPL-3.0-only license" src="https://img.shields.io/badge/License-GPL--3.0--only-blue"></a>
  <img alt="Five interface languages" src="https://img.shields.io/badge/Languages-5-7556AD">
  <a href="https://github.com/brunodessouzaa/ZapDuo/stargazers"><img alt="GitHub stars" src="https://img.shields.io/github/stars/brunodessouzaa/ZapDuo"></a>
  <a href="https://github.com/brunodessouzaa/ZapDuo/releases"><img alt="GitHub releases" src="https://img.shields.io/github/v/release/brunodessouzaa/ZapDuo"></a>
</p>

<p align="center">
  <a href="https://zapduo.com.br/?utm_source=github&amp;utm_medium=referral&amp;utm_campaign=readme&amp;utm_content=website_en">Official website</a> ·
  <a href="https://github.com/brunodessouzaa/ZapDuo/releases">Releases</a> ·
  <a href="https://github.com/brunodessouzaa/ZapDuo/issues">Report an issue</a> ·
  <a href="CONTRIBUTING.md">Contribute</a> ·
  <a href="SECURITY.md">Security</a>
</p>

## What is ZapDuo?

ZapDuo is an independent Windows desktop application that lets you manage multiple WhatsApp Web accounts in one workspace. It is designed for people who use personal and business WhatsApp on the same computer, small businesses and professionals who want to avoid constantly switching browser windows.

## Download ZapDuo for Windows

Compatible with Windows 10 and Windows 11 (x64), with Microsoft WebView2 Runtime.

| Edition | Best for |
| --- | --- |
| Windows installer (.exe) | Most users; traditional installation |
| Portable (.zip) | Users who prefer to run the application without a traditional installation |

**[Download ZapDuo — installer or portable](https://zapduo.com.br/?utm_source=github&utm_medium=referral&utm_campaign=readme&utm_content=download_options_en)**

See [GitHub Releases](https://github.com/brunodessouzaa/ZapDuo/releases) for any published release assets and notes. If checksums are supplied with a release, verify them before running the binaries.

## Key features

| Feature | Benefit |
| --- | --- |
| Multiple independent profiles | Keep personal and work WhatsApp Web accounts separate |
| Side-by-side view | View two accounts on the same screen |
| Smart Memory | Adaptive memory pressure handling, memory profiles and sequential startup |
| Visual privacy | Blur selected on-screen content from nearby eyes |
| Optional local PIN | Restrict access to the application locally |
| Theme Studio | Personalize the application's appearance |
| Five languages | Portuguese, English, Spanish, German and Italian |
| Portable edition | Run without a traditional installation |

## Getting started

1. Download the installer or portable ZIP from the official website.
2. Run the installer, or extract the portable ZIP and launch the application.
3. Open an account profile and follow the WhatsApp Web linking instructions on screen.
4. Link another account in a separate profile and select the side-by-side view if desired.

## Privacy, security and limitations

- ZapDuo uses Microsoft WebView2 to display the external WhatsApp Web service.
- Unloaded accounts do not receive notifications until loaded again.
- Visual privacy and the optional local PIN are not encryption and do not replace device security.
- Smart Memory behavior and actual RAM usage depend on the workload. No benchmark or guaranteed savings are claimed.
- Never upload `%LOCALAPPDATA%\ZapDuo`, `%LOCALAPPDATA%\MultiZap` or portable `Data` directories: they may contain authenticated sessions.

See the [security policy](SECURITY.md) for reporting security issues.

## Frequently asked questions

### How can I use two WhatsApp accounts on one PC?

Install ZapDuo or run its portable edition, link each account in an independent WhatsApp Web profile and use the side-by-side view to access both.

### Is ZapDuo free and open source?

Yes. The original project material is licensed under GNU GPL v3 only. Donations are optional.

### Can I use personal WhatsApp and WhatsApp Business together?

Yes, provided the accounts can be linked through WhatsApp Web. Each account uses an independent profile.

### Does ZapDuo work on Windows 10 and Windows 11?

Yes, the project targets Windows 10/11 x64 with Microsoft WebView2 Runtime.

### Does ZapDuo reduce RAM usage?

Smart Memory provides configurable memory management and adaptive behavior. Actual consumption depends on account activity, WebView2 and the workload; no fixed reduction is guaranteed.

### Will I receive notifications from both accounts?

Loaded accounts can receive notifications subject to the service and system settings. Unloaded accounts do not receive notifications.

### Is visual privacy the same as encryption?

No. Visual privacy obscures selected content on screen; the local PIN is an access restriction, not encryption.

### Is ZapDuo an official WhatsApp application?

No. ZapDuo is independent and is not affiliated with WhatsApp, Meta or Microsoft.

## Development roadmap

Future work may focus on memory efficiency, usability, accessibility, privacy and maintenance. These are areas of interest, not fixed release commitments. Share suggestions through [GitHub Issues](https://github.com/brunodessouzaa/ZapDuo/issues).

## Build from source

Requirements: Windows x64, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/), and Inno Setup 6 for installer packaging. The project restores Microsoft.Web.WebView2 1.0.3537.50 from NuGet.

```powershell
dotnet restore ZapDuo.csproj
dotnet build ZapDuo.csproj -c Release
dotnet run --project tests/SmartMemoryPolicy.Tests.csproj -c Release
```

Run `Compilar.bat` for a local executable; `Gerar-Distribuicao.bat` creates the installer and portable ZIP. `Gerar-Portable-Lite.bat` creates the optional framework-dependent portable build. See the [publication checklist](docs/PUBLICACAO.md) before distributing binaries.

## Project layout and documentation

- Root `*.cs`, `ZapDuo.csproj`: WinForms application in C#. The layout preserves existing build scripts.
- `Assets/`: original resources, language catalogs and CSS themes.
- `tests/`: memory policy and migration tests.
- `docs/`: release and maintainer documentation.
- `.github/`: CI, issue and pull request templates.

See [Smart Memory](SMART-MEMORY.md), [languages](IDIOMAS.md), [themes](THEMES.md), [data migration](MIGRACAO-DADOS.txt) and [legacy history](README.txt).

## Support the project

ZapDuo is an independent open-source project. You can help by starring the repository, reporting bugs, suggesting improvements, contributing code or making an optional donation.

**[Star ZapDuo on GitHub](https://github.com/brunodessouzaa/ZapDuo)** · **[Support ZapDuo](https://zapduo.com.br/?utm_source=github&utm_medium=referral&utm_campaign=readme&utm_content=support_en)**

Read the [contribution guide](CONTRIBUTING.md) before submitting changes. For questions: [help@zapduo.com.br](mailto:help@zapduo.com.br).

## License and third-party services

Original project material: GNU GPL v3 only. See [LICENSE](LICENSE), [copyright scope](COPYRIGHT.md) and [third-party notices](THIRD-PARTY-NOTICES.txt).

Microsoft WebView2 Runtime and WhatsApp Web have independent terms. The external WhatsApp Web service is not open-sourced by this project. ZapDuo is not affiliated with WhatsApp, Meta or Microsoft.

---

<p align="center">Made for people who use personal and work WhatsApp on the same PC.</p>
