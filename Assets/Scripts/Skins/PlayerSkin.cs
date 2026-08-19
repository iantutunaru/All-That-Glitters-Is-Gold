using System;
using Progress;
using UnityEngine;

namespace Skins
{
    public class PlayerSkin : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private PlayerProgress playerProgress;
        [SerializeField] private SkinDefinition[] skins;
        
        [Header("Player")]
        [SerializeField] private SkinnedMeshRenderer characterRenderer;

        private string _appliedSkinId;

        private void OnEnable()
        {
            if (playerProgress != null)
            {
                playerProgress.Changed += ApplyEquippedSkin;
            }
        }

        private void Start()
        {
            ApplyEquippedSkin();
        }

        private void OnDisable()
        {
            if (playerProgress != null)
            {
                playerProgress.Changed -= ApplyEquippedSkin;
            }
        }

        private void ApplyEquippedSkin()
        {
            string equippedId = playerProgress.EquippedSkinId;

            if (_appliedSkinId == equippedId)
            {
                return;
            }
            
            SkinDefinition skin = Array.Find(skins, defenition => defenition.Id == equippedId);

            if (skin == null)
            {
                Debug.LogError($"No SkinDefenition for `{equippedId}` .", this);
                return;
            }

            if (skin.Mesh == null)
            {
                Debug.LogError($"Skin `{skin.DisplayName}` has no mesh.", this);
                return;
            }
            
            characterRenderer.sharedMesh = skin.Mesh;

            if (skin.Materials != null && skin.Materials.Length > 0)
            {
                characterRenderer.sharedMaterials = skin.Materials;
            }
            
            characterRenderer.localBounds = skin.Mesh.bounds;
            
            _appliedSkinId = equippedId;
        }
    }
}
