# Traffic Light Control Library

Reusable Windows Forms traffic-light control for .NET applications

**Traffic Light Control Library** is a WinForms `UserControl` that renders a red, orange, or green traffic light, runs a configurable countdown, and exposes light-change and real-time countdown events. It is intended for desktop demos, simulations, training projects, and applications that need a lightweight visual state indicator.

[![C#](https://img.shields.io/badge/Language-C%23-512BD4)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8.1-512BD4)](https://learn.microsoft.com/dotnet/framework/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## Screenshots

The control's three visual states are packaged directly in the library resources.

<table>
  <tr>
    <td align="center">
      <img src="Resources/red.png" alt="Traffic light control showing red" width="220"><br>
      <strong>Red</strong>
    </td>
    <td align="center">
      <img src="Resources/Orange.png" alt="Traffic light control showing orange" width="220"><br>
      <strong>Orange</strong>
    </td>
    <td align="center">
      <img src="Resources/Green.png" alt="Traffic light control showing green" width="220"><br>
      <strong>Green</strong>
    </td>
  </tr>
</table>
## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Usage](#usage)
- [Public API](#public-api)
- [Known Limitations](#known-limitations)
- [License](#license)

## Overview

The library contains a `ctrlTrafficLight` WinForms `UserControl` with a timer, countdown label, and state image. By default, it begins in the red state for 10 seconds, changes to orange for 3 seconds, then green for 10 seconds, then orange again before returning to red.

Host applications can:

- Set or read the current light color.
- Configure red, orange, and green durations.
- Start or stop the timer.
- Handle transitions to red, orange, or green.
- Receive countdown/event arguments once per timer tick.

The project does not include a host application or executable demo, so it must be referenced by a separate WinForms application.

## Features

- **Three visual states** — Uses embedded PNG resources for red, orange, and green.
- **Configurable durations** — Independent countdown values for each light.
- **Real-time countdown** — The timer label and countdown event update every second.
- **Light-transition events** — Consumers can respond when the control enters a different state.
- **WinForms toolbox integration** — `ctrlTrafficLight` is a reusable `UserControl`.
- **Custom event arguments** — Transitions expose the current color, configured duration, and countdown value.

## Architecture

```mermaid
flowchart LR
    Host[Host WinForms application] -->|Sets properties| Control[ctrlTrafficLight]
    Control -->|Timer.Tick every second| State[State and countdown logic]
    State -->|Updates image and label| UI[PictureBox and Label]
    State -->|Raises events| Host
```

| Area | Technology |
|---|---|
| Language | C# |
| UI framework | Windows Forms |
| Target | .NET Framework 4.8.1 |
| Project format | Legacy MSBuild `.csproj` |
| Solution | `.slnx` |
| Images | System.Drawing PNG resources |
| License | MIT |

The project is a single-library, single-control implementation. It does not use a dependency-injection framework, database, network service, or external NuGet package.

## Project Structure

```text
.
|-- Properties/
|   |-- AssemblyInfo.cs       Assembly metadata
|   `-- Resources.*           Strongly typed embedded image resources
|-- Resources/
|   |-- red.png               Red traffic-light state
|   |-- Orange.png            Orange traffic-light state
|   `-- Green.png             Green traffic-light state
|-- images/                   README-ready copies of the visual states
|-- ctrlTrafficLight.cs       Control logic and public API
|-- ctrlTrafficLight.Designer.cs
|                             Timer, PictureBox, and Label initialization
|-- UserControl1.cs           Placeholder control
|-- Traffic_Light_Control _Library.csproj
|-- Traffic_Light_Control _Library.slnx
`-- LICENSE
```

## Getting Started

### Prerequisites

- Windows
- Visual Studio with the `.NET desktop development` workload
- .NET Framework 4.8.1 Developer Pack / targeting pack
- A WinForms host project that targets a compatible .NET Framework

The project does not require NuGet restoration.

### Build in Visual Studio

1. Open `Traffic_Light_Control _Library.slnx`.
2. Restore/ensure the .NET Framework 4.8.1 targeting pack is installed.
3. Select **Build > Build Solution**.
4. Use **Debug** or **Release** from the configuration dropdown.
5. Add a reference to `Traffic_Light_Control _Library.dll` from your WinForms project.

The library assembly is emitted under `bin\Debug` or `bin\Release`.

### Build from the Developer Command Prompt

From the repository root:

```bat
msbuild "Traffic_Light_Control _Library.csproj" /t:Build /p:Configuration=Release
```

## Usage

Add `ctrlTrafficLight` to a Windows Forms designer or instantiate it in code.

### Designer usage

1. Add the library project or built assembly to the WinForms project's references.
2. Open the Visual Studio toolbox.
3. Add the `Traffic_Light_Control__Library` namespace components to the toolbox if they do not appear automatically.
4. Drag `ctrlTrafficLight` onto a form.
5. Set `RedTime`, `OrangeTime`, and `GreenTime` in the Properties window or code.

### Code example

```csharp
using System;
using System.Windows.Forms;
using Traffic_Light_Control__Library;

public partial class MainForm : Form
{
    private readonly ctrlTrafficLight trafficLight = new ctrlTrafficLight();

    public MainForm()
    {
        trafficLight.Location = new System.Drawing.Point(20, 20);
        trafficLight.RedTime = 10;
        trafficLight.OrangeTime = 3;
        trafficLight.GreenTime = 10;

        trafficLight.RedLightOn += TrafficLight_RedLightOn;
        trafficLight.OrangeLightOn += TrafficLight_OrangeLightOn;
        trafficLight.GreenLightOn += TrafficLight_GreenLightOn;
        trafficLight.NumberOfScoundRealTime += TrafficLight_Countdown;

        Controls.Add(trafficLight);
        trafficLight.Start();
    }

    private void TrafficLight_RedLightOn(object sender,
        ctrlTrafficLight.TrafficLightEventArgs e)
    {
        Console.WriteLine("Red: " + e.LightDuration + " seconds");
    }

    private void TrafficLight_OrangeLightOn(object sender,
        ctrlTrafficLight.TrafficLightEventArgs e)
    {
        Console.WriteLine("Orange: " + e.LightDuration + " seconds");
    }

    private void TrafficLight_GreenLightOn(object sender,
        ctrlTrafficLight.TrafficLightEventArgs e)
    {
        Console.WriteLine("Green: " + e.LightDuration + " seconds");
    }

    private void TrafficLight_Countdown(object sender,
        ctrlTrafficLight.TrafficLightEventArgs e)
    {
        Console.WriteLine(
            e.CurentLight + ": " + e.CurrentCountDownValue);
    }
}
```

Call `trafficLight.Stop()` to stop the timer.

## Public API

### `ctrlTrafficLight`

| Member | Type | Default | Description |
|---|---|---:|---|
| `CurrentLightColor` | Property | `Red` | Gets or sets the active state. |
| `RedTime` | Property | `10` | Countdown duration for red, in seconds. |
| `OrangeTime` | Property | `3` | Countdown duration for orange, in seconds. |
| `GreenTime` | Property | `10` | Countdown duration for green, in seconds. |
| `Start()` | Method | - | Starts from the configured duration of the current state. |
| `Stop()` | Method | - | Stops the timer. |
| `GetCurrentLightDuration()` | Method | - | Returns the configured duration for the current state. |

### States

```csharp
public enum enLightColors
{
    Red = 0,
    Orange = 1,
    Green = 2
}
```

### Events

| Event | When raised |
|---|---|
| `RedLightOn` | When the state changes to red. |
| `OrangeLightOn` | When the state changes to orange. |
| `GreenLightOn` | When the state changes to green. |
| `NumberOfScoundRealTime` | Every timer tick, including the displayed countdown tick. |

`TrafficLightEventArgs` exposes `CurentLight`, `LightDuration`, and `CurrentCountDownValue`. The public names reflect the source implementation, including the existing spellings `CurentLight` and `NumberOfScoundRealTime`.

## State Cycle

```mermaid
stateDiagram-v2
    [*] --> Red
    Red --> Orange
    Orange --> Green: after red
    Green --> Orange
    Orange --> Red: after green
```

The timer interval is fixed at one second. `Start()` initializes the countdown for the current state and starts the timer. The first red transition event is not raised by `Start()`; transition events are raised after a state change.

## Known Limitations

- The project targets Windows-only `System.Windows.Forms` and cannot run natively on Linux or macOS.
- The repository contains no executable host application or runnable demo.
- No automated tests or CI workflow are currently included.
- `UserControl1` is a generated placeholder and does not implement traffic-light behavior.
- State transitions are a fixed cycle; only the duration of each state is configurable.
- The timer interval is hard-coded to 1,000 ms.
- Public API names contain existing spelling variants, such as `CurentLight` and `NumberOfScoundRealTime`, to preserve compatibility.
- A Linux-only environment cannot verify the WinForms build because the .NET Framework 4.8.1 reference assemblies are unavailable.

## License

Licensed under the [MIT License](LICENSE).
