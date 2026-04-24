using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

namespace Game.UI
{
    /// <summary>
    /// 竞技场窗口 - 竞技场系统前端界面
    /// 
    /// 功能：
    /// - 竞技场主页：展示排名、挑战按钮
    /// - 挑战流程：选择对手 → 确认阵容 → 战斗演出 → 结算
    /// - 排行榜：战力/公会排名
    /// 
    /// PRD（US-04）：作为玩家，我希望知道自己的战力排名，有竞争目标
    /// </summary>
    public class ArenaWindow : UIBase
    {
        [Header("顶部")]
        [SerializeField] private Button _backButton;
        [SerializeField] private TextMeshProUGUI _titleText;

        [Header("玩家信息")]
        [SerializeField] private TextMeshProUGUI _playerRankText;       // "第85名"
        [SerializeField] private TextMeshProUGUI _playerPowerText;     // "战力：124,500"
        [SerializeField] private Button _rankingsButton;               // 排行榜按钮

        [Header("挑战区域")]
        [SerializeField] private TextMeshProUGUI _currentRankText;    // "当前排名：第85名"
        [SerializeField] private Button _challengeButton;              // [挑战对手]
        [SerializeField] private TextMeshProUGUI _challengeCdText;     // 挑战冷却时间

        [Header("对手列表")]
        [SerializeField] private Transform _opponentContainer;          // 对手列表容器
        [SerializeField] private GameObject _opponentItemPrefab;       // 对手项预制件
        [SerializeField] private int _opponentCount = 3;               // 显示3个对手

        [Header("排行榜浮层")]
        [SerializeField] private GameObject _rankingsPanel;            // 排行榜面板
        [SerializeField] private Transform _rankingsContainer;         // 排行列表容器
        [SerializeField] private GameObject _rankingItemPrefab;        // 排行项预制件

        // 颜色
        private readonly Color _rankGoldColor = new Color(0.988f, 0.827f, 0.302f);    // #FCD34D
        private readonly Color _rankSilverColor = new Color(0.745f, 0.745f, 0.745f); // #BEBEBE
        private readonly Color _rankBronzeColor = new Color(0.824f, 0.498f, 0.196f); // #D27F32

        // 数据
        private ArenaData _arenaData;
        private List<ArenaOpponent> _opponents = new List<ArenaOpponent>();
        private List<ArenaRankingEntry> _rankings = new List<ArenaRankingEntry>();
        private float _challengeCd = 0f;
        private bool _isInChallenge = false;

        #region 生命周期

        protected override void OnShow()
        {
            base.OnShow();
            RefreshDisplay();
        }

        public override void Hide(Action onComplete = null)
        {
            _isInChallenge = false;
            base.Hide(onComplete);
        }

        /// <summary>
        /// 显示竞技场界面
        /// </summary>
        public void ShowArena(ArenaData data)
        {
            _arenaData = data;
            Show();
        }

        #endregion

        #region 显示更新

        private void RefreshDisplay()
        {
            if (_arenaData == null) return;

            // 玩家排名
            if (_playerRankText != null)
                _playerRankText.text = $"第{_arenaData.playerRank}名";

            // 玩家战力
            if (_playerPowerText != null)
                _playerPowerText.text = $"战力：{FormatNumber(_arenaData.playerPower)}";

            // 当前排名
            if (_currentRankText != null)
                _currentRankText.text = $"当前排名：第{_arenaData.playerRank}名";

            // 对手列表
            RefreshOpponents();

            // 挑战冷却
            UpdateChallengeCd();
        }

