# Project: Noctalia Native Platform Desktop Applications Suite

## Architecture
The Noctalia Native Platform Desktop Applications suite expands `noctalia-csharp-ui` with 5 production-ready platform applications natively integrated with the Noctalia Wayland shell and Umbriel compositor.
Each application:
- Inherits from `Noctalia.UI.Controls.NoctaliaWindow` with frameless Wayland styling (`SystemDecorations = SystemDecorations.None`, transparent background, 44px titlebar drag, 8px edge resize).
- Configures `UseNoctaliaWayland(UseDmabufSwapchain = true)` for zero-copy DMA-BUF GPU swapchains.
- Binds to dynamic `NoctaliaTheme` styles (`ControlStyles.axaml`) with in-place `SolidColorBrush.Color` mutation via `NoctaliaThemeWatcher`.
- Employs `NoctaliaDaemonListener` and `NoctaliaIpcClient` for single-instance mutex enforcement and Unix domain socket wakeup dispatching.
- Compiles with .NET 10 Native AOT (`PublishAot=true`, `TrimMode=link`, `IlcTrimMode=link`, `StripSymbols=true`) achieving <20MB standalone ELF binaries, <40MB idle RAM, and <20ms startup latency.

## Feature Inventory
| # | Feature | Description | Milestone | Source |
|---|---------|-------------|-----------|--------|
| 1 | Infrastructure Foundation | `NoctaliaStack.slnx` registration, project templates, `rd.xml`, `Directory.Build.props` integration | M0 | Survey |
| 2 | Packaging & Desktop Integration | XDG `.desktop` entries in `assets/desktop/` for all 5 apps with `StartupWMClass` and `X-Wayland-AppID` | M0 | Survey |
| 3 | Umbriel Compositor Window Rules | SceneFX blur rules (`match.app_id`, `blur = true`, `opacity = 0.92`, `blur_ignore_alpha = 0.1`, floating/size policies) in `assets/umbriel/window-rules.toml` | M0 | Survey |
| 4 | Notes Spatial Sidebar | Folders (All Notes, Personal, Work, Ideas, Archive, Trash) with real-time note counts | M1 | Survey |
| 5 | Notes Tag System | Multi-tag chip categorization (e.g. `#todo`, `#ideas`) and tag filtering | M1 | Survey |
| 6 | Notes Pinning Engine | Pin/unpin note toggling with visual 📌 badge and prioritized pinned section | M1 | Survey |
| 7 | Notes Live Search | Instant debounced search filtering across titles, body content, and tags | M1 | Survey |
| 8 | Notes Markdown Editor & Preview | Dual-mode editor with formatting toolbar (`B`, `I`, `H1`, `H2`, `Code`, `Quote`), word/char counts, and rendered Markdown preview | M1 | Survey |
| 9 | Notes Debounced Persistence | Fast JSON persistence in `~/.config/noctalia/notes/notes.json` with 300ms debounce auto-save | M1 | Survey |
| 10 | Notes Keyboard Shortcuts | Accelerators (`Ctrl+N`, `Ctrl+F`, `Ctrl+P`, `Ctrl+D`, `Ctrl+S`) and single-instance IPC | M1 | Survey |
| 11 | Calc Standard Mode | Arithmetic (+, -, ×, ÷, %, sqrt, +/-, 1/x, parentheses) with decimal support and operator precedence | M2 | Survey |
| 12 | Calc Scientific Engine | Trig (sin, cos, tan, deg/rad), logs (ln, log10, log2), powers (x^y, e^x, 10^x), factorial (n!), constants (π, e) | M2 | Survey |
| 13 | Calc Programmer Mode | Live 4-base conversion (HEX, DEC, OCT, BIN) with word sizes (64-bit QWORD, 32-bit DWORD, 16-bit WORD, 8-bit BYTE) | M2 | Survey |
| 14 | Calc Bitwise & Shifts | Bitwise operations (AND, OR, XOR, NOT, NAND, NOR, XNOR, LSH, RSH, ROL, ROR) with word size masking | M2 | Survey |
| 15 | Calc Bitfield Matrix | 64-bit interactive clickable binary bit matrix with instant cross-base synchronization | M2 | Survey |
| 16 | Calc Memory Registers | Multi-register memory operations (`MC`, `MR`, `M+`, `M-`, `MS`) with `M` badge | M2 | Survey |
| 17 | Calc History Tape | Chronological calculation tape with timestamps, expression replay, and card recall | M2 | Survey |
| 18 | Calc Unit Converter | Multi-category converter (Length, Mass, Temperature, Volume, Data Storage, Speed, Currency) | M2 | Survey |
| 19 | Clock World Clock Grid | Multi-timezone city grid with dual Vector Analog Clock dials and Digital displays | M3 | Survey |
| 20 | Clock Vector Analog Dial | GPU-rendered circular clock face with smooth vector hour/minute/second hands | M3 | Survey |
| 21 | Clock High-Precision Stopwatch | Millisecond-precision chronometer (`00:00:00.000`) with Start/Pause/Resume/Reset | M3 | Survey |
| 22 | Clock Lap Splits Table | Lap recorder with lap duration, overall split, and fastest (green) / slowest (red) lap badges | M3 | Survey |
| 23 | Clock Countdown Progress Ring | Visual countdown timer using `NoctaliaCountdownRing` displaying radial arc progress | M3 | Survey |
| 24 | Clock Countdown Presets | Quick preset duration chips (1m, 5m, 10m, 15m, 25m Pomodoro, 30m, 1h) | M3 | Survey |
| 25 | Clock Timer Completion Trigger | Visual completion pulse banner and shell IPC desktop notification trigger (`noctalia msg notify`) | M3 | Survey |
| 26 | Capture Fullscreen Mode | Fullscreen display buffer snapshot capture | M4 | Survey |
| 27 | Capture Window Selector | Interactive window surface hover and capture selection | M4 | Survey |
| 28 | Capture Bounding Box Area Selector | Semi-transparent overlay with crosshair cursor and live dimension coordinate tooltips | M4 | Survey |
| 29 | Capture Countdown Delay Timer | Configurable delay timer (0s, 3s, 5s, 10s) with visual numeric countdown | M4 | Survey |
| 30 | Capture Image & Clipboard Export | Export snapshots to `~/Pictures/Screenshots/` (PNG, JPEG, WebP) and Wayland clipboard copy | M4 | Survey |
| 31 | Capture Video Recording Dispatch | Screen/region video recording control interfacing with `gpu-screen-recorder` / PipeWire | M4 | Survey |
| 32 | Preview Zero-Copy Image Viewing | High-speed raster and vector image decoding/viewing (PNG, JPEG, WebP, SVG, BMP, GIF) | M5 | Survey |
| 33 | Preview Document & Code Viewing | Plain text, source code syntax view, Markdown rendering, and PDF multi-page viewing | M5 | Survey |
| 34 | Preview Viewport Pan & Zoom | Viewport controls: Zoom In/Out, Zoom to Fit, Actual Size (100%), smooth pan drag, 90° rotation | M5 | Survey |
| 35 | Preview Document Page Navigation | Stepper controls for multi-page documents (Previous, Next, Direct Jump) | M5 | Survey |
| 36 | Preview Spacebar Quick Look IPC | Single-instance Unix socket daemon listener for instant Spacebar preview triggering in <20ms | M5 | Survey |
| 37 | E2E Test Suite Tiers 1-4 | Automated test pyramid execution (Unit, Boundary, Pairwise, Real-world workloads) | M6 | Survey |
| 38 | Tier 5 Adversarial Hardening & AOT | White-box adversarial testing, 100% test pass rate, and <20MB Native AOT binary verification | M6 | Survey |

