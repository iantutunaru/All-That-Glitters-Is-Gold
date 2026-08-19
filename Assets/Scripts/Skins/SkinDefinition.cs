using UnityEngine;

namespace Skins
{
    [CreateAssetMenu(fileName = "Skin_", menuName = "Runner/Skins/Skin Definition")]
    public class SkinDefinition : ScriptableObject
    {
        [Header("Identity")] 
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        
        [Header("Shop")]
        [Min(0)]
        [SerializeField] private int price;
        [SerializeField] private Sprite icon;

        [Header("Appearance")] 
        [SerializeField] private Mesh mesh;
        [SerializeField] private Material[] materials;
        
        public string Id => id;
        public string DisplayName => displayName;
        public int Price => price;
        public Sprite Icon => icon;
        public Mesh Mesh => mesh;
        public Material[] Materials => materials;
    }
}
