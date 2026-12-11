# FLiNGTrainerGUI_WPF

FLiNG 风格修改器界面源码：WPF 界面工程与资源解包工具。

## 目录

| 目录 / 文件 | 说明 |
|---|---|
| `src/` | WPF 界面源码（XAML + C#），项目名 `FLiNGTrainerGUI_WPF` |
| `tools/fling_unpack.py` | 修改器资源解包工具 |

## 界面源码

`src/` 包含：

- `MainWindow.xaml` / `MainWindow.xaml.cs`：主窗口与功能列表逻辑
- `FLiNGTrainerGUI_WPF.Controls/`：功能行、开关、输入框、按钮等控件
- `themes/`：开关、按钮、滚动条等样式
- `App.xaml` / `App.xaml.cs`：WPF 应用入口

目标框架：`.NETFramework,Version=v4.6.2`，使用 WPF。

## 资源解包工具

```bash
python tools/fling_unpack.py "路径/到/Trainer.exe" "输出目录"
```

输出：

- `FLiNGTrainerGUI_WPF.dll`
- `COVER.jpg` / `COVER.png`
- `REMOTE_*.dll`
- `WAVE_*.wav`
- `manifest.json`

## 说明

本仓库只包含界面源码与资源处理工具，不包含游戏本体、修改器 exe 或后端实现。