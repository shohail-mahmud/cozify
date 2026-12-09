<p align="center">
  <img src="docs/icon.png" width="112" height="112" alt="COZIFY icon">
</p>

<h1 align="center">COZIFY</h1>

<p align="center"><b>A cozy pixel campfire that lives on your taskbar.</b></p>

<p align="center">
One tiny fire, one tiny menu, one Uninstall button.<br>
The flame runs faster when your PC works harder.
</p>

---

## What it is

COZIFY is a system tray campfire for Windows. A small pixel fire sits beside your clock and burns quietly all day long, keeping you company while you work.

The flame is a live simulation, so it never loops and never repeats. When your machine is idle the fire breathes slowly and stays small. When the CPU, GPU or memory starts working, the fire grows taller, burns hotter with a white-hot core, and picks up speed. The flame itself is the usage meter, you can read your whole system at a glance without opening a single window.

Hover the fire for a quick look at your stats. Click it for the full menu: live numbers with ASCII bars, a small terminal-styled About page, settings, and one Uninstall button when you are done. No account, no telemetry, no background nonsense. One small exe, and that is the whole app.

---

## The flame

<p align="center"><i>Two styles, one live animation.</i></p>

<table>
<tr>
<td width="50%" align="center">
<img src="docs/screenshots/flame-color.png" alt="Color flame"><br>
<b>Color</b><br>
White-hot core, orange body, red edges. The default.
</td>
<td width="50%" align="center">
<img src="docs/screenshots/flame-mono.png" alt="Mono flame"><br>
<b>Mono</b><br>
Monochrome, flips white or black with your Windows theme.
</td>
</tr>
</table>

---

## The menu

<p align="center"><i>Terminal-styled, and so is the About page.</i></p>

<table>
<tr>
<td width="50%" align="center">
<img src="docs/screenshots/menu.png" alt="COZIFY menu" width="360"><br>
<b>Menu</b><br>
Live stats with ASCII bars.
</td>
<td width="50%" align="center">
<img src="docs/screenshots/about.png" alt="COZIFY about" width="360"><br>
<b>About</b><br>
Credits and links, as a terminal session.
</td>
</tr>
</table>

The menu opens beside the fire, never on top of it.

---

## Features

**The fire** A live fire simulation that never repeats. Flames lick and fork, embers rise, and the fire grows taller and hotter as load climbs, the flame itself is the meter.

**System monitor** CPU, GPU, memory, temperature and network, refreshed every second.

**Flame styles** Color and Mono, switchable at any time.

**Settings** Speed source, FPS limit, temperature unit, flame style, launch at startup. All of it persists.

**Uninstall** From the tray menu or Windows Settings > Apps. Removes the startup entry, the settings and the exe.

---

## Under the hood

| Layer | Detail |
| --- | --- |
| Language | C# on .NET 9, Windows Forms |
| Animation | Live fire simulation on a heat grid, random decay and wind |
| Metrics | Windows performance counters |
| Storage | One small settings file in AppData |
| Size | About 49 MB self contained, about 320 KB with the .NET 9 Desktop Runtime |

No telemetry, no analytics, no network access.

---

## Platform

Windows 10 and Windows 11. 64-bit only.

---

## Build

```powershell
dotnet build COZIFY/COZIFY.csproj -c Release
```

Self contained single file build:

```powershell
dotnet publish COZIFY/COZIFY.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:EnableCompressionInSingleFile=true
```

---

## Credits

Takes inspiration from RunCat, then goes its own way: lighter, cleaner and built around a pixel campfire.

---

## Made by

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/logo-white.png">
    <img src="docs/logo.png" width="150" alt="Shohail Mahmud">
  </picture>
</p>

<p align="center"><b>Shohail Mahmud</b></p>

Instagram: [@shohailmahmud09](https://instagram.com/shohailmahmud09)

Email: nirjonpc@gmail.com

Bugs and feature requests are easiest to send there.

---

## License

Apache License 2.0. See [LICENSE](LICENSE) for the full text.
