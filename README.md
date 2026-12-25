English | [简体中文](README.zh-CN.md)

# LabVIEW OpenGL Toolkit

A Windows 3D visualization toolkit from **VIRobotics**. Embed an OpenGL viewport in a LabVIEW front panel and build interactive scenes with reusable LabVIEW subVIs and a .NET Framework 4.8 rendering library.

## Features

- Scene hierarchy with inherited translation, rotation, and scale
- Primitive shapes, custom meshes, and STL and VRML97 (WRL) geometry import
- Camera controls, materials, wireframes, and up to eight lights
- Colored vertex batches for point clouds, particles, lines, and triangles, with alpha and additive blending
- 50 toolkit subVIs organized by function in [VIs](VIs/)

## Screenshots

### Robot scene

![Interactive robot scene with an articulated arm, STL workpiece, and scene controls](docs/images/opengl-scene-demo.jpg)

### Black hole tidal simulation

![Black hole tidal disruption demo with an accretion disk, debris stream, and bipolar jets](docs/images/black-hole-tidal-demo.jpg)

### Toolkit subVIs

![Overview of the toolkit subVIs organized by function](docs/images/toolkit-subvis.jpg)

## Quick start

The toolkit was tested on Windows with **LabVIEW 2014 SP1 (32-bit)** and **.NET Framework 4.8** (64-bit LabVIEW has not been tested yet).

1. Download or clone the repository and keep its directory structure intact.
2. Open one of the example VIs below in LabVIEW and click **Run**.
3. Drag in the viewport to orbit, right- or middle-drag to pan, scroll to zoom, press `F` to fit view, and press `R` to reset view.

### VIPM package

The released VIPM package (`virobotics_lib_opengl-1.0.0.3.vip`) declares **LabVIEW 18.0 (2018) or later**, so VIPM refuses to install it on older versions. The open-source code in this repository — the subVIs under [VIs](VIs/) and the `LabVIEW.OpenGL.dll` rendering library — is developed and tested on **LabVIEW 2014 SP1 (32-bit)**, and cloning the repository is enough to use it there. To install on LabVIEW 2014 as a package, build the package yourself from this repository with VIPM.

| Example | What it shows |
| --- | --- |
| [OpenGL Scene Demo.vi](OpenGL%20Scene%20Demo.vi) | An articulated robot with nested transforms, a WRL gripper, an STL workpiece, and interactive lighting |
| [Black Hole Tidal Demo.vi](Black%20Hole%20Tidal%20Demo.vi) | An artistic tidal disruption animation with LabVIEW-computed stellar motion, an accretion disk, a debris stream, and bipolar jets |

To build your own scene, place a .NET Container on your front panel and select the `LabVIEW.OpenGL.SceneControl` control from `LabVIEW.OpenGL.dll` (or reuse [VIs/Ctl/OpenGL_Ctl.ctl](VIs/Ctl/OpenGL_Ctl.ctl)). Wire the control reference and error cluster through the toolkit subVIs.

## Documentation

- [User Manual & API Reference (English)](docs/API.md) — detailed parameter tables for all 50 subVIs, coordinate/matrix/color conventions, STL/WRL import limits, demo controls, typical call order, and test results.
- [使用手册与 API 参考（简体中文）](docs/API.zh-CN.md) — same content in Chinese.

## Build from source

Open [LabVIEW.OpenGL.csproj](Source/LabVIEW.OpenGL.csproj) in Visual Studio with the .NET Framework 4.8 Developer Pack installed and build the Release configuration. Place the resulting `LabVIEW.OpenGL.dll` beside the example VIs.

## Licensing

This toolkit is **dual-licensed** (with no revenue threshold):

`SPDX-License-Identifier: AGPL-3.0-only OR LicenseRef-VIRobotics-Commercial`

- **GNU AGPL-3.0 (Open-Source)** — See [LICENSE](LICENSE) for the full, unmodified GNU Affero General Public License v3.0 text. It is free of charge for users who comply with its terms. Conveying covered works and remote network interaction with a modified version may trigger Corresponding Source obligations under Sections 4–6 and 13, respectively.
- **Commercial / Enterprise License** — See [LICENSE-COMMERCIAL](LICENSE-COMMERCIAL) for the full English/Chinese dual-license notice. A separate signed Commercial License is required when you want to engage in activities covered by applicable AGPL obligations without complying with them. Merely receiving or running the Software, or purely internal use, does not by itself require a Commercial License.

| Use Case | GNU AGPL-3.0 ([LICENSE](LICENSE)) | Commercial License ([LICENSE-COMMERCIAL](LICENSE-COMMERCIAL)) |
| --- | :---: | :---: |
| Open-source projects / academic & research use | Free (under AGPL-3.0) | Not required |
| Internal use within a single legal entity — no distribution, no remote network interaction | Permitted, no source disclosure required | Not required |
| Distributed closed-source commercial products & client deliverables | Allowed only if all applicable AGPL obligations, including Corresponding Source requirements, are met | **Required** to stay closed-source where AGPL applies |
| Internal tools conveyed to another legal entity (affiliate, subsidiary), or a modified version used by users over a computer network | Corresponding Source must be provided or offered to the applicable recipients or remote users as required by AGPL | **Required** to avoid these obligations |
| Closed-source LabVIEW EXE / Installer / PPL, hardware, or modified SaaS deployments | Allowed only if all applicable AGPL obligations are met | **Required** to stay closed-source where AGPL applies |

AGPL-3.0 attaches no conditions to use that involves neither conveying the software nor remote network interaction with a modified version (Sections 2 and 13), so purely internal use does not require a Commercial License. Separate and independent works in a mere aggregate are not automatically subject to AGPL. This table is a summary; the license texts control.

## Contact

**VIRobotics**

- Website — [www.virobotics.net](https://www.virobotics.net/)
- Commercial licensing and general inquiries — [lijunqing@virobotics.net](mailto:lijunqing@virobotics.net), [kxli0212@gmail.com](mailto:kxli0212@gmail.com)
