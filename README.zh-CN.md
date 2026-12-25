[English](README.md) | 简体中文

# LabVIEW OpenGL Toolkit

由 **VIRobotics** 开发的 Windows 3D 可视化工具包。可在 LabVIEW 前面板中嵌入 OpenGL 视口，配合可复用的 LabVIEW 子 VI 和 .NET Framework 4.8 渲染库构建交互式三维场景。

## 主要特性

- 支持平移、旋转与缩放继承的场景对象层级树
- 内置基础几何体、自定义网格，支持 STL 与 VRML97（WRL）模型导入
- 相机控制、材质、线框显示以及最多 8 路光源
- 支持点云、粒子、线段与三角形的彩色顶点批次，并提供透明与加法混合
- 按功能分类整理的 50 个工具包子 VI，位于 [VIs](VIs/)

## 界面预览

### 机械臂场景

![包含多关节机械臂、STL 工件和场景控制面板的交互式三维场景](docs/images/opengl-scene-demo.jpg)

### 黑洞潮汐模拟

![包含吸积盘、物质流和双极喷流的黑洞潮汐瓦解演示](docs/images/black-hole-tidal-demo.jpg)

### 工具包子 VI

![按功能分类整理的工具包子 VI 总览](docs/images/toolkit-subvis.jpg)

## 快速开始

本工具包已在 Windows 上使用 **.NET Framework 4.8**，分别在 **LabVIEW 2014 SP1（32 位）** 与 **64 位 LabVIEW** 环境下实测通过。

1. 下载或克隆本仓库，并保持原有目录结构完整。
2. 在 LabVIEW 中打开下方任一示例 VI，点击 **Run** 运行。
3. 在视口中左键拖动环绕观察，右键或中键拖动平移，滚轮缩放，按 `F` 自动取景，按 `R` 重置视角。

### VIPM 安装包

已发布的 VIPM 安装包（`virobotics_lib_opengl-1.0.0.3.vip`）声明要求 **LabVIEW 18.0（2018）及以上**，因此 VIPM 无法在更低版本上安装。本仓库的开源代码（[VIs](VIs/) 下的子 VI 与 `LabVIEW.OpenGL.dll` 渲染库）是在 **LabVIEW 2014 SP1（32 位）** 上开发并实测的，直接克隆仓库即可在该版本使用。如需在 LabVIEW 2014 上以安装包形式使用，请使用 VIPM 自行打包。

| 示例 | 内容说明 |
| --- | --- |
| [OpenGL Scene Demo.vi](OpenGL%20Scene%20Demo.vi) | 多级变换机械臂示例，含 WRL 夹爪、STL 工件与交互式光照 |
| [Black Hole Tidal Demo.vi](Black%20Hole%20Tidal%20Demo.vi) | 艺术化黑洞潮汐瓦解动画，由 LabVIEW 原生计算恒星运动、吸积盘、物质流与双极喷流 |

如需构建自定义场景，请在前面板放置一个 .NET 容器，并从 `LabVIEW.OpenGL.dll` 中选择 `LabVIEW.OpenGL.SceneControl` 控件（也可直接复用 [VIs/Ctl/OpenGL_Ctl.ctl](VIs/Ctl/OpenGL_Ctl.ctl)），随后将控件引用与错误簇串联接入工具包子 VI。

## 详细文档

- [使用手册与 API 参考（简体中文）](docs/API.zh-CN.md) — 包含全部 50 个子 VI 的完整参数表、坐标系/矩阵/颜色约定、STL/WRL 导入能力边界、示例控件说明、典型调用顺序与实测结果。
- [User Manual & API Reference (English)](docs/API.md) — 同一内容的英文版。

## 从源码编译

在安装了 .NET Framework 4.8 Developer Pack 的 Visual Studio 中打开 [LabVIEW.OpenGL.csproj](Source/LabVIEW.OpenGL.csproj)，编译 `Release` 配置，并将生成的 `LabVIEW.OpenGL.dll` 放置于示例 VI 所在根目录。

## 许可证

本工具包采用**双重许可模式**（不设营收门槛）：

`SPDX-License-Identifier: AGPL-3.0-only OR LicenseRef-VIRobotics-Commercial`

- **GNU AGPL-3.0（开源许可）** — 完整未修改原文见 [LICENSE](LICENSE)。对遵守其条款的用户免费。传递受许可覆盖的作品，以及与修改版进行远程网络交互，可能分别触发第 4 至第 6 条及第 13 条的对应源代码义务。
- **商业/企业许可** — 完整中英文双重许可声明见 [LICENSE-COMMERCIAL](LICENSE-COMMERCIAL)。如您希望从事适用 AGPL 义务的活动但不履行这些义务，则需要另行签署商业许可。仅接收或运行本软件，或纯内部使用，本身均不需要商业许可。

| 使用场景 | GNU AGPL-3.0 ([LICENSE](LICENSE)) | 商业许可 ([LICENSE-COMMERCIAL](LICENSE-COMMERCIAL)) |
| --- | :---: | :---: |
| 开源项目 / 学术与科研 | 免费（须遵守 AGPL-3.0） | 不需要 |
| 单一法人内部使用，不对外分发、无远程网络交互 | 允许，无需公开源代码 | 不需要 |
| 对外分发的闭源商业软件与客户交付 | 仅在履行全部适用的 AGPL 义务（包括对应源代码义务）时允许 | 在 AGPL 适用时，保持闭源**必需** |
| 传递给其他法人（如关联公司、子公司）的内部工具，或修改版通过计算机网络向用户提供 | 须按 AGPL 要求向相应接收者或远程用户提供或给予获取对应源代码的途径 | **必需**（若要免除这些义务） |
| 闭源 LabVIEW EXE / Installer / PPL、硬件或修改版 SaaS 部署 | 仅在履行全部适用的 AGPL 义务时允许 | 在 AGPL 适用时，保持闭源**必需** |

AGPL-3.0 对既不传递本软件、也不通过计算机网络与修改版远程交互的使用不附加条件（第 2 条、第 13 条），因此纯内部使用无需商业许可。仅构成聚合的独立作品不会因此自动适用 AGPL。本表仅为摘要，以许可原文为准。

## 联系我们

**VIRobotics**

- 官方网站 — [www.virobotics.net](https://www.virobotics.net/)
- 商业许可与一般咨询 — [lijunqing@virobotics.net](mailto:lijunqing@virobotics.net), [kxli0212@gmail.com](mailto:kxli0212@gmail.com)
- 交流讨论 QQ 群 — 664108337
