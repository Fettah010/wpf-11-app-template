# Dependencies (1.0.0-rc.1 inventory, verified 2026-10-14; 1.1.0 re-audit below)

No package changes in rc.1 (packaging/tests/docs only). 0.9.0 inventory
below stands; vuln scan re-run at gate. Nothing removable: every direct
package has a live consumer (0.9.0 review).

## 1.9.1 re-audit (2026-12-11, .NET 11 migration)

- Environment: .NET SDK `11.0.101` / runtime `11.0.1`; Windows 11 Pro build
  26300. TFM `net11.0-windows10.0.26100`; explicit `LangVersion 15`.
- Package train: `Microsoft.Extensions.Hosting` and `Microsoft.Extensions.Http`
  `11.0.1`, `Microsoft.Data.Sqlite` `11.0.1`, `Serilog` `4.4.2`,
  `Serilog.Extensions.Hosting` `11.0.1`, `Serilog.Sinks.File` `8.0.0`,
  `Microsoft.Identity.Client` `4.93.0`, `xunit.v3.mtp-v2` `4.0.4`,
  `LiveChartsCore.SkiaSharpView.WPF` `2.2.0`.
- Unchanged (no newer stable train asset): `WPF-UI`,
  `WPF-UI.DependencyInjection`, `WPF-UI.Tray` `4.3.0`,
  `CommunityToolkit.Mvvm` `8.4.2`, `Velopack` `1.2.161`,
  `FlaUI.Core`/`FlaUI.UIA3` `5.0.0`, `Xunit.StaFact` `4.0.24`.
- `dotnet list package --vulnerable --include-transitive`: **0 vulnerable**
  across all five projects. `--deprecated --include-transitive`: **0
  deprecated** across all five projects. No package was added or removed.

## 1.9.0 re-audit (2026-11-02, working tree; no dependency changes)

- `dotnet list package --vulnerable --include-transitive`: **0 vulnerable**
  across all five projects. `--deprecated --include-transitive`: **0
  deprecated** across all five projects.
- `dotnet list package --outdated`: the app graph has patch updates available
  for `Microsoft.Data.Sqlite` 10.0.13 → 10.0.14,
  `Microsoft.Extensions.Hosting` 10.0.12 → 10.0.14,
  `Microsoft.Extensions.Http` 10.0.12 → 10.0.14, and
  `Microsoft.Identity.Client` 4.91.0 → 4.92.0. No update was applied: the
  audit found no vulnerability/deprecation and this stabilization change
  adds no dependency; reconsider against the then-current advisories before
  the release candidate.
- Exact local 1.9.0 candidate package tested:
  `DevTemWPF.Templates.1.9.0.nupkg`, 227,750 bytes, SHA-256
  `4C1C7FC02F713D3336B5429C25A16BBA64A7C87749261312BCBFAC49F1AB63E1`.
  The packed template matrix and generator gate passed against this artifact.
  Its 198-entry archive includes `README.md`, `LICENSE`, and this notice;
  there are no `bin`/`obj`/test-result entries, developer absolute-path hits,
  or high-confidence secret-marker hits. This is a local candidate artifact,
  not a published GitHub or NuGet asset.
- The earlier clean-clone package test used commit
  `15134736665ef35e96d6d4bd90b296a938e7e632` and the then-current 1.8.0
  package metadata (227,757 bytes; SHA-256
  `E9D2BEC412B1773EE516ABF219B56AB664F79989BC183E17E57D0FA8EAFC864D`).
  It remains historical clean-clone evidence, not the current release
  candidate.
- Environment: .NET SDK 10.0.403 / runtime 10.0.14; Windows 11 Pro build
  26300. No new runtime or test package was introduced by the 1.9 changes.

## 1.1.0 re-audit (2026-10-14, `work/1.1.0`, no pin changes)

- `dotnet list package --vulnerable --include-transitive`: **0 vulnerable** (all 4 projects).
- `dotnet list package --deprecated`: **0 deprecated** (all 4 projects).
- `dotnet list package --outdated`: only `Microsoft.Extensions.Hosting` and
  `Microsoft.Extensions.Http` `10.0.12` → `10.0.13` (patch band).
  **Accepted, not upgraded**: stabilization milestone, no vulnerability, and
  the Hosting train is the DI core of every generated app — a train bump
  needs its own validation run (deferred, not silently dropped).
