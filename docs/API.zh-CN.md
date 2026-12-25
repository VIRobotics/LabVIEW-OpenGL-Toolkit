[← 返回中文 README](../README.zh-CN.md) | [English README](../README.md) | [English Manual](API.md)

# LabVIEW OpenGL Toolkit 1.1 使用手册与 API 参考

## 运行环境

- 适用于 Windows 上的 **LabVIEW 2014 SP1（32 位）** 及 **.NET Framework 4.8**。
- 已发布的 VIPM 安装包（`virobotics_lib_opengl-1.0.0.3.vip`）要求 **LabVIEW 18.0（2018）及以上**，无法在更低版本上安装。本仓库的开源代码可在 LabVIEW 2014 SP1（32 位）上运行；如需在 LabVIEW 2014 上以安装包形式使用，请使用 VIPM 自行打包。
- 控件为 WinForms `UserControl`，程序集为 AnyCPU，内部直接使用 Windows WGL / OpenGL 1.1。
- 不需要安装 OpenTK、额外的原生 DLL 或注册 COM。
- **64 位 LabVIEW 已实测可用。**

## 1. 快速运行示例

### 机械臂示例

直接打开根目录的 [OpenGL Scene Demo.vi](../OpenGL%20Scene%20Demo.vi) 并运行。该 VI 使用 `VIs/Ctl/OpenGL_Ctl.ctl` 中的 .NET 容器引用，串联调用工具包子 VI。随工具包附带两个原始模型文件，程序通过 Current VI's Path 定位 `Models` 目录。

- **Animate joints**：自动摆动关节，关闭后可使用数值控件进行手动控制。
- **Base yaw / Shoulder / Elbow**：设置底座、肩关节、肘关节角度（度）。
- **Tool scale**：缩放从 WRL 导入的夹爪，取值限制在 0.3–3。
- **Fixture X**：沿世界 X 轴平移工件台和 STL 六角工件。
- **Light intensity / Fill light**：调节主光强度、开关补光。
- **Ground grid**：显示或隐藏地面网格。
- **Tool world position**：实时显示夹爪安装点的世界坐标。FPS、对象数与 Last active 为最后一次采样值，在停止后保留。
- **STOP SCENE**：停止程序和 OpenGL 刷新，可再次运行。

鼠标左键拖动环绕观察，右键或中键拖动平移，滚轮缩放，`F` 自动取景，`R` 重置视角。主 VI 的初始化调用 `DemoSupport/Build Robot.vi` 和 `DemoSupport/Build Fixture.vi`，可打开它们的程序框图查看对象树、几何构造、材质和模型导入的具体调用。主 VI 的 While 循环内展示关节变换以及世界矩阵读取。

### 黑洞潮汐瓦解示例

打开根目录的 [Black Hole Tidal Demo.vi](../Black%20Hole%20Tidal%20Demo.vi)。仍使用 `VIs/Ctl/OpenGL_Ctl.ctl` 的 `SceneControl` 引用，OpenGL DLL 提供图元、混合和渲染能力。示例的周期时间、恒星轨迹、潮汐形变、吸积粒子、物质流和喷流全部由原生 LabVIEW 数值运算、For 循环及公式节点计算。

- **Time scale**：模拟速度，0–4；**Particle glow**：动态粒子亮度，0–2.5。
- **Pause time**：暂停模拟时间，继续刷新及操作相机。
- **Tidal stream**、**Bipolar jets**：分别开关物质流、喷流。
- **Cycle %**、**Stellar life %**：28 秒演示周期的进度和恒星剩余程度。
- 每次动画更新包含吸积盘 3,600、潮汐流 1,400 和喷流 1,300 个动态粒子，共 6,300 个。
- `BlackHoleSupport` 内包含 `Build Black Hole Scene.vi` 和八个独立的 LabVIEW 顶点数据计算 VI，便于打开程序框图观察算法。

本示例为艺术化潮汐瓦解过程示意，采用参数化轨迹和粒子分布。实测 LabVIEW 2014 SP1（32 位）前面板运行约 31–36 FPS，暂停、时间倍率、阶段变化、喷流/物质流切换和正常停止均通过。渲染器和 LabVIEW 错误输出均为空。

## 2. 安装面板控件与目录结构

