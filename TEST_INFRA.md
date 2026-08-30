# E2E Test Infra: Noctalia Native Platform Desktop Applications Suite

## Test Philosophy
- Opaque-box, requirement-driven testing deriving directly from `ORIGINAL_REQUEST.md` and `macOS Built-In Software Suite.md`.
- Zero tolerance for test skips or flakiness; 100% pass rate with 0 failures (`dotnet test tests/Noctalia.Tests/Noctalia.Tests.csproj`).
- Multi-tier testing methodology:
  - **Tier 1**: Feature Coverage (Isolated unit & functional verification per app feature).
  - **Tier 2**: Boundary & Corner Cases (Division by zero, overflow, empty inputs, tiny/inverted capture coordinates, rapid debouncing, malformed markdown, corrupt image formats).
  - **Tier 3**: Cross-Feature Interactions (Live theming switches while editing/calculating, IPC wakeup with active window, memory register persistence during base switching, stopwatch lap recording during window resize).
  - **Tier 4**: Real-World Application Scenarios (End-to-end full app lifecycle, note creation & search & save, multi-register calc workflow, timezone clock dashboard, screen region capture & clipboard export, quick look image & doc preview).
  - **Tier 5**: White-Box Adversarial Coverage Hardening (Stress test unmanaged buffers, GC allocations, IPC timeout handling, AOT link trimming verification).

## Feature Inventory & Test Mapping
| # | Feature | Source | Tier 1 (Count) | Tier 2 (Count) | Tier 3 (Pairwise) | Tier 4 (Scenario) |
|---|---------|--------|:--------------:|:--------------:|:-----------------:|:-----------------:|
| 1 | `Noctalia.Notes` Core & Folders | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 2 | `Noctalia.Notes` Tagging & Pinning | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 3 | `Noctalia.Notes` Search & Markdown | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 4 | `Noctalia.Notes` Debounced Persistence | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 5 | `Noctalia.Calc` Standard Mode | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 6 | `Noctalia.Calc` Scientific Mode | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 7 | `Noctalia.Calc` Programmer 4-Base & Bitfield | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 8 | `Noctalia.Calc` Memory & History Tape | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 9 | `Noctalia.Calc` Unit & Currency Converter | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 10 | `Noctalia.Clock` World Clock Grid | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 11 | `Noctalia.Clock` Stopwatch & Laps | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 12 | `Noctalia.Clock` Countdown Timer & Presets | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 13 | `Noctalia.Capture` Fullscreen & Window Mode | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 14 | `Noctalia.Capture` Bounding Box Selector | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 15 | `Noctalia.Capture` Delay Shutter & Export | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 16 | `Noctalia.Preview` Image Viewing (Raster/Vector) | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 17 | `Noctalia.Preview` Document & Markdown Viewing | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 18 | `Noctalia.Preview` Pan/Zoom & Page Stepper | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 19 | `Noctalia.Preview` Spacebar Quick Look IPC | ORIGINAL_REQUEST §R1 | 5 | 5 | ✓ | ✓ |
| 20 | Platform Interop (Wayland / Theming / AOT) | ORIGINAL_REQUEST §R2-R4 | 5 | 5 | ✓ | ✓ |

## Test Architecture
- **Test Runner**: `dotnet test tests/Noctalia.Tests/Noctalia.Tests.csproj`
- **Headless Host**: `Avalonia.Headless.XUnit` with `TestApp.cs` and `TestInitializer.cs`
- **Mock Fixtures**: `MockWaylandEnvironment`, `MockNoctaliaIpcServer`, `UnmanagedMemoryHarness`
- **AOT Publish Assertion**: `dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishAot=true -p:TrimMode=link` ensuring all ELF binaries are strictly < 20 MB.