- Transitive re-verified: `Microsoft.ApplicationInsights 2.23.0` remains
  **test-projects-only** (Integration/UiAutomation/Unit; absent from
  `DevTemWpf.App`); `SkiaSharp.* 3.119` app-only via LiveCharts;
  `SQLitePCLRaw.* 2.1.13`; all direct pins unchanged from the table below.

Single version source: `Directory.Packages.props` (CPM + transitive pinning).

## 1.6.0 re-audit and additions (2026-10-18, `work/1.6.0`)

- `dotnet list package --vulnerable --include-transitive`: **0 vulnerable**
  (all 4 projects). `--deprecated`: **0 deprecated** (all 4 projects).
- **Added** (module-gated, Custom preset only):
  `Microsoft.Identity.Client` 4.91.0 (MIT, verified in the nuspec on
  2026-10-18) for the opt-in auth sample. Public-client only — no secret.
  Excluded (with its module) from Clean/Recommended/Full and from any scaffold
  without `--CustomAuth`, so it is never in the default app output.
- **Not added**: `Microsoft.WindowsAppSDK` (notifications). The 1.6.0 spike
  proved build + unpackaged `Register()`/`Show()` succeed, but the module is
  deferred (D07t) — see `docs/DEFERRED.md`. `Microsoft.ApplicationInsights`
  remains **test-projects-only** (D12 intact; no product telemetry).
- No other pins changed (Serilog/Sqlite/Velopack/WPF-UI re-verified at build).

## Direct dependencies

| Package | Version | Purpose | Upstream | License | TFM fit | Maintenance |
|---|---|---|---|---|---|---|
| `WPF-UI` | 4.3.0 | Primary Fluent UI foundation (ADR-0001) | `github.com/lepoco/wpfui` | MIT (`LICENSE` on main) | Ships `net10.0-windows7.0`; consumer `net11.0-windows10.0.26100` builds 0 warnings | Latest stable 2026-05-04; older 4.x deprecated (critical bugs) |
| `CommunityToolkit.Mvvm` | 8.4.2 | MVVM source generators (ADR-0002) | `github.com/CommunityToolkit/dotnet` | MIT | `net8.0`/`netstandard2.0` (compatible with net11.0) | Stable 2026-03-25 |
| `Microsoft.Extensions.Hosting` | 11.0.1 | Generic Host + DI/config/logging (ADR-0002) | `github.com/dotnet/dotnet` | MIT | `net11.0` | Stable 2026-09-08 (v11 train) |
| `xunit.v3.mtp-v2` | 4.0.4 | Test framework, MTP runner (ADR-0004) | `github.com/xunit/xunit` | Apache-2.0 / MIT (xUnit family; see NOTICE) | `net8.0` (compatible with net11.0) | Stable 2026-10-09 |
| `WPF-UI.DependencyInjection` | 4.3.0 | DI page provider for NavigationView (ADR-0005; v4 has no `IPageService` impl) | `github.com/lepoco/wpfui` | MIT (same repo) | Ships `net10.0`; deps only DI.Abstractions + Abstractions | Stable 2026-05-04, same 4.3.0 line |
| `Xunit.StaFact` | 4.0.24 | STA/Dispatcher test attributes, test-only (ADR-0004 update) | `github.com/AArnott/Xunit.StaFact` | MS-PL (test-only, never shipped) | `net8.0` (compatible with net11.0) | Stable 2026-10-01; used by Avalonia/Roslyn/WPF repos |
| `LiveChartsCore.SkiaSharpView.WPF` | 2.2.0 | Dashboard charting, app-only/isolated (ADR-0010) | `github.com/Live-Charts/LiveCharts2` | MIT | `net8.0-windows` (compatible with net11.0-windows); SkiaSharp 3.119 natives (win-x64 covered) | Stable 2026-06-18; 2.2.0 latest |
| `Serilog` | 4.4.2 | Structured logging core (ADR-0011) | `github.com/serilog/serilog` | Apache-2.0 | net11.0 compatible | Stable |
| `Serilog.Extensions.Hosting` | 11.0.1 | Serilog -> Generic Host bridge | `github.com/serilog/serilog-extensions-hosting` | Apache-2.0 | Matches Hosting 11.x | Stable |
| `Serilog.Sinks.File` | 8.0.0 | Rolling file sink (14-day retention) | `github.com/serilog/serilog-sinks-file` | Apache-2.0 | net11.0 compatible | Stable |
| `Microsoft.Data.Sqlite` | 11.0.1 | Local database (favorites store) | `github.com/dotnet/efcore` | MIT (verified in nuspec) | net11.0; native SQLite win-x64 bundled | Stable 11.0.x band |
| `Microsoft.Extensions.Http` | 11.0.1 | Typed `HttpClient` factory | `github.com/dotnet/runtime` | MIT | Matches Hosting 11.x | Same release train |
| `Velopack` | 1.2.161 | Installer/update engine (explicit flow) | `github.com/velopack/velopack` | MIT | `net10.0` asset, zero net10 deps | Stable 2026-09-29; heavy WPF adoption |
| `WPF-UI.Tray` | 4.3.0 | Tray icon + menu (same vendor) | `github.com/lepoco/wpfui` | MIT (same repo) | `net10.0-windows7.0` asset | Stable 2026-05-04, same 4.3.0 line |
| `Microsoft.Identity.Client` | 4.93.0 | Opt-in MSAL (Entra ID) auth sample, Custom-only (ADR-0017/D-2) | `github.com/AzureAD/microsoft-authentication-library-for-dotnet` | MIT (verified in nuspec 2026-10-18) | `net8.0`/`netstandard2.0` (compatible with net11.0) | Stable 2026-10-18 |
| `FlaUI.Core` | 5.0.0 | UI automation driver, test-only (ADR-0013) | `github.com/FlaUI/FlaUI` | MIT (verified in nupkg LICENSE.txt) | `net8.0-windows` (compatible with net11.0-windows) | Stable; version parity with UIA3 |
| `FlaUI.UIA3` | 5.0.0 | UIA3 automation backend, test-only (ADR-0013) | `github.com/FlaUI/FlaUI` | MIT (same repo) | Inbox Windows UIA, no driver install | Stable |

