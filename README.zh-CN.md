[English](README.md) | 简体中文

# LabVIEW OpenGL Toolkit

由 **VIRobotics** 开发的 Windows 3D 可视化工具包。可在 LabVIEW 前面板中嵌入 OpenGL 视口，配合可复用的 LabVIEW 子 VI 和 .NET Framework 4.8 渲染库构建交互式三维场景。

## 主要特性

- 支持平移、旋转与缩放继承的场景对象层级树
- 内置基础几何体、自定义网格，支持 STL 与 VRML97（WRL）模型导入
- 相机控制、材质、线框显示以及最多 8 路光源
- 支持点云、粒子、线段与三角形的彩色顶点批次，并提供透明与加法混合
- 按功能分类整理的 50 个工具包子 VI，位于 [VIs](VIs/)

## 快速开始

本工具包已在 Windows 上的 **LabVIEW 2014 SP1（32 位）** 与 **.NET Framework 4.8** 环境下实测通过（64 位 LabVIEW 尚未实测）。

1. 下载或克隆本仓库，并保持原有目录结构完整。
2. 在 LabVIEW 中打开下方任一示例 VI，点击 **Run** 运行。
3. 在视口中左键拖动环绕观察，右键或中键拖动平移，滚轮缩放，按 `F` 自动取景，按 `R` 重置视角。

| 示例 | 内容说明 |
| --- | --- |
| [OpenGL Scene Demo.vi](OpenGL%20Scene%20Demo.vi) | 多级变换机械臂示例，含 WRL 夹爪、STL 工件与交互式光照 |
| [Black Hole Tidal Demo.vi](Black%20Hole%20Tidal%20Demo.vi) | 艺术化黑洞潮汐瓦解动画，由 LabVIEW 原生计算恒星运动、吸积盘、物质流与双极喷流 |

如需构建自定义场景，请在前面板放置一个 .NET 容器，并从 `LabVIEW.OpenGL.dll` 中选择 `LabVIEW.OpenGL.SceneControl` 控件（也可直接复用 [VIs/Ctl/OpenGL_Ctl.ctl](VIs/Ctl/OpenGL_Ctl.ctl)），随后将控件引用与错误簇串联接入工具包子 VI。

## 详细文档

- [使用手册与 API 参考（docs/API.zh-CN.md）](docs/API.zh-CN.md) — 包含全部 50 个子 VI 的完整参数表、坐标系/矩阵/颜色约定、STL/WRL 导入能力边界、示例控件说明、典型调用顺序与实测结果。

## 从源码编译

在安装了 .NET Framework 4.8 Developer Pack 的 Visual Studio 中打开 [LabVIEW.OpenGL.csproj](Source/LabVIEW.OpenGL.csproj)，编译 `Release` 配置，并将生成的 `LabVIEW.OpenGL.dll` 放置于示例 VI 所在根目录。

## 许可证

本工具包采用**双重许可模式**：

`SPDX-License-Identifier: AGPL-3.0-only OR LicenseRef-VIRobotics-Commercial`

- **GNU AGPL-3.0（开源许可）** — 完整未修改原文见 [LICENSE](LICENSE)。适用于开源、教学、科研及其他严格遵守 AGPL-3.0 条款的场景（对外分发或通过网络提供衍生/组合作品时须公开对应源代码）。
- **商业/企业许可** — 完整中英文双重许可条款见 [LICENSE-COMMERCIAL](LICENSE-COMMERCIAL)。适用于闭源产品、企业内部工具及不公开源代码的打包/SaaS 部署场景。

| 使用场景 | GNU AGPL-3.0 ([LICENSE](LICENSE)) | 商业许可 ([LICENSE-COMMERCIAL](LICENSE-COMMERCIAL)) |
| --- | :---: | :---: |
| 开源项目 / 学术与科研 | 免费（须按 AGPL-3.0 开源） | 不需要 |
| 闭源商业软件与客户交付 | 不适用 | **必需** |
| 企业内部工具（不开源） | 不适用 | **必需** |
| 打包为 LabVIEW EXE / Installer / PPL、硬件或 SaaS（不开源） | 不适用 | **必需** |

## 联系我们

**VIRobotics**

- 官方网站 — [www.virobotics.net](https://www.virobotics.net/)
- 商业许可与一般咨询 — [lijunqing@virobotics.net](mailto:lijunqing@virobotics.net), [kxli0212@gmail.com](mailto:kxli0212@gmail.com)
- 交流讨论 QQ 群 — 664108337