本仓库提供 DLL、源代码、50 个可复用的原生 LabVIEW 子 VI，以及可直接运行的机械臂和黑洞潮汐瓦解示例。已有自定义容器 `VIs/Ctl/OpenGL_Ctl.ctl`，可直接复用。

1. 在 LabVIEW 前面板放置一个 **.NET 容器**。
2. 右键容器，选择插入 .NET 控件，浏览到根目录的 `LabVIEW.OpenGL.dll`。
3. 在控件列表中选择 **`LabVIEW.OpenGL.SceneControl`**。
4. 调整控件大小，将该 .NET 容器保存为 `OpenGL_Ctl.ctl`（可使用其他文件名）。
5. 在框图上，将容器的 .NET 引用端子连接到 `VIs/Scene/Start.vi` 的 `view in`。

请保留 `LabVIEW.OpenGL.dll`、`VIs`、`DemoSupport`、`BlackHoleSupport`、`Models` 和主 VI 的目录关系，将整个工具包一起分发。复制到其他位置后，若 LabVIEW 提示找不到程序集，选择该目录中的 DLL。

### 子 VI 分类目录

`VIs` 下按功能分为 9 个子目录（共 50 个子 VI 与 1 个自定义控件）：

- `Scene`（场景）
- `Geometry`（几何及模型导入）
- `Hierarchy`（对象树）
- `Transform`（变换）
- `Appearance`（外观）
- `Lighting`（光照）
- `Camera`（相机）
- `Vertex Batch`（顶点批次）
- `Ctl`（自定义 .NET 容器控件 `OpenGL_Ctl.ctl`）

## 3. 子 VI 的使用方法

所有子 VI 统一有以下端子。

- **view in / view out**：类型为 `LabVIEW.OpenGL.SceneControl` 的普通 .NET 引用。连接同一个前面板容器的引用，按数据流串联。
- **error in / error out**：LabVIEW 标准错误簇，用来串接调用顺序及传播 .NET 参数、文件、运行异常。
- **Object ID**：I32 整数。添加对象时返回其 ID；对象操作时使用该 ID。每个控件的场景彼此独立，根节点 ID 固定为 0。
- **Parent ID**：父对象的 ID。指定 0 即可在场景根下新建对象。新建组的 ID 可以作为其他对象的父 ID。

坐标采用右手坐标系，Y 轴向上，几何体以自身中心为原点。距离单位由调用者定义，所有几何及位移需使用相同单位。XYZ 均是长度为 3 的一维 DBL 数组。旋转轴同样为 XYZ 数组，旋转角使用度。颜色为 I32 表示的 24 位 RGB，例如十六进制 `0xFF8800` 对应橙色。

### 场景生命周期与相机

| 子 VI | 功能 |
| --- | --- |
| Start | 开启刷新；控件显示时初始化 OpenGL，上屏绘制 |
| Stop | 停止刷新，清空显示；内部对象仍可继续使用 |
| Clear Scene | 删除全部对象和子树，恢复根节点变换 |
| Redraw | 请求一次重绘 |
| Get Status | 返回 Running、FPS、Renderer error、Object count |
| Setup Camera | 输入 Eye XYZ 与 Target XYZ 设置观察位置和目标 |
| Fit View | 根据可见对象的世界坐标包围盒自动取景 |
| Reset View | 恢复默认观察角度、中心及距离 |

操作鼠标左键拖动环绕观察，右键或中键拖动平移，滚轮缩放。用 `F` 键自动取景，`R` 键恢复默认视角。控件默认开启坐标轴、地面网格及一盏白色方向光。

### 添加对象和模型

添加类子 VI 返回新对象 ID。

| 子 VI | 参数（除 view、error 外） |
| --- | --- |
| Add Group | Parent ID、Name |
| Add Box | Parent ID、Name、Size XYZ（宽、高、深） |
| Add Sphere | Parent ID、Name、Radius、Segments |
| Add Cylinder | Parent ID、Name、Radius、Height、Segments |
| Add Cone | Parent ID、Name、Radius、Height、Segments |
| Add Torus | Parent ID、Name、Major radius、Minor radius、Segments |
| Add Mesh | Parent ID、Name、Vertices XYZ flat、Triangle indices |
| Load Model | Parent ID、STL or WRL path（String） |
| Set Mesh | Object ID、Vertices XYZ flat、Triangle indices |

