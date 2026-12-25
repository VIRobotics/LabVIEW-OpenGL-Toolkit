[← Back to English README](../README.md) | [简体中文手册](API.zh-CN.md)

# LabVIEW OpenGL Toolkit 1.1 — User Manual & API Reference

## Requirements

- **LabVIEW 2014 SP1 (32-bit)** on Windows with **.NET Framework 4.8**.
- The released VIPM package (`virobotics_lib_opengl-1.0.0.3.vip`) requires **LabVIEW 18.0 (2018) or later** and will not install on older versions. The open-source code in this repository runs on LabVIEW 2014 SP1 (32-bit); to install on LabVIEW 2014 as a package, build the package yourself with VIPM.
- The control is a WinForms `UserControl` in an AnyCPU assembly that uses Windows WGL / OpenGL 1.1 directly.
- No OpenTK, no extra native DLLs, and no COM registration required.
- **64-bit LabVIEW has been tested and works.**

## 1. Running the examples

### Robot arm example

Open [OpenGL Scene Demo.vi](../OpenGL%20Scene%20Demo.vi) in the repository root and run it. The VI uses the .NET container reference in `VIs/Ctl/OpenGL_Ctl.ctl` and chains the toolkit subVIs. Two model files ship with the toolkit; the VI locates the `Models` directory through Current VI's Path.

- **Animate joints**: swings the joints automatically; turn it off to drive the joints with the numeric controls.
- **Base yaw / Shoulder / Elbow**: set the base, shoulder, and elbow angles in degrees.
- **Tool scale**: scales the gripper imported from WRL, clamped to 0.3–3.
- **Fixture X**: translates the fixture table and the STL hex workpiece along the world X axis.
- **Light intensity / Fill light**: adjusts the key light intensity and switches the fill light on or off.
- **Ground grid**: shows or hides the ground grid.
- **Tool world position**: live world coordinates of the gripper mount point. FPS, object count, and Last active hold the last sampled values and are kept after the VI stops.
- **STOP SCENE**: stops the VI and the OpenGL refresh; the VI can be run again.

Left-drag to orbit, right- or middle-drag to pan, scroll to zoom, `F` to fit the view, `R` to reset it. The main VI initializes by calling `DemoSupport/Build Robot.vi` and `DemoSupport/Build Fixture.vi`; open their block diagrams to see how the object tree, geometry, materials, and model import are wired. The While loop of the main VI shows joint transforms and world-matrix reads.

### Black hole tidal disruption example

Open [Black Hole Tidal Demo.vi](../Black%20Hole%20Tidal%20Demo.vi) in the repository root. It uses the same `SceneControl` reference from `VIs/Ctl/OpenGL_Ctl.ctl`; the OpenGL DLL provides primitives, blending, and rendering. The cycle timing, stellar trajectory, tidal deformation, accretion particles, debris stream, and jets are all computed with native LabVIEW numeric operations, For loops, and formula nodes.

- **Time scale**: simulation speed, 0–4. **Particle glow**: dynamic particle brightness, 0–2.5.
- **Pause time**: pauses simulation time while rendering and camera control continue.
- **Tidal stream**, **Bipolar jets**: switch the debris stream and the jets on or off.
- **Cycle %**, **Stellar life %**: progress through the 28-second demo cycle and how much of the star remains.
- Each animation update contains 3,600 accretion disk particles, 1,400 tidal stream particles, and 1,300 jet particles — 6,300 in total.
- `BlackHoleSupport` contains `Build Black Hole Scene.vi` and eight standalone LabVIEW VIs that compute the vertex data, so you can open their block diagrams to read the algorithms.

This example is an artistic illustration of a tidal disruption event, built from parameterized trajectories and particle distributions. Measured on a LabVIEW 2014 SP1 (32-bit) front panel it runs at about 31–36 FPS; pause, time scale, phase changes, jet/stream toggles, and normal stop all passed. Both the renderer and the LabVIEW error output were empty.

## 2. Installing the panel control and directory layout

