# 🎛️ Noctalia C# Avalonia UI Framework & App Suite

Native C# .NET 10 & Avalonia UI desktop application framework and control suite designed for the **Noctalia Wayland Desktop Shell**.

## 🎨 Theme & Palette Architecture
Built on Material 3 design tokens:
- **Primary (Noctalia Gold)**: `#FFF59B`
- **Surface (Midnight Deep Navy)**: `#070722`
- **SurfaceVariant (Indigo Container)**: `#11112D`
- **Secondary (Soft Periwinkle)**: `#A9AEFE`
- **Hover / Tertiary (Mint Green)**: `#9BFECE`
- **Error (Coral Pink)**: `#FD4663`

## 📦 Suite Applications
1. **`Noctalia.Files`**: Native file manager with path breadcrumb bar, places sidebar, and status bar tile zoom slider.
2. **`Noctalia.Write`**: WordPad-style rich text editor with typography formatting toolbar and status bar font size slider.
3. **`Noctalia.About`**: "About Computer" telemetry card suite with live CPU load graphs and Quick Controls slider tab.
4. **`Noctalia.ScrollBarLab`**: Isolated component diagnostic lab for `NoctaliaScrollBar`, `NoctaliaSlider`, and the **Noctalia Transparency & Glass Blur Engine**.

## 🎛️ Custom Controls & Features
- **`NoctaliaSlider`**: Dynamic Canvas thumb positioning, continuous pointer capture dragging, discrete tick snapping, and interactive mute icon toggle.
- **`NoctaliaSliderMenu`**: Quick control panel for audio volume, brightness, mic gain, and display scaling.
- **`NoctaliaScrollBar`**: Primitive RangeBase control with thumb hover enlargement transitions.
- **`NoctaliaWindow`**: Frameless window decoration with 8px edge drag resizing and Wayland glass blur backdrop hints.

## 🛠️ Building & Running
Requires .NET 10 SDK:
```bash
dotnet build NoctaliaStack.slnx
dotnet run --project src/Apps/Noctalia.ScrollBarLab/Noctalia.ScrollBarLab.csproj
```