## Milestones
| # | Name | Scope | Dependencies | Status |
|---|------|-------|-------------|--------|
| M0 | Infrastructure & Packaging | Solution configuration, `.desktop` entries, `window-rules.toml`, test harness updates | none | DONE |
| M1 | Noctalia.Notes | Sidebar folders/tags, pin/unpin, live search, markdown preview, debounced auto-save JSON persistence, shortcuts, unit tests | M0 | PLANNED |
| M2 | Noctalia.Calc | Standard, Scientific, Programmer (HEX/DEC/OCT/BIN, bitfield matrix, word sizes), Memory registers, History tape, Unit converter, unit tests | M0 | PLANNED |
| M3 | Noctalia.Clock | World Clock with vector analog dial, millisecond Stopwatch with lap splits, Countdown Timer with ring & presets & notify, unit tests | M0 | PLANNED |
| M4 | Noctalia.Capture | Fullscreen/window/box region overlay with live tooltips, 3s/5s/10s delay timer, PNG/JPEG/WebP & clipboard export, video dispatcher, unit tests | M0 | PLANNED |
| M5 | Noctalia.Preview | Zero-copy image viewer, Document/Code/MD/PDF viewer, Pan/Zoom/Fit viewport, Spacebar Quick Look single-instance IPC, unit tests | M0 | PLANNED |
| M6 | Final Milestone | Pass 100% E2E test suite (Tiers 1-4), Tier 5 Adversarial coverage hardening, Native AOT compilation <20MB verification | M1, M2, M3, M4, M5 | PLANNED |

## Interface Contracts

### Shell IPC & Single-Instance Contract
- **Socket Path**: `$XDG_RUNTIME_DIR/noctalia-app-com.noctalia.<app_name>.sock`
- **Protocol**: Single newline-terminated UTF-8 JSON payload or plain CLI argument string (`preview <path>`, `new-note`, `calculate <expr>`, `timer <seconds>`).
- **Response**: `OK\n` or error string. Maximum payload: 64 KB.