圆柱、圆锥的轴沿 Y 轴，圆环中心线位于 XZ 平面。Segments 取 3 到 256，通常使用 32 或 48。
自定义网格顶点数组排列为 `[x0,y0,z0,x1,y1,z1,...]`。三角形索引是 I32 一维数组，每 3 个元素代表一个三角形，索引从 0 开始。法线由三角形的顶点顺序计算。

### 对象树

| 子 VI | 功能 |
| --- | --- |
| Set Parent | 移动对象至新的父节点，保留自身局部变换；自动拒绝循环父子关系 |
| Get Parent | 返回指定对象的父 ID，根节点父 ID 为 -1 |
| Get Children | 返回指定对象的直接子对象 ID 数组 |
| Set Name / Get Name | 设置、读取对象名 |
| Remove Object | 删除对象及全部后代 |

父对象的平移、旋转、缩放和可见性自动传递给后代。根 ID 0 可用于统一变换全场景；禁止删除或重挂接根。已删除的 ID 不会被场景重新分配。

### 变换

| 子 VI | 功能 |
| --- | --- |
| Set Translation | 绝对平移，父坐标系 |
| Translate | 相对平移，分量累加，父坐标系 |
| Get Translation | 返回 API 设置的局部平移 |
| Set Rotation | 绝对轴角旋转 |
| Rotate | 在当前局部旋转基础上追加轴角旋转 |
| Set Scale | 绝对 XYZ 缩放 |
| Scale | 相对 XYZ 缩放，各分量累乘 |
| Get Scale | 返回 API 设置的局部缩放 |
| Reset Transform | 恢复 API 变换为单位矩阵 |
| Get Local Matrix | 返回局部 4×4 变换矩阵 |
| Get World Matrix | 返回包含所有父节点变换的世界 4×4 矩阵 |

矩阵以 16 个 DBL 的一维数组返回，列主序，平移为索引 12、13、14。局部矩阵按 `T × R × S × 导入变换` 计算。缩放分量支持负值，不能为 0。WRL 文件本身的局部变换作为模型的基础变换保留。

### 外观、光照

| 子 VI | 功能 |
| --- | --- |
| Set Color | 设置单个对象颜色 |
| Set Material | 设置漫反射颜色及高光系数（0–128） |
| Set Visible | 显示或隐藏对象及其后代 |
| Set Wireframe | 对象三角形线框显示 |
| Set Background | 设置背景 RGB |
| Set Grid / Set Axes | 开关地面网格、XYZ 轴 |
| Set Ambient | 全局环境光强度（0–1） |
| Set Light | 配置并开启指定光源，slot 0–7 |
| Enable Light | 单独开启或关闭指定光源 |

`Set Light` 参数包括槽号、Directional、XYZ、RGB、Intensity。Directional 为 True 时，XYZ 是从场景指向光源的世界方向向量；为 False 时是世界空间中的点光源坐标。强度在 0–1 范围内。固定管线支持 8 路光源。

### 通用彩色顶点批次（1.1 新增）

| 子 VI | 参数及说明 |
| --- | --- |
| Add Vertex Batch | Parent ID、Name、Primitive（0 点、1 独立线段、2 线环、3 连续折线、4 三角形、5 三角带、6 三角扇），返回对象 ID |
| Set Vertex Batch | Object ID、XYZRGBA interleaved 一维 DBL 数组，每 7 个数为 `x,y,z,r,g,b,a`，RGBA 范围 0–1；批次缓冲可在每帧整体更新 |
| Set Render Style | Object ID、Blend mode（0 不透明、1 标准透明、2 加法混合）、Point or line size（1–64 像素）、Depth test、Depth write |
| Set Lighting | Object ID、Lighting enabled，设置普通网格是否受场景光照影响；顶点批次直接使用顶点颜色 |
| Set Billboard | Object ID、Billboard enabled，令该对象的局部 XY 平面朝向相机；保留位置与缩放 |
| Set Fit Bounds | Object ID、Include in fit，控制对象几何是否计入自动取景包围盒（例如排除远处星空） |

