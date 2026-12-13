<p align="center">
  <img src="Assets/zapduo.png" width="120" alt="ZapDuo Logo">
</p>

<h1 align="center">ZapDuo</h1>

<p align="center">
  Your personal and work WhatsApp, together on one PC.
</p>

[Português](docs/README.pt-BR.md) · [Official website / downloads](https://zapduo.com.br/) · [License](LICENSE) · [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md)

## Features

- Multiple independent WhatsApp Web profiles and side-by-side view.
- Smart Memory profiles, adaptive memory pressure handling and sequential startup.
- Theme Studio, visual privacy and optional local PIN lock.
- Five interface languages: Portuguese, English, Spanish, German and Italian.
- Installer and portable builds for Windows 10/11 x64.

ZapDuo is not affiliated with WhatsApp, Meta or Microsoft. The external WhatsApp Web service is not open-sourced by this project. Unloaded accounts do not receive notifications. Visual privacy and PIN are not encryption. Actual RAM savings depend on workload; no benchmark claim is made.

## Build from source

Requirements: Windows x64, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/), and Inno Setup 6 for installer packaging. The project restores Microsoft.Web.WebView2 1.0.3537.50 from NuGet.

```powershell
dotnet restore ZapDuo.csproj
dotnet build ZapDuo.csproj -c Release
dotnet run --project tests/SmartMemoryPolicy.Tests.csproj -c Release
```

Run `Compilar.bat` for a local executable; `Gerar-Distribuicao.bat` creates the installer and portable ZIP. `Gerar-Portable-Lite.bat` creates the optional framework-dependent portable build. See [publication checklist](docs/PUBLICACAO.md) before distributing binaries.

## Project layout

- Root `*.cs`, `ZapDuo.csproj`: application (WinForms, C#). Layout retained to preserve existing build scripts.
- `Assets/`: original application resources, language catalogs and CSS themes.
- `tests/`: memory policy and migration tests.
- `docs/`: public release and maintainer documentation; existing detailed guides remain at root.
- `.github/`: CI, issue and pull request templates.

See [Smart Memory](SMART-MEMORY.md), [languages](IDIOMAS.md), [themes](THEMES.md), [data migration](MIGRACAO-DADOS.txt) and [legacy history](README.txt).

## License and support

Original project material: GNU GPL v3 only. See [LICENSE](LICENSE), [copyright scope](COPYRIGHT.md) and [third-party notices](THIRD-PARTY-NOTICES.txt). Microsoft WebView2 Runtime and WhatsApp Web have independent terms.

Questions: help@zapduo.com.br. Contributions and voluntary donations are welcome. Downloads and support options: https://zapduo.com.br/.

Never upload `%LOCALAPPDATA%\ZapDuo`, `%LOCALAPPDATA%\MultiZap` or portable `Data` directories: they may contain authenticated sessions. See [security policy](SECURITY.md).
