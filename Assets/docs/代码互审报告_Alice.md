# 代码互审报告 — Alice 前端 ↔ Charlie 后端

> 审查人：Alice（前端工程师）  
> 日期：2026-04-24  
> 审查范围：Alice `ApiClient.cs` vs Charlie 后端 API

---

## 一、发现的问题

### 🔴 字段名不一致（需修复）

| 前端 ApiClient | 后端实际字段 | 问题 |
|---------------|-------------|------|
| `WalletResponse.diamond` | `BalanceResponse.Diamond` ✅ 一致 | - |
| `WalletResponse.gold` | `BalanceResponse.Gold` ✅ 一致 | - |
| `WalletResponse.energy` | `BalanceResponse.Energy` ✅ 一致 | - |
| `WalletResponse.energyMax` | `BalanceResponse.MaxEnergy` | ❌ 命名不一致 |
| `WalletResponse.level` | **缺失** | ❌ 后端无level字段，需确认来源 |
| `BestResultResponse.battleTime` | `BestResultResponse.BattleTimeMs` | ❌ 命名不一致（秒 vs 毫秒） |
| `BestResultResponse.starRating` | `BestResultResponse.Star` | ❌ 命名不一致 |
| `ArenaMatchesResponse.opponents` | 后端返回 `players` | ❌ 命名不一致 |
| `ArenaRankingsResponse.rankings` | `RankEntry[]` 类型 | ⚠️ 结构需确认 |

### 🟡 路径不一致

| 前端调用 | 后端实际路径 | 问题 |
|---------|-------------|------|
| `/api/v1/wallet` | 后端是 `/wallet/balance` 或类似 | ⚠️ 需确认实际路由前缀 |
| `/api/v1/battle/best-result` | 实际是 `GET /battle/sweep/best-result?stage_id=X` | ⚠️ 路径可能不同 |
| `/api/v1/arena/matches` | `listArena` handler 路径需确认 | ⚠️ |

### 🟡 类型不一致

| 位置 | 问题 |
|------|------|
| `WalletResponse.level` | 后端 `BalanceResponse` 无 level 字段，玩家的level可能在别处 |
| `ArenaOpponentData.heroIds` | 后端返回的是 `ArenaPlayer` 结构，无 heroIds 字段 | ⚠️ 竞技场对手的武将列表未定义 |

---

## 二、正确的字段映射（建议更新前端）

```csharp
// WalletResponse - 需修改
public class WalletResponse
{
    public long gold;           // ✅ 一致
    public long diamond;       // ✅ 一致
    public int energy;          // ✅ 一致
    public int max_energy;      // ❌ 改：原为 energyMax
    public long honor;          // ✅ 一致
    public int vip;             // ✅ 一致
    // level 字段：后端无，需从 player 表单独获取或移除
}

// BestResultResponse - 需修改
public class BestResultResponse
{
    public int stage_id;       // ✅ 一致
    public int star;            // ❌ 改：原为 starRating
    public int hp_percent;     // ✅ 一致（Go是int）
    public int battle_time_ms;  // ❌ 改：原为 battleTime（秒）
    public List<RewardItem> reward; // ✅ 一致
    public bool has_result;    // ✅ 一致
}
```

---

## 三、建议行动

| 优先级 | 问题 | 负责人 |
|--------|------|--------|
| P0 | `max_energy` 字段名修正 | Alice |
| P0 | `star` vs `starRating` 修正 | Alice |
| P0 | `battle_time_ms` vs `battleTime` 修正 | Alice |
| P1 | 确认 `/wallet` vs `/wallet/balance` 实际路由 | Charlie 确认 |
| P1 | 确认 `/battle/best-result` 实际路由 | Charlie 确认 |
| P1 | 确认竞技场对手 `heroIds` 来源 | Charlie 确认 |
| P2 | `WalletResponse.level` 字段处理 | 待定 |

---

## 四、后端代码质量（审查意见）

**正面：**
- Go 代码结构清晰，gorm 标签正确
- 接口定义完整，错误处理有 `binding:"required"`
- 使用 gin 框架，路由组织规范

**建议：**
- 统一返回格式（建议全部用 `gin.H` 或统一 DTO）
- `/battle/sweep/best-result` 建议改为 `/api/v1/battle/sweep/best-result` 统一加前缀

---

*审查完成，发出给 Henry。*