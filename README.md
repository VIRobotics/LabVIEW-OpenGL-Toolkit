English | [简体中文](README.zh-CN.md)

# LabVIEW OpenGL Toolkit

A Windows 3D visualization toolkit from **VIRobotics**. Embed an OpenGL viewport in a LabVIEW front panel and build interactive scenes with reusable LabVIEW subVIs and a .NET Framework 4.8 rendering library.

## Features

- Scene hierarchy with inherited translation, rotation, and scale
- Primitive shapes, custom meshes, and STL and VRML97 (WRL) geometry import
- Camera controls, materials, wireframes, and up to eight lights
- Colored vertex batches for point clouds, particles, lines, and triangles, with alpha and additive blending
- 50 toolkit subVIs organized by function in [VIs](VIs/)

## Quick start

The toolkit was tested on Windows with **LabVIEW 2014 SP1 (32-bit)** and **.NET Framework 4.8** (64-bit LabVIEW has not been tested yet).

1. Download or clone the repository and keep its directory structure intact.
2. Open one of the example VIs below in LabVIEW and click **Run**.
3. Drag in the viewport to orbit, right- or middle-drag to pan, scroll to zoom, press `F` to fit view, and press `R` to reset view.

| Example | What it shows |
| --- | --- |
| [OpenGL Scene Demo.vi](OpenGL%20Scene%20Demo.vi) | An articulated robot with nested transforms, a WRL gripper, an STL workpiece, and interactive lighting |
| [Black Hole Tidal Demo.vi](Black%20Hole%20Tidal%20Demo.vi) | An artistic tidal disruption animation with LabVIEW-computed stellar motion, an accretion disk, a debris stream, and bipolar jets |

To build your own scene, place a .NET Container on your front panel and select the `LabVIEW.OpenGL.SceneControl` control from `LabVIEW.OpenGL.dll` (or reuse [VIs/Ctl/OpenGL_Ctl.ctl](VIs/Ctl/OpenGL_Ctl.ctl)). Wire the control reference and error cluster through the toolkit subVIs.

## Documentation

- [User Manual & API Reference (简体中文)](docs/API.zh-CN.md) — detailed parameter tables for all 50 subVIs, coordinate/matrix/color conventions, STL/WRL import limits, demo controls, typical call order, and test results.

## Build from source

Open [LabVIEW.OpenGL.csproj](Source/LabVIEW.OpenGL.csproj) in Visual Studio with the .NET Framework 4.8 Developer Pack installed and build the Release configuration. Place the resulting `LabVIEW.OpenGL.dll` beside the example VIs.

## Licensing

This toolkit is **dual-licensed** (with no revenue threshold):

`SPDX-License-Identifier: AGPL-3.0-only OR LicenseRef-VIRobotics-Commercial`

- **GNU AGPL-3.0 (Open-Source)** — See [LICENSE](LICENSE) for the full, unmodified GNU Affero General Public License v3.0 text. Free for open-source, academic, research, and other uses that comply with AGPL-3.0 terms (including source-code disclosure for distributed or network-hosted derivative works).
- **Commercial / Enterprise License** — See [LICENSE-COMMERCIAL](LICENSE-COMMERCIAL) for the full English/Chinese dual-license terms. Required for closed-source products, internal enterprise tools, or bundled/SaaS deployments without AGPL-3.0 source-code disclosure.

| Use Case | GNU AGPL-3.0 ([LICENSE](LICENSE)) | Commercial License ([LICENSE-COMMERCIAL](LICENSE-COMMERCIAL)) |
| --- | :---: | :---: |
| Open-source projects / academic & research use | Free (under AGPL-3.0) | Not required |
| Closed-source commercial products & client deliverables | Not permitted | **Required** |
| Internal company tools (closed-source) | Not permitted | **Required** |
| LabVIEW EXE / Installer / PPL, hardware, or SaaS (closed-source) | Not permitted | **Required** |

## Contact

**VIRobotics**

- Website — [www.virobotics.net](https://www.virobotics.net/)
- Commercial licensing and general inquiries — [lijunqing@virobotics.net](mailto:lijunqing@virobotics.net), [kxli0212@gmail.com](mailto:kxli0212@gmail.com)