顶点批次适合点云、粒子、动态轨迹线、色彩网格和发光效果。独立线段数量必须为 2 的倍数，独立三角形数量必须为 3 的倍数。渲染顺序为不透明、标准透明、加法混合三趟，标准透明批次按场景树顺序绘制。典型发光粒子使用 `Blend mode=2`、`Depth test=True`、`Depth write=False`。普通网格的光照路径兼容 1.0 版。

## 4. 模型导入能力

- **STL**：支持标准 ASCII 和二进制格式，导入为一个三角网格。STL 没有统一的单位定义，模型保持文件坐标与尺寸。
- **WRL / VRML97**：支持 `#VRML V2.0 utf8` 的 `Transform`、`Group`、`Shape`、`IndexedFaceSet`（含凹多边形）、`Coordinate`、`Box`、`Sphere`、`Cylinder`、`Cone`、`Appearance` 的漫反射颜色与高光系数、`DEF/USE` 实例，及 `Switch`/`LOD` 的选定几何。导入产生一个模型组，并保留其内部可遍历的父子关系。
- 当前 WRL 导入器为几何与基础材质子集。纹理、顶点颜色、自定义法线、动画、脚本、外部 `Inline` 文件、VRML 1.0、复杂非标准节点、透明材质等功能未实现。遇到未支持的几何或不兼容语法可能返回导入错误。

文件需要从本地路径读取。非常大的模型占用相应的 CPU/内存资源，网格目前为 OpenGL 1.1 顶点数组绘制。

## 5. 典型调用顺序

先在主 VI 使用 .NET 容器端子，将 `view out` 与下一子 VI 的 `view in` 串联，依次连接 `error out` 到 `error in`。

```text
Start → Clear Scene
      → Add Group (parent=0, 返回 group ID)
      → Add Box (parent=group, 返回 box ID)
      → Set Color (box ID)
      → Set Translation (box ID)
      → Add Sphere (parent=group, 返回 sphere ID)
      → Set Translation (sphere ID)
      → Fit View
      → While: Rotate (group ID) / Get Status
      → Stop
```

在正常退出时调用 `Stop`。发生上游 error 时，使用独立的无错误输入调用 `Stop`，并将错误链合并，可以确保停止刷新。前面板容器拥有控件的生命周期，不需要每次对象操作都关闭其引用。

## 6. 源代码与编译

[Source/LabVIEW.OpenGL.csproj](../Source/LabVIEW.OpenGL.csproj) 为 .NET Framework 4.8 类库项目。可通过 Visual Studio 或装有 Framework 4.8 参考程序集的 MSBuild 编译 `Release/AnyCPU`，输出 `LabVIEW.OpenGL.dll`。
DLL API 和子 VI 封装的方法一一对应，类库还公开了 `RenderedFrames` 等只读参数。

## 7. 验证情况

- 已实际使用 32 位 .NET WinForms 测试程序验证几何绘制、多级对象变换、拒绝循环父子关系、STL ASCII / Binary、VRML97 导入、灯光、视图适配、启动、停止、再次启动、大小变化和清空场景。运行帧率约 44 FPS（本次测试小型场景）。
- 本机 LabVIEW 2014 SP1（32 位）在 1.0 版中已生成并串联验证全部 44 个基础子 VI：检查每个 VI 的程序状态和连线板端子，并通过临时测试 VI 串联调用。实测对象父 ID 正确、平移返回 (2, 2, 3)、缩放返回 (4, 2, 2)，模型导入及查询正常，清空前对象数 12，清空后为 0，LabVIEW error cluster 为 `(False, 0, 空字符串)`。
- 使用 `VIs/Ctl/OpenGL_Ctl.ctl` 完成机械臂主 VI，并在 LabVIEW 前面板中实际运行，通过自动关节运动、手动关节角、夹爪缩放、工件位移、灯光、网格切换、正常停止和重新运行测试。实测 34 个场景对象，帧率约 32–37 FPS，LabVIEW 错误簇与渲染器错误输出为空。
- 1.1 版将工具包扩展至 **50 个子 VI**，新增的顶点批次、渲染样式、光照开关、Billboard 及取景包围盒控制已通过黑洞潮汐瓦解示例（6,300 动态粒子，约 31–36 FPS）实测验证。
- 64 位 LabVIEW 已实测可用。
