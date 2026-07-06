using UnityEngine;

namespace Inventory.Definitions
{
    /// <summary>
    /// Static item configuration. Runtime state must not be stored here.
    /// </summary>
    [CreateAssetMenu(fileName = "ItemDefinition", menuName = "Inventory/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [TextArea(2, 4)]
        [SerializeField] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private int maxStack = 99;
        [SerializeField] private float cooldown;
        [SerializeField] private Behaviors.ItemUseBehavior useBehavior;

        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public int MaxStack => maxStack;
        public float Cooldown => cooldown;
        public Behaviors.ItemUseBehavior UseBehavior => useBehavior;
    }
}