### Theming Contract
- **File**: `~/.config/noctalia-csharp-ui/colors.json`
- **Tokens**: `primary`, `on_primary`, `surface`, `on_surface`, `surface_variant`, `on_surface_variant`, `outline`, `error`, `on_error`.
- **Update Mechanism**: `NoctaliaThemeWatcher` (50ms debounce) -> `MatugenTokenParser` (zero-alloc `Utf8JsonReader`) -> `NoctaliaTheme.UpdateBrushes(palette)` on UI thread.

### Windowing & Compositor Contract
- **Base Class**: `Noctalia.UI.Controls.NoctaliaWindow`
- **Wayland App ID**: `com.noctalia.<app_name>`
- **Compositor Rule**: `[[window_rule]]` with `match.app_id = "^com\\.noctalia\\.<app_name>$"`, `blur = true`, `opacity = 0.92`, `blur_ignore_alpha = 0.1`.

## Code Layout
```
src/Apps/
├── Noctalia.Notes/
│   ├── Noctalia.Notes.csproj
│   ├── Program.cs
│   ├── App.axaml / App.axaml.cs
│   ├── MainWindow.axaml / MainWindow.axaml.cs
│   ├── Models/ (NoteItem.cs, NoteFolder.cs, NoteTag.cs)
│   ├── ViewModels/ (NotesViewModel.cs, NoteEditorViewModel.cs)
│   ├── Services/ (NotesStorageService.cs, MarkdownRenderer.cs)
│   └── runtimeconfig.template.json
├── Noctalia.Calc/
│   ├── Noctalia.Calc.csproj
│   ├── Program.cs
│   ├── App.axaml / App.axaml.cs
│   ├── MainWindow.axaml / MainWindow.axaml.cs
│   ├── Models/ (CalcMode.cs, HistoryEntry.cs, WordSize.cs)
│   ├── ViewModels/ (CalcViewModel.cs, UnitConverterViewModel.cs)
│   ├── Services/ (StandardCalcEngine.cs, ScientificCalcEngine.cs, ProgrammerCalcEngine.cs, UnitConverterService.cs)
│   └── runtimeconfig.template.json
├── Noctalia.Clock/
│   ├── Noctalia.Clock.csproj
│   ├── Program.cs
│   ├── App.axaml / App.axaml.cs
│   ├── MainWindow.axaml / MainWindow.axaml.cs
│   ├── Controls/ (VectorAnalogClock.cs)
│   ├── Models/ (WorldClockCity.cs, LapRecord.cs, TimerPreset.cs)
│   ├── ViewModels/ (ClockViewModel.cs, WorldClockViewModel.cs, StopwatchViewModel.cs, TimerViewModel.cs)
│   └── runtimeconfig.template.json
├── Noctalia.Capture/
│   ├── Noctalia.Capture.csproj
│   ├── Program.cs
│   ├── App.axaml / App.axaml.cs
│   ├── MainWindow.axaml / MainWindow.axaml.cs
│   ├── Models/ (CaptureMode.cs, CaptureRegion.cs)
│   ├── ViewModels/ (CaptureViewModel.cs)
│   ├── Services/ (ScreenCaptureService.cs, ImageExportService.cs, VideoRecordingDispatcher.cs)
│   └── runtimeconfig.template.json
└── Noctalia.Preview/
    ├── Noctalia.Preview.csproj
    ├── Program.cs
    ├── App.axaml / App.axaml.cs
    ├── MainWindow.axaml / MainWindow.axaml.cs
    ├── Models/ (PreviewFileType.cs, PreviewDocument.cs)
    ├── ViewModels/ (PreviewViewModel.cs)
    ├── Services/ (ImagePreviewService.cs, DocumentPreviewService.cs, QuickLookIpcHandler.cs)
    └── runtimeconfig.template.json

assets/
├── desktop/
│   ├── com.noctalia.notes.desktop
│   ├── com.noctalia.calc.desktop
│   ├── com.noctalia.clock.desktop
│   ├── com.noctalia.capture.desktop
│   └── com.noctalia.preview.desktop
└── umbriel/
    └── window-rules.toml

tests/Noctalia.Tests/
├── Unit/
│   ├── F21_NoctaliaNotesTests.cs
│   ├── F22_NoctaliaCalcTests.cs
│   ├── F23_NoctaliaClockTests.cs
│   ├── F24_NoctaliaCaptureTests.cs
│   └── F25_NoctaliaPreviewTests.cs
├── Integration/
│   └── F21_F25_AppsWorkflowEdgeTests.cs
├── Tier3_Pairwise/
│   └── AppsSharedContractsTests.cs
└── Benchmarks/
    └── Scenario6_AppSuiteStartupAndMemoryTests.cs
```
