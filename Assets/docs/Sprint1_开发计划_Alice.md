# Sprint 1 开发计划 — Alice（前端工程师）

> 创建时间：2026-04-24  
> 负责人：Alice（前端工程师）  
> 项目：p-moc5e8lqs9zz8j《英雄王》安卓版

---

## 一、任务概述

| 任务ID | 任务名称 | 优先级 | 依赖方 |
|--------|---------|--------|--------|
| T-01 | 主线副本-自动战斗(PVE) | P0 | 后端（Battle服）|
| T-03 | 技能系统（主动+被动）| P0 | T-01（战斗引擎）|
| T-05 | 基础UI框架 | P0 | Grace（UI设计）|

---

## 二、T-01 主线副本-自动战斗(PVE)

### 2.1 目标

实现主线副本的自动战斗流程，包括：副本选择 → 队伍编成 → 战斗演出（自动） → 结算。

### 2.2 前端范围

**战斗流程状态机：**
```
Idle → Selecting → TeamConfirm → BattleLoop → Result
```

**战斗循环（自动）：**
- 每帧：服务端下发 `BattleFrame` → 本地播放动画 → 伤害飘字
- AI决策：服务端控制，我方武将自动释放主动技能（能量满时）
- 被动技能：服务端触发 → 前端播放特效

**关键组件：**
- `BattleHUD`：顶部状态栏 + 底部操作栏
- `HeroUnit`：武将单元（立绘 + HP条 + 能量条）
- `DamageNumber`：伤害飘字（600ms动画）
- `AutoToggle`：自动战斗开关
- `SpeedButton`：加速（1x/2x/4x）
- `BattleResult`：结算界面（星级 + 奖励）

### 2.3 数据流

```
服务端：Battle服 → BattleFrame（帧数据）
  │
  ▼
前端：解析frame → 播放攻击动画 → 计算位置 → 飘字
  │
  ▼
服务端：BattleResult → 展示结算

技能CD由服务端驱动，前端仅展示CD遮罩动画
```

### 2.4 验收标准

- [ ] 显示副本选择页（主线章节列表）
- [ ] 点击"挑战"进入队伍编成页
- [ ] 确认队伍后进入战斗，HUD正常显示
- [ ] 我方武将自动普攻、技能释放
- [ ] 敌方AI行动，伤害正确显示
- [ ] 战斗胜利展示结算页，奖励正确
- [ ] 支持加速（2x/4x）

---

## 三、T-03 技能系统（主动+被动）

### 3.1 目标

实现武将的主动技能和被动技能系统，涵盖：技能释放、CD管理、被动触发、能量机制。

### 3.2 前端范围

**技能数据结构（客户端缓存）：**
```csharp
SkillData {
    skillId: int
    name: string
    type: "active" | "passive"
    cdMax: int          // 冷却回合数（主动）
    energyCost: int     // 能量消耗（主动）
    effectType: string  // damage/heal/buff
    targetType: string  // enemy_one/enemy_all/self
    animation: string   // 动画资源key
    icon: string        // 图标资源key
}
```

**CD管理：**
- 服务端下发的 `BattleFrame` 中包含 `skill_cd_ready` 标识
- 前端收到后解锁对应技能按钮，显示特效
- CD遮罩从服务端同步（回合数倒计时）

**被动技能：**
- 被动技能无CD，由服务端判断触发条件后直接应用效果
- 前端收到 `PassiveSkillTrigger` 事件后播放对应特效（如：护盾、反弹、吸血图标闪烁）

**能量机制：**
- 能量随回合增长（服务端驱动）
- 主动技能需要能量满足才能释放
- 前端显示能量条（每武将头顶）

### 3.3 验收标准

- [ ] 主动技能按钮：CD倒计时遮罩正常显示
- [ ] 能量满时技能发光，可点击（服务端决策释放）
- [ ] 被动触发时有视觉反馈（特效图标闪烁/弹窗）
- [ ] 技能图标与武将立绘正确对应

---

## 四、T-05 基础UI框架

### 4.1 目标

搭建游戏基础UI框架：TabBar结构 + 资源栏 + 通用组件库。

