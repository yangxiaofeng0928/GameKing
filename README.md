# 英雄王 (HeroKing) - Unity Project

## 项目概述

《英雄王》是一款以武将收集养成为核心的 RPG 手游，采用 Unity 2021.3 LTS 开发。

## 技术栈

- **引擎**：Unity 2021.3.40f1 (LTS)
- **语言**：C# (.NET Standard 2.0)
- **平台**：Android（主平台），支持 WebGL/Windows 扩展
- **源码数量**：22 个 C# 文件（来自 Alice）
- **模块**：UIFramework / Battle / Skills / Network

## 源码模块

```
Assets/
├── Battle/Core/          - BattleManager.cs (战斗管理)
├── Skills/Core/           - SkillManager.cs (技能系统)
├── Network/
│   ├── API/               - ApiClient.cs (REST API 封装)
│   └── Models/            - PlayerDataManager.cs (玩家数据)
├── UIFramework/
│   ├── Core/              - UIBase.cs, UIManager.cs (UI框架)
│   ├── Components/        - DamageNumber, HeroCard, ProgressBar 等
│   ├── Panels/            - BattleResultPanel.cs
│   └── Windows/           - 8 个游戏窗口
├── Scenes/                - MainScene.unity (主场景)
└── Scripts/
    ├── Entry/             - GameEntry.cs (游戏入口)
    └── Config/            - GameConfig.cs (配置常量)
```

## Unity Cloud Build 配置指南

### 前置条件

1. 访问 https://cloud.unity.com 并登录 Unity ID
2. GitHub/Gitee 仓库已创建并推送代码

### 步骤 1：连接仓库

1. 进入 Unity Cloud Build 控制台
2. 点击 **"New Build Target"** → 选择 **Android**
3. 选择仓库来源：
   - **GitHub**: `https://github.com/<username>/heroking-unity`
   - **GitLab**: `https://gitlab.com/<username>/heroking-unity`
   - **手动**: 上传 tar.gz 包

### 步骤 2：配置构建

```
Target Name: HeroKing-Android-Debug
Branch: master
Unity Version: 2021.3.40f1
Build Target: Android
Auto-build: 建议关闭（节省 Cloud Build 免费额度）
```

### 步骤 3：Android 特定配置

在 ProjectSettings 中已预配置：

- **Bundle Identifier**: `com.heroking.example` （需在 Unity Editor 中修改）
- **Minimum SDK**: Android API 24 (Android 7.0)
- **Target SDK**: Android API 33
- **Keystore**: 需在 Unity Editor 中配置签名密钥

### 步骤 4：触发构建

```bash
# 手动触发
unity-cloud-build --target android --branch master

# 或在 Unity Editor 中
# Window → Cloud Build → Manual Build → Android
```

### 步骤 5：下载 APK

构建完成后，在 Unity Cloud Build 控制台下载：
- `HeroKing-v1.0.0-debug.apk`

## 本地构建（需要 Unity Editor）

```bash
# 1. 克隆仓库
git clone <repo-url>
cd heroking-unity

# 2. 用 Unity Editor 打开项目
unity -openProject ./

# 3. 设置 Android SDK（Edit → Preferences → External Tools）
# 确认 Android SDK / JDK 路径

# 4. 修改包名（Edit → Project Settings → Player）
# Bundle Identifier: com.yourcompany.heroking

# 5. 配置签名密钥（Edit → Project Settings → Player → Publishing Settings）
# Create Keystore → 设置密码 → 添加签名密钥

# 6. 构建 APK
# File → Build Settings → Android → Switch Platform → Build
# 输出：Builds/HeroKing.apk
```

## 构建产物

| 产物 | 路径 | 说明 |
|------|------|------|
| Unity 包 | `HeroKing_Unity_2026-04-24.tar.gz` | 完整项目打包 |
| APK | `Builds/HeroKing-debug.apk` | Unity Cloud Build 产出 |
| 源码 | `Assets/*.cs` | 22 个 C# 文件 |

## 依赖说明

本项目源码依赖以下 Unity 内置包（已包含在 manifest.json）：

- `com.unity.ugui` - Unity UI 系统
- `com.unity.textmeshpro` - TMPro 文本
- `com.unity.timeline` - 时间线动画
- `com.unity.mobile.notifications` - 移动推送通知

**注意**：DOTween 未包含在源码中，UIBase.cs 中的动画代码为简化实现。

## 环境限制说明

- **Linux 服务器**：无法运行 Unity Editor GUI
- **GitHub**：不可达
- **Gitee**：可达但需认证（未配置 CI）
- **推荐方案**：使用 Unity Cloud Build（cloud.unity.com）连接 GitHub 仓库自动构建 APK

---

构建时间：2026-04-24 15:10 GMT+8
Agent: Unity Engineer (林辰)
