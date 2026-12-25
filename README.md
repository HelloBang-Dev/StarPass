<p align="center">
  <img src="Assets/Applogo/black.png" alt="StarPass 星汇交接" width="360"/>
</p>

# StarPass · 星汇交接

> 面向班级电教委员的班班通设备交接辅助工具，.NET 8（WPF）Windows 桌面应用，内置鸿蒙风格「星河汇聚」启动动画与分步引导向导。

## 简介

**StarPass（星汇交接）** 是一款面向学校班级电教委员的桌面交接辅助工具，用于在设备更换、人员交接时梳理班级大屏（希沃 / 鸿合等）与 OPS 电脑的设备概况、已知问题、需告知事项和求助渠道，帮助新接手的同学快速上手。

软件采用蓝白配色与 HarmonyOS Sans SC 字体，启动时播放「星河汇聚」粒子收拢动画，随后依次经过欢迎页、许可条款页、基本信息页和结尾页的引导流程。

## 功能特性

- **星河汇聚启动动画**：粒子收拢成环 → 粗环过渡 → 黑底欢迎文字 → 气泡欢迎页。
- **分步引导向导**：欢迎 → 许可条款（开源许可 / 隐私政策双勾选）→ 设备基本信息 → 结尾页。
- **设备品牌记录**：基本信息页记录班级大屏品牌（鸿合 / 希沃 / 其他）。
- **界面与字体**：蓝白配色、圆角控件，内嵌 HarmonyOS Sans SC 字体资源。

## 技术栈

- 运行框架：.NET 8（`net8.0-windows`）
- UI 框架：WPF（Windows Presentation Foundation）
- 应用类型：Windows 可执行程序（WinExe）
- 开发语言：C#

## 目录结构

```
StarPass/
├─ App.xaml / App.xaml.cs        # 应用入口、全局字体与阴影资源
├─ MainWindow.xaml               # 全部界面布局（各向导页视图）
├─ MainWindow.xaml.cs             # 窗口核心：构造、加载入口、通用淡入淡出
├─ MainWindow.Splash.cs          # 启动动画：星河汇聚粒子、粗环、欢迎过渡
├─ MainWindow.Wizard.cs          # 向导流程：页面切换、按钮事件、链接打开
├─ AssemblyInfo.cs                # 程序集信息
├─ StarPass.csproj / StarPass.slnx
└─ Assets/
   ├─ Applogo/black.png           # 成品 Logo
   └─ Fonts/                      # HarmonyOS Sans SC 字体
```

## 构建与运行

### 环境要求

- Windows 10 / 11
- Visual Studio 2026
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### 编译

```Visual Studio 2026
dotnet build StarPass.csproj -c Debug
```

### 运行

```Visual Studio 2026
dotnet run --project StarPass.csproj
```

或在 `bin\Debug\net8.0-windows\` 目录下直接运行 `StarPass.exe`。

## 开源协议

本项目遵循 **GNU 通用公共许可证 v3.0（GPL-3.0）** 开源发布。

## 致谢

- 字体：HarmonyOS Sans SC
- 界面设计参考：鸿蒙「星河汇聚」启动动画

## 版本

- 当前版本：1.0
