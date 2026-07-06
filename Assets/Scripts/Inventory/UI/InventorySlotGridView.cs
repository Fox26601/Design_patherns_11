using System.Collections.Generic;
using Inventory.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Manages a fixed grid of inventory slot widgets.
    /// </summary>
    public class InventorySlotGridView : MonoBehaviour
    {
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private Transform slotsContainer;

        private readonly List<InventorySlotView> slots = new();

        public IReadOnlyList<InventorySlotView> Slots => slots;

        public void Build(InventoryUIConfig config)
        {
            Clear();

            if (gridLayout == null || config == null)
            {
                Debug.LogError("InventorySlotGridView: missing gridLayout or config.");
                return;
            }

            var parent = slotsContainer != null ? slotsContainer : gridLayout.transform;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = config.GridColumns;
            gridLayout.cellSize = new Vector2(config.SlotSize, config.SlotSize);
            gridLayout.spacing = new Vector2(config.SlotSpacing, config.SlotSpacing);

            for (var i = 0; i < config.SlotCount; i++)
            {
                var slot = InventorySlotFactory.Create(parent, config);
                slot.name = $"Slot_{i}";
                slot.Initialize(i, config);
                slots.Add(slot);
            }

            Debug.Log($"InventorySlotGridView: built {slots.Count} slots.");
        }

        public void Refresh(IReadOnlyList<InventoryItem> items, InventoryUIConfig config, int selectedIndex)
        {
            for (var i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (items != null && i < items.Count && items[i] != null)
                {
                    slot.Bind(items[i], config);
                }
                else
                {
                    slot.Clear(config);
                }

                slot.SetSelected(i == selectedIndex);
            }
        }

        public void RefreshCooldowns(InventoryUIConfig config)
        {
            for (var i = 0; i < slots.Count; i++)
            {
                slots[i].RefreshCooldown(config);
            }
        }

        private void Clear()
        {
            for (var i = slots.Count - 1; i >= 0; i--)
            {
                if (slots[i] != null)
                {
                    Destroy(slots[i].gameObject);
                }
            }

            slots.Clear();
        }
    }
}