        private void RefreshOpponents()
        {
            if (_opponentContainer == null) return;

            foreach (Transform child in _opponentContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (var opponent in _opponents)
            {
                var item = Instantiate(_opponentItemPrefab, _opponentContainer);
                SetupOpponentItem(item, opponent);
            }
        }

        private void SetupOpponentItem(GameObject item, ArenaOpponent opponent)
        {
            var rankText = item.transform.Find("RankText")?.GetComponent<TextMeshProUGUI>();
            var nameText = item.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            var powerText = item.transform.Find("PowerText")?.GetComponent<TextMeshProUGUI>();
            var challengeBtn = item.transform.Find("ChallengeButton")?.GetComponent<Button>();

            if (rankText != null)
            {
                rankText.text = $"第{opponent.rank}名";
                rankText.color = GetRankColor(opponent.rank);
            }

            if (nameText != null)
                nameText.text = opponent.name;

            if (powerText != null)
                powerText.text = $"战力：{FormatPower(opponent.power)}";

            if (challengeBtn != null)
            {
                challengeBtn.onClick.RemoveAllListeners();
                challengeBtn.onClick.AddListener(() => OnOpponentSelected(opponent));
            }
        }

        private Color GetRankColor(int rank)
        {
            switch (rank)
            {
                case 1: return _rankGoldColor;
                case 2: return _rankSilverColor;
                case 3: return _rankBronzeColor;
                default: return Color.white;
            }
        }

        private void UpdateChallengeCd()
        {
            if (_challengeCdText == null) return;

            if (_challengeCd > 0)
            {
                _challengeCdText.gameObject.SetActive(true);
                _challengeCdText.text = $"挑战冷却：{Mathf.CeilToInt(_challengeCd)}秒";
                _challengeButton.interactable = false;
            }
            else
            {
                _challengeCdText.gameObject.SetActive(false);
                _challengeButton.interactable = true;
            }
        }

        private string FormatNumber(int value) => value.ToString("N0");
        private string FormatPower(int power) => power >= 10000 ? (power / 10000f).ToString("F1") + "万" : power.ToString("N0");

        #endregion

        #region 挑战流程

        /// <summary>
        /// 选择对手
        /// </summary>
        public void OnOpponentSelected(ArenaOpponent opponent)
        {
            if (_challengeCd > 0) return;
            if (_isInChallenge) return;

            Debug.Log($"[ArenaWindow] Selected opponent: {opponent.name}, rank: {opponent.rank}");

            // TODO: 进入队伍编成界面，确认后开始战斗
            // 临时直接开始战斗
            StartChallenge(opponent);
        }

        /// <summary>
        /// 开始挑战
        /// </summary>
        public void StartChallenge(ArenaOpponent opponent)
        {
            _isInChallenge = true;
            _challengeCd = 30f; // 30秒冷却

            // 构造战斗配置
            var config = new Battle.BattleConfig
            {
                chapterId = 0, // 竞技场专用
                stageId = 0,
                // TODO: 从阵容系统获取我方武将
                alliedHeroIds = new int[0],
                enemyHeroIds = new int[] { opponent.heroId },
                autoBattle = false
            };

            // 通知战斗系统开始
            // BattleManager.Instance.StartBattle(config);

            Debug.Log($"[ArenaWindow] Challenge started vs {opponent.name}");
        }

        /// <summary>
        /// 挑战结束回调（由BattleResultPanel调用）
        /// </summary>
        public void OnChallengeFinished(Battle.BattleResult result)
        {
            _isInChallenge = false;

            if (result.isVictory)
            {
                // 排名上升
                Debug.Log($"[ArenaWindow] Victory! Star rating: {result.starRating}");
                // TODO: 更新排名数据
            }
            else
            {
                Debug.Log($"[ArenaWindow] Defeat");
            }
        }

        #endregion

        #region 排行榜

        /// <summary>
        /// 打开排行榜
        /// </summary>
        public void OnRankingsClick()
        {
            if (_rankingsPanel != null)
            {
                _rankingsPanel.SetActive(true);
                RefreshRankings();
            }
        }

        /// <summary>
        /// 关闭排行榜
        /// </summary>
        public void OnRankingsClose()
        {
            if (_rankingsPanel != null)
            {
                _rankingsPanel.SetActive(false);
            }
        }

        private void RefreshRankings()
        {
            if (_rankingsContainer == null) return;

            foreach (Transform child in _rankingsContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (var entry in _rankings)
            {
                var item = Instantiate(_rankingItemPrefab, _rankingsContainer);
                SetupRankingItem(item, entry);
            }
        }

        private void SetupRankingItem(GameObject item, ArenaRankingEntry entry)
        {
            var rankText = item.transform.Find("RankText")?.GetComponent<TextMeshProUGUI>();
            var nameText = item.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            var powerText = item.transform.Find("PowerText")?.GetComponent<TextMeshProUGUI>();

            if (rankText != null)
            {
                rankText.text = GetRankSuffix(entry.rank);
                rankText.color = GetRankColor(entry.rank);
            }

            if (nameText != null)
                nameText.text = entry.name;

            if (powerText != null)
                powerText.text = $"战力：{FormatPower(entry.power)}";
        }

        private string GetRankSuffix(int rank)
        {
            if (rank <= 3) return $"第{rank}名";
            return rank.ToString();
        }

        #endregion

        #region 按钮回调

        public void OnBackClick()
        {
            Hide();
        }

        public void OnChallengeClick()
        {
            // 默认挑战第一个对手
            if (_opponents.Count > 0)
            {
                OnOpponentSelected(_opponents[0]);
            }
        }

        private void Update()
        {
            if (_challengeCd > 0)
            {
                _challengeCd -= Time.deltaTime;
                UpdateChallengeCd();
            }
        }

        #endregion
    }

    #region 数据结构

    /// <summary>
    /// 竞技场数据
    /// </summary>
    [Serializable]
    public class ArenaData
    {
        public int playerRank;       // 玩家当前排名
        public int playerPower;      // 玩家战力
        public int seasonId;         // 赛季ID
        public long seasonEndTime;   // 赛季结束时间
    }

    /// <summary>
    /// 竞技场对手
    /// </summary>
    [Serializable]
    public class ArenaOpponent
    {
        public int opponentId;
        public string name;
        public int rank;             // 排名
        public int power;           // 战力
        public int heroId;          // 对方上阵武将ID
        public int[] heroIds;       // 对方武将列表
    }

    /// <summary>
    /// 排行榜条目
    /// </summary>
    [Serializable]
    public class ArenaRankingEntry
    {
        public int rank;
        public string name;
        public int power;
        public string guildName;    // 所属公会
    }

    #endregion
}