## Notable transitive dependencies

- `WPF-UI.Abstractions 4.3.0` (MIT, same repo) - sole WPF-UI runtime dep.
- `Microsoft.Extensions.* 11.0.1` graph (~25 packages, MIT) - Hosting's
  config/DI/logging/options closure. Accepted: no smaller stable host exists.
- `Microsoft.Testing.Platform 2.5.1` + extensions (MIT) - MTP runner closure.
- `xunit.v3.* 4.0.4` + `xunit.analyzers 2.2.0` - framework + analyzers
  (one analyzer warning found and fixed during 0.1.0: xUnit1051).
- `Microsoft.ApplicationInsights 2.23.0` - pulled by MTP telemetry extension,
  **test projects only**, never shipped in the app. Revisit if it leaks into
  app output or raises telemetry concerns.
- `SkiaSharp.* 3.119` (+ HarfBuzz, Views.WPF) - chart rendering + win-x64
  natives, app-only via LiveCharts. Accepted: isolated module.
- `System.Drawing.Common` (via Tray on older TFMs; inbox on net11.0-windows) - no action.

## 0.9.0 removal review

Every direct package has a live consumer; nothing removed: WPF-UI (+DI,
+Tray) shells; Mvvm all VMs; Hosting/Config/Options/Binder DI graph; Http
factory; Serilog×3 logging; Sqlite favorites; Velopack updates; LiveCharts
dashboard; xunit/MTP/StaFact/FlaUI test tiers. No duplicate UI suites, no
telemetry packages, no secrets in tree (grep-verified), no bin/obj tracked.

## Deferred candidates (not referenced)

| Package | Future candidate | First need |
|---|---|---|
| `Microsoft.Xaml.Behaviors.Wpf` | 1.1.161 (2026-09-15; roadmap snapshot 1.1.142 is stale) | only if a concrete behavior need appears (none through 0.9.0) |

No overlapping UI suite (ModernWPF/MahApps/Material) is referenced.
Any addition requires PoC + conflict review + license check + ADR.