The repository provides the DLL, the source code, 50 reusable native LabVIEW subVIs, and the ready-to-run robot arm and black hole demos. A custom container, `VIs/Ctl/OpenGL_Ctl.ctl`, is included and can be reused as is.

1. Place a **.NET Container** on the LabVIEW front panel.
2. Right-click the container, choose Insert .NET Control, and browse to `LabVIEW.OpenGL.dll` in the repository root.
3. Select **`LabVIEW.OpenGL.SceneControl`** from the control list.
4. Resize the control and save the .NET container as `OpenGL_Ctl.ctl` (any file name works).
5. On the block diagram, wire the container's .NET reference terminal to `view in` of `VIs/Scene/Start.vi`.

Keep the relative layout of `LabVIEW.OpenGL.dll`, `VIs`, `DemoSupport`, `BlackHoleSupport`, `Models`, and the main VIs, and distribute the toolkit as a whole. If LabVIEW reports that the assembly cannot be found after copying the toolkit elsewhere, select the DLL from that directory.

### SubVI directories

`VIs` is split into 9 subdirectories by function (50 subVIs plus 1 custom control):

- `Scene`
- `Geometry` (geometry and model import)
- `Hierarchy` (object tree)
- `Transform`
- `Appearance`
- `Lighting`
- `Camera`
- `Vertex Batch`
- `Ctl` (the custom .NET container control `OpenGL_Ctl.ctl`)

## 3. Using the subVIs

Every subVI has the same terminals.

- **view in / view out**: a plain .NET reference of type `LabVIEW.OpenGL.SceneControl`. Wire the reference of the same front panel container through the chain, following data flow.
- **error in / error out**: standard LabVIEW error clusters, used to order the calls and to propagate .NET argument, file, and runtime exceptions.
- **Object ID**: I32. Adding an object returns its ID; object operations take that ID. Each control owns an independent scene, and the root node ID is always 0.
- **Parent ID**: the ID of the parent object. Use 0 to create an object under the scene root. The ID of a new group can be used as the parent ID of other objects.

Coordinates are right-handed with Y up, and each geometry is centered on its own origin. The distance unit is defined by the caller; all geometry and translations must use the same unit. XYZ is always a 1D DBL array of length 3. Rotation axes are XYZ arrays as well, and rotation angles are in degrees. Colors are 24-bit RGB stored in an I32; for example the hex value `0xFF8800` is orange.

### Scene lifecycle and camera

| SubVI | Function |
| --- | --- |
| Start | Starts the refresh; initializes OpenGL when the control is shown and draws to the panel |
| Stop | Stops the refresh and clears the display; the internal objects remain usable |
| Clear Scene | Deletes all objects and subtrees and restores the root transform |
| Redraw | Requests a single redraw |
| Get Status | Returns Running, FPS, Renderer error, and Object count |
| Setup Camera | Takes Eye XYZ and Target XYZ to set the eye position and target |
| Fit View | Fits the view to the world-space bounding box of the visible objects |
| Reset View | Restores the default view angle, center, and distance |

Left-drag to orbit, right- or middle-drag to pan, and scroll to zoom. Press `F` to fit the view and `R` to reset it. The control enables the axes, the ground grid, and one white directional light by default.

### Adding objects and models

The add subVIs return the new object ID.

| SubVI | Parameters (besides view and error) |
| --- | --- |
| Add Group | Parent ID, Name |
| Add Box | Parent ID, Name, Size XYZ (width, height, depth) |
| Add Sphere | Parent ID, Name, Radius, Segments |
| Add Cylinder | Parent ID, Name, Radius, Height, Segments |
| Add Cone | Parent ID, Name, Radius, Height, Segments |
| Add Torus | Parent ID, Name, Major radius, Minor radius, Segments |
| Add Mesh | Parent ID, Name, Vertices XYZ flat, Triangle indices |
| Load Model | Parent ID, STL or WRL path (String) |
| Set Mesh | Object ID, Vertices XYZ flat, Triangle indices |

