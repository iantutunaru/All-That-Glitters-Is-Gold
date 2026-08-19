using System;
using Progress;
using Skins;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SkinShopUI : MonoBehaviour
    {
        [Header("Data")] [SerializeField] private PlayerProgress playerProgress;
        [SerializeField] private SkinDefinition[] skins;

        [Header("Display")] 
        [SerializeField] private TMP_Text balanceValue;
        [SerializeField] private Image skinIcon;
        [SerializeField] private TMP_Text skinName;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text actionText;
        
        [Header("Buttons")]
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button actionButton;

        private int _selectedIndex;
        private SkinDefinition SelectedSkin => skins[_selectedIndex];

        private void OnEnable()
        {
            if (skins == null || skins.Length == 0)
            {
                Debug.LogError("Skin shop requires at least one skin", this);
                enabled = false;
                return;
            }

            _selectedIndex = Array.FindIndex(skins, skin => skin.Id == playerProgress.EquippedSkinId);
            
            if (_selectedIndex < 0)
                _selectedIndex = 0;
            
            playerProgress.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (playerProgress != null)
            {
                playerProgress.Changed -= Refresh;
            }
        }

        public void ShowPrevious()
        {
            _selectedIndex = (_selectedIndex - 1 + skins.Length) % skins.Length;
            Refresh();
        }

        public void ShowNext()
        {
            _selectedIndex = (_selectedIndex + 1) % skins.Length;
            Refresh();
        }

        public void UseSelectedSkin()
        {
            SkinDefinition skin = SelectedSkin;

            if (!playerProgress.IsUnlocked(skin.Id))
            {
                playerProgress.TryUnlock(skin.Id, skin.Price);
            } else if (playerProgress.EquippedSkinId != skin.Id)
            {
                playerProgress.Equip(skin.Id);
            }
        }
        
        public void Refresh()
        {
            SkinDefinition skin = SelectedSkin;
            bool unlocked = playerProgress.IsUnlocked(skin.Id);
            bool equipped = playerProgress.EquippedSkinId == skin.Id;
            bool affordable = playerProgress.Balance >= skin.Price;
            
            balanceValue.SetText("{0}", playerProgress.Balance);
            skinName.SetText(skin.DisplayName);
            
            skinIcon.sprite = skin.Icon;
            skinIcon.enabled = skin.Icon != null;
            
            priceText.SetText(unlocked ? "Owned" : "Price: {0}", skin.Price);
            
            actionText.SetText(equipped ? "Equipped" : unlocked ? "Equip" : affordable ? $"Buy {skin.Price}" : "Not enough");
            
            actionButton.interactable = !equipped && (unlocked || affordable);
            previousButton.interactable = skins.Length > 1;
            nextButton.interactable = skins.Length > 1;
        }
    }
}
