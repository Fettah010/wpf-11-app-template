# WPF 11 App Template

[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)](https://dotnet.microsoft.com/download/dotnet/11.0)
[![C# 15](https://img.shields.io/badge/C%23-15-512BD4)](https://learn.microsoft.com/dotnet/csharp/)
[![Windows 11](https://img.shields.io/badge/Windows-11-0078D4)](https://www.microsoft.com/windows/windows-11)
[![WPF-UI 4.3.0](https://img.shields.io/badge/WPF--UI-4.3.0-8A2BE2)](https://github.com/lepoco/wpfui)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)
[![Release 1.9.1](https://img.shields.io/badge/release-1.9.1-green)](https://github.com/Fettah010/wpf-11-app-template/releases)

A Windows 11-first **WPF application template** for .NET 11 and C# 15: Fluent
UI, MVVM, dependency injection, opt-in production modules, and `dotnet new`
scaffolding for pages, services, and tests.

> Templates are generators, not a runtime dependency. Generated apps own their
> source and can be customized normally.

## Quick start

**Prerequisites:** Windows 11 · [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)

```powershell
dotnet new install DevTemWPF.Templates
dotnet new devtemwpf-app -n Orders --Preset Recommended --Shell Tabbed
cd Orders
dotnet build .\Orders.slnx -c Release
```

Working from a clone? Run `dotnet new install .` in the repository root instead.

Add a page with the matching generator:

```powershell
dotnet new devtemwpf-datagrid -n OrdersPage -o .\src\Orders.App --RootNamespace Orders
```

## What you get

| Area | Included |
|---|---|
| **Shell** | Sidebar, Rail, Top, and Tabbed (document workspace) navigation; WPF-UI Fluent chrome; Mica/acrylic with opaque fallbacks |
| **Design system** | `App*` tokens, light/dark/high-contrast, density, motion profiles with reduced-motion and low-power fallbacks |
| **MVVM + DI** | CommunityToolkit.Mvvm generators, generic host, typed options, persisted `ShellSettings`, localization (EN + DE proof) |
| **Production modules** | Opt-in and independently removable: logging (bounded, redacted), SQLite data, backup/restore, Velopack updates, tray, MSAL/Entra ID sample, local crash capture, diagnostics |
| **Quality gates** | xUnit v3 in MTP mode, integration tests, FlaUI UI automation, zero-warning Release builds, template matrix |

No telemetry and no network calls unless you configure them.

## Presets

| Preset | Best for | Modules |
|---|---|---|
| **Clean** | Small utilities, proof of concept | Foundation, tests; no gallery or optional services |
| **Recommended** | Typical line-of-business desktop app | Shell, settings, diagnostics, practical starter services |
| **Full** | Evaluation, demos, reference gallery | Everything, including dashboard, charts, and samples |
| **Custom** | Products with a specific module set | Choose each optional module individually |

Every shell ships in every preset; `--Shell` only sets the first-launch default.
See [presets](docs/template/presets.md) and
[scaffold contract](docs/template/scaffold-contract.md) before choosing modules.

## Screenshots

| Home | Controls gallery |
|---|---|
| ![Home shell](docs/images/gallery-home.png) | ![Controls gallery](docs/images/gallery-controls.png) |

| Tabbed workspace | Diagnostics |
|---|---|
| ![Tabbed document workspace](docs/images/shell-tabbed.png) | ![Diagnostics page](docs/images/gallery-diagnostics.png) |

## Repository layout

```text
src/DevTemWpf.App/   reference app, shells, and gallery
src/DevTemWpf.UI/    compiled design-token resources (prototype, not a public API)
tests/               unit, integration, and UI automation projects
templates/          app template config and eleven item templates
docs/               decisions (ADRs), guides, per-release plans and reports
eng/                smoke, UI, generator, template, and performance gates
```

## Documentation

- [Item templates](docs/template/item-templates.md) · [Generators](docs/template/generators.md)
- [Testing](docs/TESTING.md) · [Dependencies](docs/DEPENDENCIES.md) · [Performance](docs/PERFORMANCE.md)
- [Architecture decisions](docs/decisions/) · [Release history](docs/releases/)
- [Roadmap 1.0 → 2.0](WPF-11-App-Template-Roadmap-1.0-to-2.0.md)

## Contributing

Keep changes inside the current milestone, add tests with behavior changes, and
update docs in the same change. See `WPF-AGENT-EXECUTION-PROTOCOL.md` for the
working contract.

## License

MIT — see [LICENSE](LICENSE) and [NOTICE-THIRD-PARTY.md](NOTICE-THIRD-PARTY.md).
