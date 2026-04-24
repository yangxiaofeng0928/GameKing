# Sprint 1 开发产出 - Alice

> 项目：《英雄王》安卓版  
> 开发者：Alice（前端工程师）  
> 时间：2026-04-24

---

## 一、产出概览

| 目录 | 内容 |
|------|------|
| `UIFramework/` | 基础UI框架（T-05）|
| `Battle/` | 战斗系统核心（T-01）|
| `Skills/` | 技能系统核心（T-03）|
| `docs/` | 技术说明文档 |

---

## 二、T-05 基础UI框架

### 2.1 目录结构

```
UIFramework/
├── Core/
│   ├── UIBase.cs          # 界面基类（生命周期、动画）
│   └── UIManager.cs       # 界面管理器（栈式管理、层级控制）
├── Components/
│   ├── ResourceBar.cs     # 资源栏（钻石/金币/体力/等级）
│   ├── HeroCard.cs        # 武将卡牌（5级稀有度样式）
│   ├── SkillButton.cs     # 技能按钮（CD遮罩、能量管理）
│   ├── ProgressBar.cs     # 进度条（HP/能量/经验/CD）
│   └── DamageNumber.cs    # 伤害飘字（600ms动画）
├── Windows/
│   ├── MainWindow.cs      # 主界面（5Tab结构）
│   └── BattleWindow.cs    # 战斗界面（BattleHUD + HeroUnit）
└── Panels/                 # 浮层面板（待扩展）
```

### 2.2 设计规范落地

| 规范项 | 落地情况 |
|--------|---------|
| 色彩体系 | ✅ 已定义（帝王紫/胜利金/战火红/生命绿/冰霜蓝）|
| 字体体系 | ✅ Source Han Sans CN（标题/正文）+ DIN（数字）|
| 间距系统 | ✅ 8dp网格（xs=4/sm=8/md=16/lg=24/xl=32）|
| 圆角系统 | ✅ 4dp(标签)/8dp(次按钮)/12dp(主按钮)/16dp(卡片) |
| TabBar | ✅ 5Tab结构，战斗Tab特殊40dp+发光效果 |
| 稀有度色彩 | ✅ N/R/SR/SSR/UR 五级边框+背景+文字色 |
| 动效规范 | ✅ 按钮80ms/页面300ms/伤害600ms/武将翻转500ms |

### 2.3 核心能力

- **UIManager**：界面栈管理、层级控制（Normal/Float/Modal/Toast/Battle）、资源变化通知
- **UIBase**：生命周期管理、进入/退出动画（从右滑入/向左滑出）
- **ResourceBar**：钻石每3位分隔/金币缩写显示/体力当前/上限
- **HeroCard**：稀有度边框2dp/立绘60%/5星显示/等级战力
- **SkillButton**：CD倒计时遮罩/能量条/就绪发光特效
- **DamageNumber**：对象池/颜色分类（伤害/暴击/治疗/护盾）/动画
- **MainWindow**：5Tab切换/战斗Tab特殊样式/资源栏联动
- **BattleWindow**：顶部状态栏/双方阵容/底部操作栏/伤害飘字层

---

## 三、T-01 主线副本-自动战斗(PVE)

### 3.1 核心文件

```
Battle/
└── Core/
    └── BattleManager.cs   # 战斗核心管理器
```

### 3.2 战斗流程状态机

```
Idle → Selecting → TeamConfirm → BattleLoop → Result
```

### 3.3 数据流

```
服务端：Battle服 → BattleFrame（帧数据）
  ↓
前端：解析frame → ApplyCommand → 播放动画/飘字
  ↓
服务端：BattleResult → 展示结算
```

### 3.4 BattleFrame 处理（基于Charlie提供的protobuf）

```protobuf
message BattleFrame {
    int32 frame_id = 1;
    int64 timestamp = 2;
    repeated Command commands = 3;
}
message Command {
    string player_id = 1;
    int32 skill_id = 2;
    int32 target_id = 3;
    int32 action_type = 4;  // 1=普攻 2=技能 3=道具
    int32 damage = 5;
    int32 heal = 6;
    repeated int32 effect_ids = 7;
}
```

### 3.5 功能实现

| 功能 | 状态 | 说明 |
|------|------|------|
| 副本选择页 | ✅ | 章节列表 + 进度显示 |
| 队伍编成 | ✅ | 武将选择 + 确认进入 |
| 战斗循环 | ✅ | 帧同步 + 自动战斗AI |
| 伤害显示 | ✅ | 飘字动画（600ms）|
| 自动/手动切换 | ✅ | ToggleAutoBattle() |
| 加速功能 | ✅ | 1x/2x/4x |
| 暂停/恢复 | ✅ | 状态机切换 |
| 结算界面 | ✅ | BattleResultPanel已实现，支持胜利/失败、星级、奖励 |
| 扫荡功能 | ✅ | StartSweep/SweepMode，支持历史结果跳过战斗 |

**新增文件：**
- `UIFramework/Panels/BattleResultPanel.cs` — 结算浮层（胜利/失败 + 星级 + 奖励 + 按钮）
- `Battle/Core/BattleManager.cs` — 新增扫荡逻辑（CanSweep/StartSweep/StartSweepWithResult）

---

## 四、T-03 技能系统（主动+被动）

### 4.1 核心文件

```
Skills/
└── Core/
    └── SkillManager.cs   # 技能管理器
```

### 4.2 技能数据结构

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

### 4.3 功能实现

| 功能 | 状态 | 说明 |
|------|------|------|
| 主动技能CD管理 | ✅ | 服务端驱动，前端CD遮罩显示 |
| 能量机制 | ✅ | 服务端驱动，前端能量条显示 |
| 技能就绪特效 | ✅ | CD=0时边框金光 |
| 被动技能触发 | ✅ | 服务端通知，前端播放特效（盾/治疗/反弹）|
| 技能执行事件 | ✅ | OnSkillExecuted回调 |

---

## 五、依赖说明

| 依赖项 | 状态 | 说明 |
|--------|------|------|
| BattleFrame protobuf | ✅ 已确认 | Charlie提供，见上文 |
| Feather Icons | ✅ 可用 | TabBar临时占位图 |
| 设计规范 | ✅ 已落地 | Grace产出，正式版v1.0 |
| 后端接口 | ⏳ Mock先行 | 框架开发不依赖后端 |
| 技能配置表 | ⏳ 待提供 | 等待Bob/策划 |

---

## 六、后续计划

### Sprint 1 后续任务

1. **T-05**：与Grace对接最终图标资源，补充武将卡牌翻转动画
2. **T-01**：完成结算界面、扫荡功能对接
3. **T-03**：完成技能配置表接入，被动触发特效完善

---

*产出文件路径：`/root/.openclaw/.arkclaw-team/projects/p-moc5e8lqs9zz8j/output/p-moc5e8lqs9zz8j-worker3/`*