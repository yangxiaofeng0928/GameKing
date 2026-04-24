using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// 玩家数据管理器 - 统一管理玩家数据与UI绑定
    /// 
    /// 职责：
    /// - 缓存玩家数据（内存）
    /// - 同步后端数据到前端
    /// - 通知UI刷新（通过UIManager.OnResourceChanged）
    /// </summary>
    public class PlayerDataManager : MonoBehaviour
    {
        private static PlayerDataManager _instance;
        public static PlayerDataManager Instance => _instance;

        [Header("玩家基础数据")]
        [SerializeField] private int _playerId;
        [SerializeField] private string _nickname;
        [SerializeField] private int _level;
        [SerializeField] private int _diamond;
        [SerializeField] private int _gold;
        [SerializeField] private int _energy;
        [SerializeField] private int _energyMax;
        [SerializeField] private int _power;

        [Header("武将")]
        [SerializeField] private List<HeroData> _heroes = new List<HeroData>();

        [Header("装备")]
        [SerializeField] private List<EquipmentData> _equipment = new List<EquipmentData>();

        #region 单例

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        #endregion

        #region 数据更新

        /// <summary>
        /// 更新资源
        /// </summary>
        public void UpdateResource(string type, int newValue)
        {
            switch (type)
            {
                case "diamond": _diamond = newValue; break;
                case "gold": _gold = newValue; break;
                case "energy": _energy = newValue; break;
                case "level": _level = newValue; break;
                case "power": _power = newValue; break;
            }

            // 通知UI刷新
            if (UIManager.Instance != null)
            {
                UIManager.Instance.NotifyResourceChange(type, newValue);
            }
        }

        /// <summary>
        /// 从API响应更新数据
        /// </summary>
        public void UpdateFromWallet(Network.WalletResponse wallet)
        {
            _diamond = wallet.diamond;
            _gold = wallet.gold;
            _energy = wallet.energy;
            _energyMax = wallet.energyMax;
            _level = wallet.level;

            NotifyAllResources();
        }

        private void NotifyAllResources()
        {
            if (UIManager.Instance == null) return;
            UIManager.Instance.NotifyResourceChange("diamond", _diamond);
            UIManager.Instance.NotifyResourceChange("gold", _gold);
            UIManager.Instance.NotifyResourceChange("energy", _energy);
            UIManager.Instance.NotifyResourceChange("level", _level);
        }

        /// <summary>
        /// 更新武将列表
        /// </summary>
        public void UpdateHeroes(List<HeroData> heroes)
        {
            _heroes = heroes;
            Debug.Log($"[PlayerDataManager] Heroes updated: {_heroes.Count}");
        }

        /// <summary>
        /// 更新装备列表
        /// </summary>
        public void UpdateEquipment(List<EquipmentData> equipment)
        {
            _equipment = equipment;
            Debug.Log($"[PlayerDataManager] Equipment updated: {_equipment.Count}");
        }

        #endregion

        #region 获取数据

        public int Diamond => _diamond;
        public int Gold => _gold;
        public int Energy => _energy;
        public int EnergyMax => _energyMax;
        public int Level => _level;
        public int Power => _power;
        public string Nickname => _nickname;
        public List<HeroData> Heroes => _heroes;
        public List<EquipmentData> Equipment => _equipment;

        #endregion
    }
}