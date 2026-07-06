using UnityEngine;

namespace Inventory.UI
{
    /// <summary>
    /// Data-driven UI tuning for the inventory panel.
    /// </summary>
    [CreateAssetMenu(fileName = "InventoryUIConfig", menuName = "Inventory/UI Config")]
    public class InventoryUIConfig : ScriptableObject
    {
        [Header("Layout")]
        [SerializeField] private int slotCount = 12;
        [SerializeField] private int gridColumns = 4;
        [SerializeField] private float slotSize = 88f;
        [SerializeField] private float slotSpacing = 12f;

        [Header("Input")]
        [SerializeField] private KeyCode toggleKey = KeyCode.Tab;
        [SerializeField] private KeyCode alternateToggleKey = KeyCode.I;

        [Header("Colors")]
        [SerializeField] private Color overlayColor = new(0f, 0f, 0f, 0.55f);
        [SerializeField] private Color panelColor = new(0.14f, 0.16f, 0.2f, 0.98f);
        [SerializeField] private Color slotEmptyColor = new(0.28f, 0.31f, 0.38f, 1f);
        [SerializeField] private Color slotFilledColor = new(0.34f, 0.4f, 0.5f, 1f);
        [SerializeField] private Color slotBorderColor = new(0.75f, 0.78f, 0.85f, 0.35f);
        [SerializeField] private Color slotSelectedColor = new(0.2f, 0.65f, 1f, 0.9f);
        [SerializeField] private Color cooldownOverlayColor = new(0f, 0f, 0f, 0.55f);
        [SerializeField] private Color accentColor = new(0.25f, 0.7f, 1f, 1f);

        public int SlotCount => slotCount;
        public int GridColumns => gridColumns;
        public float SlotSize => slotSize;
        public float SlotSpacing => slotSpacing;
        public KeyCode ToggleKey => toggleKey;
        public KeyCode AlternateToggleKey => alternateToggleKey;
        public Color OverlayColor => overlayColor;
        public Color PanelColor => panelColor;
        public Color SlotEmptyColor => slotEmptyColor;
        public Color SlotFilledColor => slotFilledColor;
        public Color SlotBorderColor => slotBorderColor;
        public Color SlotSelectedColor => slotSelectedColor;
        public Color CooldownOverlayColor => cooldownOverlayColor;
        public Color AccentColor => accentColor;
    }
}
