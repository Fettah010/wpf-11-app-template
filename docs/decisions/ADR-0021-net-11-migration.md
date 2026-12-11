# ADR-0021: .NET 11 / C# 15 migration

- Status: Accepted (shipped in 1.9.1)
- Date: 2026-12-11
- Milestone: 1.9.1

## Context

The repository was pinned to SDK `10.0.401` (`global.json`), targeted
`net10.0-windows10.0.26100`, and used `LangVersion: latest` (C# 14 with the
.NET 10 SDK). .NET 11 has shipped (November 2026) and the .NET 11 SDK
(`11.0.101`) is installed locally. The .NET 11 SDK's Roslyn (5.12) defaults
to C# 15. Direct package versions on the .NET 10 train (Microsoft.Extensions
10.0.x, Microsoft.Data.Sqlite 10.0.x, Serilog.Extensions.Hosting 10.0.0,
Serilog.Sinks.File 7.0.0) have since shipped stable .NET 11 train versions.

## Options

1. Stay on .NET 10 / C# 14.
2. Migrate the repo to .NET 11 / C# 15, keeping the Windows 11 OS floor.
3. Migrate and simultaneously restructure projects, rename public APIs, and
   bump package majors beyond what the .NET 11 train requires.

## Decision

Choose option 2 only. Concretely:

- TFM: `net11.0-windows10.0.26100` (OS floor
  `SupportedOSPlatformVersion 10.0.26100.0` unchanged) for app, UI, and test
  projects; `net11.0` for the template-pack project.
- SDK pin (`global.json`): `11.0.101` with `rollForward: latestFeature`,
  `allowPrerelease: false`.
- `LangVersion: 15` explicitly in `Directory.Build.props` (C# 15).
- Package updates in `Directory.Packages.props`: `Microsoft.Extensions.Hosting`
  and `Microsoft.Extensions.Http` -> `11.0.1`; `Microsoft.Data.Sqlite` ->
  `11.0.1`; `Serilog` -> `4.4.2`; `Serilog.Extensions.Hosting` -> `11.0.1`;
  `Serilog.Sinks.File` -> `8.0.0`; `Microsoft.Identity.Client` -> `4.93.0`;
  `xunit.v3.mtp-v2` -> `4.0.4`; `LiveChartsCore.SkiaSharpView.WPF` -> `2.2.0`.
  Unchanged (no .NET 11 train release): `WPF-UI`/`WPF-UI.DependencyInjection`/
  `WPF-UI.Tray` 4.3.0, `CommunityToolkit.Mvvm` 8.4.2, `Velopack` 1.2.161,
  `FlaUI.Core`/`FlaUI.UIA3` 5.0.0, `Xunit.StaFact` 4.0.24.
- No project split, public API rename, or preset/module behavior change is
  included in this decision; those are separate decisions.

## Evidence

- `dotnet restore` and `dotnet build DevTemWpf.slnx -c Release --warnaserror`:
  0 warnings, 0 errors; app, UI, and test projects target
  `net11.0-windows10.0.26100`.
- Unit tests: 216/216 passed. Integration tests: 1/1 passed.
- Source and packed template matrix passed for Clean/Recommended/Full presets,
  all four shells, and the documented custom-module combinations.
- The FlaUI UI-automation tier was not run in this headless environment; the
  hosted interactive-desktop gate remains the release-manager step.

## Consequences

- Generated apps and CI (`dotnet-version: 11.0.x`) follow the .NET 11 SDK.
- Docs and the dependency inventory were updated to the new TFM, SDK pin,
  and package versions; historical release records were left unchanged.
- Any package that later publishes a `net11.0-windows` asset can be adopted
  opportunistically; the current WPF-UI 4.3.0 `net10.0-windows7.0` asset
  resolves for a `net11.0-windows10.0.26100` consumer.
- Code deduplication and project-structure work shipped in the same patch
  release; it does not change this decision or the generated-app contract.
