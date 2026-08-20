using System;
using System.Collections.Generic;
using UnityEngine;

namespace Progress
{
    public class PlayerProgress : MonoBehaviour
    {
        private const string SaveKey = "Runner.PlayerProgress.v1";

        [SerializeField] private string defaultSkinId = "peasant";

        public event Action Changed;

        public int Balance => _data.balance;
        public int LastScore => _data.lastScore;
        public int BestScore => _data.bestScore;
        public string EquippedSkinId => _data.equippedSkinId;
        
        private SaveData _data;
        private HashSet<string> _unlockedSkins;

        [Serializable]
        private class SaveData
        {
            public int balance;
            public int lastScore;
            public int bestScore;
            public string equippedSkinId;
            public List<string> unlockedSkinIds = new();
        }

        private void Awake()
        {
            Load();
        }
        
        public bool IsUnlocked(string skinId)
        {
            return _unlockedSkins.Contains(skinId);
        }

        public void AddCurrency(int amount)
        {
            if (amount <= 0)
            {
                return;
            }
            
            _data.balance += amount;
            Save();
        }

        public void RecordRun(int score)
        {
            if (score < 0)
            {
                return;
            }
            
            _data.lastScore = score;
            _data.bestScore = Mathf.Max(_data.bestScore, score);
            _data.balance += score;

            Save();
        }

        public bool TryUnlock(string skinId, int price)
        {
            if (string.IsNullOrWhiteSpace(skinId) || price < 0 || IsUnlocked(skinId) || _data.balance < price)
            {
                return false;
            }
            
            _data.balance -= price;
            _unlockedSkins.Add(skinId);
            Save();
            return true;
        }

        public bool Equip(string skinId)
        {
            if (!IsUnlocked(skinId))
            {
                return false;
            }
            
            _data.equippedSkinId = skinId;
            Save();
            return true;
        }

        private void Load()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                _data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey));
            }
            
            _data ??= new SaveData();
            _data.unlockedSkinIds ??= new List<string>();
            
            _unlockedSkins = new HashSet<string>(_data.unlockedSkinIds);
            _unlockedSkins.Add(defaultSkinId);

            if (string.IsNullOrWhiteSpace(_data.equippedSkinId) || !_unlockedSkins.Contains(_data.equippedSkinId))
            {
                _data.equippedSkinId = defaultSkinId;
            }
            
            Save();
        }

        private void Save()
        {
            _data.unlockedSkinIds = new List<string>(_unlockedSkins);
            
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(_data));
            PlayerPrefs.Save();
            
            Changed?.Invoke();
        }
    }
}