### 4.2 前端范围

**目录结构（Unity）：**
```
Assets/Game/UI/
├── Core/                    # 框架核心
│   ├── UIManager.cs         # 界面管理器（堆栈管理）
│   ├── UIBase.cs            # 界面基类
│   ├── UILayer.cs           # 层级定义
│   └── UIEventBridge.cs     # UI事件 → 游戏逻辑桥接
├── Components/               # 通用组件
│   ├── HeroCard.cs          # 武将卡牌
│   ├── ResourceBar.cs       # 资源条（钻石/金币/体力）
│   ├── ProgressBar.cs       # 进度条
│   ├── DamageNumber.cs      # 伤害飘字
│   └── SkillButton.cs       # 技能按钮（含CD遮罩）
├── Windows/                 # 窗口
│   ├── MainWindow.cs        # 主界面（TabBar结构）
│   ├── BattleWindow.cs      # 战斗界面
│   ├── HeroListWindow.cs    # 武将列表
│   └── HeroDetailWindow.cs  # 武将详情
└── Panels/                  # 浮层
    ├── BattleResultPanel.cs
    ├── NotificationPanel.cs
    └── DialogPanel.cs
```

**基础框架能力：**
- 界面栈管理（多级弹出）
- 层级控制（Normal / Float / Modal / Toast）
- 资源条动态更新（玩家数据改变时刷新）
- 深色背景适配

**与Grace协作点：**
- UI色彩/字体/间距规范落地（代码常量）
- TabBar 5Tab结构实现（需对齐设计稿尺寸）
- 武将卡牌组件（按稀有度色彩边框）
- 资源栏布局（顶部）

### 4.3 验收标准

- [ ] TabBar 5Tab切换正常，战斗Tab有特殊样式
- [ ] 顶部资源栏显示正确（钻石/金币/体力）
- [ ] 武将卡牌组件支持N/R/SR/SSR/UR稀有度样式
- [ ] 通用组件：按钮/进度条/伤害飘字动画正常
- [ ] 至少能运行主界面和战斗界面

---

## 五、技术实现说明

### 5.1 引擎与语言

- **引擎**：Unity 2022.3 LTS（IL2CPP）
- **语言**：C# 10
- **热更新**：待定（ILRuntime / xLua）
- **动效**：DOTween（UI动效）

### 5.2 网络层（前端侧）

根据技术架构文档，前端网络层需要实现两个通道：

**REST通道（管理操作）：**
```csharp
Task<T> PostAsync<T>(string path, object body);
Task<T> GetAsync<T>(string path);
```

**实时通道（gRPC，战斗同步）：**
- 使用 Unity gRPC 客户端接收 `BattleFrame` 流
- `IObservable<BattleFrame> BattleStream`
- `Task SendCommand(BattleCommand cmd)`

> 注：当前 Sprint 1 为前端框架搭建，gRPC 通道在 T-01 战斗模块中对接。

### 5.3 数据持久化（前端侧）

- 玩家数据缓存至 `PlayerDataManager`（内存）
- 热更新资源通过 Addressables 管理

---

## 六、阻塞与依赖

| 阻塞项 | 影响任务 | 解决方案 |
|--------|---------|---------|
| Battle服接口未就绪 | T-01战斗流程 | Mock数据先行，接口确定后替换 |
| Grace UI规范未完全确认 | T-05 | 对齐已完成的正式版设计规范 |
| 技能配置表未提供 | T-03 | 等待策划提供（Bob），先做框架 |

---

## 七、Sprint 1 产出

| 产出物 | 路径 |
|--------|------|
| 基础UI框架代码 | `output/p-moc5e8lqs9zz8j-worker3/UIFramework/` |
| 战斗系统代码（T-01）| `output/p-moc5e8lqs9zz8j-worker3/Battle/` |
| 技能系统代码（T-03）| `output/p-moc5e8lqs9zz8j-worker3/Skills/` |
| 技术说明文档 | `output/p-moc5e8lqs9zz8j-worker3/docs/` |

---

*状态：准备就绪，等待任务正式 dispatch 后启动开发。*