Cylinders and cones are aligned with the Y axis, and the centerline of a torus lies in the XZ plane. Segments ranges from 3 to 256; 32 or 48 is typical.
Custom mesh vertices are laid out as `[x0,y0,z0,x1,y1,z1,...]`. Triangle indices are a 1D I32 array in which every 3 elements form one triangle, starting at index 0. Normals are computed from the vertex order of each triangle.

### Object tree

| SubVI | Function |
| --- | --- |
| Set Parent | Moves an object under a new parent and keeps its own local transform; cyclic parent-child relations are rejected automatically |
| Get Parent | Returns the parent ID of an object; the parent ID of the root is -1 |
| Get Children | Returns the array of direct child IDs of an object |
| Set Name / Get Name | Sets and reads the object name |
| Remove Object | Deletes an object and all of its descendants |

Translation, rotation, scale, and visibility of a parent are passed down to its descendants automatically. Root ID 0 can be used to transform the whole scene at once; deleting or reparenting the root is not allowed. Deleted IDs are never reassigned by the scene.

### Transform

| SubVI | Function |
| --- | --- |
| Set Translation | Absolute translation in the parent frame |
| Translate | Relative translation, components accumulate, in the parent frame |
| Get Translation | Returns the local translation set through the API |
| Set Rotation | Absolute axis-angle rotation |
| Rotate | Appends an axis-angle rotation on top of the current local rotation |
| Set Scale | Absolute XYZ scale |
| Scale | Relative XYZ scale, components multiply |
| Get Scale | Returns the local scale set through the API |
| Reset Transform | Resets the API transform to the identity matrix |
| Get Local Matrix | Returns the local 4×4 transform matrix |
| Get World Matrix | Returns the world 4×4 matrix including all parent transforms |

Matrices are returned as a 1D array of 16 DBL values in column-major order, with translation at indices 12, 13, and 14. The local matrix is computed as `T × R × S × import transform`. Scale components may be negative but must not be 0. The local transform stored in a WRL file is kept as the base transform of the model.

### Appearance and lighting

| SubVI | Function |
| --- | --- |
| Set Color | Sets the color of a single object |
| Set Material | Sets the diffuse color and the specular coefficient (0–128) |
| Set Visible | Shows or hides an object and its descendants |
| Set Wireframe | Displays the object's triangles as a wireframe |
| Set Background | Sets the background RGB |
| Set Grid / Set Axes | Switches the ground grid and the XYZ axes on or off |
| Set Ambient | Global ambient light intensity (0–1) |
| Set Light | Configures and enables the given light, slot 0–7 |
| Enable Light | Enables or disables a single light |

`Set Light` takes the slot number, Directional, XYZ, RGB, and Intensity. When Directional is True, XYZ is the world direction vector pointing from the scene toward the light; when it is False, XYZ is the position of a point light in world space. Intensity ranges from 0 to 1. The fixed pipeline supports 8 lights.

### Colored vertex batches (new in 1.1)

| SubVI | Parameters and notes |
| --- | --- |
| Add Vertex Batch | Parent ID, Name, Primitive (0 points, 1 independent segments, 2 line loop, 3 line strip, 4 triangles, 5 triangle strip, 6 triangle fan); returns the object ID |
| Set Vertex Batch | Object ID, interleaved XYZRGBA 1D DBL array, 7 values per vertex as `x,y,z,r,g,b,a`, RGBA in 0–1; the whole batch buffer can be replaced every frame |
| Set Render Style | Object ID, Blend mode (0 opaque, 1 standard transparency, 2 additive), Point or line size (1–64 pixels), Depth test, Depth write |
| Set Lighting | Object ID, Lighting enabled; controls whether a regular mesh is affected by scene lighting; vertex batches use their vertex colors directly |
| Set Billboard | Object ID, Billboard enabled; makes the object's local XY plane face the camera while keeping position and scale |
| Set Fit Bounds | Object ID, Include in fit; controls whether the object's geometry counts toward the auto-fit bounding box (for example to exclude a distant starfield) |

Vertex batches suit point clouds, particles, dynamic trajectories, colored meshes, and glow effects. The number of independent segments must be a multiple of 2 and the number of independent triangles a multiple of 3. Rendering runs in three passes — opaque, standard transparency, additive — and standard transparent batches are drawn in scene tree order. Typical glowing particles use `Blend mode=2`, `Depth test=True`, `Depth write=False`. The lighting path of regular meshes is compatible with version 1.0.

## 4. Model import

- **STL**: standard ASCII and binary formats are supported, imported as a single triangle mesh. STL defines no unit, so the model keeps the coordinates and size of the file.
- **WRL / VRML97**: for `#VRML V2.0 utf8` files, the importer supports `Transform`, `Group`, `Shape`, `IndexedFaceSet` (including concave polygons), `Coordinate`, `Box`, `Sphere`, `Cylinder`, `Cone`, the diffuse color and specular coefficient of `Appearance`, `DEF/USE` instances, and the selected geometry of `Switch`/`LOD`. Import produces one model group and keeps its internal traversable parent-child structure.
- The current WRL importer covers a subset of geometry and basic materials. Textures, vertex colors, custom normals, animation, scripts, external `Inline` files, VRML 1.0, complex non-standard nodes, and transparent materials are not implemented. Unsupported geometry or incompatible syntax may return an import error.

Files are read from a local path. Very large models consume correspondingly more CPU and memory; meshes are currently drawn with OpenGL 1.1 vertex arrays.

## 5. Typical call order

Start from the .NET container terminal in the main VI, chain `view out` into the `view in` of the next subVI, and wire `error out` into `error in` the same way.

```text
Start → Clear Scene
      → Add Group (parent=0, returns group ID)
      → Add Box (parent=group, returns box ID)
      → Set Color (box ID)
      → Set Translation (box ID)
      → Add Sphere (parent=group, returns sphere ID)
      → Set Translation (sphere ID)
      → Fit View
      → While: Rotate (group ID) / Get Status
      → Stop
```

Call `Stop` on a normal exit. If an upstream error occurred, call `Stop` separately with no error input and merge the error chains; this guarantees that the refresh stops. The front panel container owns the control's lifetime, so there is no need to close its reference after each object operation.

## 6. Source code and build

[Source/LabVIEW.OpenGL.csproj](../Source/LabVIEW.OpenGL.csproj) is a .NET Framework 4.8 class library project. Build `Release/AnyCPU` with Visual Studio or with MSBuild that has the Framework 4.8 reference assemblies installed; the output is `LabVIEW.OpenGL.dll`.
The DLL API maps one to one onto the methods wrapped by the subVIs, and the library also exposes read-only properties such as `RenderedFrames`.

## 7. Verification

- A 32-bit .NET WinForms test program was used to verify geometry drawing, multi-level object transforms, rejection of cyclic parent-child relations, STL ASCII/binary and VRML97 import, lighting, view fitting, start, stop, restart, resize, and clearing the scene. It ran at about 44 FPS (a small test scene).
- On LabVIEW 2014 SP1 (32-bit), all 44 basic subVIs of version 1.0 were built and verified in a chain: each VI's run state and connector pane terminals were checked, and temporary test VIs called them in sequence. Measured results: correct parent IDs, translation returning (2, 2, 3), scale returning (4, 2, 2), model import and queries working, 12 objects before clearing and 0 after, and a LabVIEW error cluster of `(False, 0, empty string)`.
- The robot arm main VI was built with `VIs/Ctl/OpenGL_Ctl.ctl` and actually run on a LabVIEW front panel, testing automatic joint motion, manual joint angles, gripper scale, workpiece translation, lighting, grid toggle, normal stop, and re-run. Measured: 34 scene objects, about 32–37 FPS, and empty LabVIEW error clusters and renderer error output.
- Version 1.1 extends the toolkit to **50 subVIs**; the new vertex batches, render styles, lighting switch, billboard, and fit-bounds control were verified in the black hole tidal disruption demo (6,300 dynamic particles, about 31–36 FPS).
- 64-bit LabVIEW has been tested and works.
