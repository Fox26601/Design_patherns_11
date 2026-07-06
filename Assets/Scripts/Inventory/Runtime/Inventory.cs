using System.Collections.Generic;
using Inventory.Core;
using Inventory.Definitions;
using Inventory.Events;
using UnityEngine;

namespace Inventory.Runtime
{
    /// <summary>
    /// Runtime inventory container. Raises InventoryChangedEvent on mutations.
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        [SerializeField] private InventoryChangedEvent changedEvent;
        [SerializeField] private List<InventoryItem> items = new();

        public IReadOnlyList<InventoryItem> Items => items;

        public bool Add(ItemDefinition definition, int quantity)
        {
            if (definition == null || quantity <= 0)
            {
                return false;
            }

            var remaining = quantity;

            for (var i = 0; i < items.Count && remaining > 0; i++)
            {
                var item = items[i];
                if (item.Definition != definition)
                {
                    continue;
                }

                var space = definition.MaxStack - item.Quantity;
                if (space <= 0)
                {
                    continue;
                }

                var added = Mathf.Min(space, remaining);
                item.AddQuantity(added);
                remaining -= added;
                RaiseChanged(item, InventoryChangeType.Added, added);
            }

            while (remaining > 0)
            {
                var stackAmount = Mathf.Min(definition.MaxStack, remaining);
                var newItem = new InventoryItem(definition, stackAmount);
                items.Add(newItem);
                remaining -= stackAmount;
                RaiseChanged(newItem, InventoryChangeType.Added, stackAmount);
            }

            return true;
        }

        public bool Remove(ItemDefinition definition, int quantity)
        {
            if (definition == null || quantity <= 0)
            {
                return false;
            }

            var remaining = quantity;

            for (var i = items.Count - 1; i >= 0 && remaining > 0; i--)
            {
                var item = items[i];
                if (item.Definition != definition)
                {
                    continue;
                }

                var removed = Mathf.Min(item.Quantity, remaining);
                item.AddQuantity(-removed);
                remaining -= removed;

                if (item.Quantity <= 0)
                {
                    items.RemoveAt(i);
                }

                RaiseChanged(item, InventoryChangeType.Removed, -removed);
            }

            return remaining == 0;
        }

        public bool Use(InventoryItem item, GameObject user, GameObject target = null)
        {
            if (item == null || !items.Contains(item))
            {
                return false;
            }

            var definition = item.Definition;
            if (definition == null)
            {
                return false;
            }

            var now = Time.time;
            if (item.IsOnCooldown(now))
            {
                Debug.Log($"Item {definition.DisplayName} is on cooldown ({item.GetRemainingCooldown(now):F1}s left).");
                return false;
            }

            var behavior = definition.UseBehavior;
            if (behavior == null)
            {
                Debug.LogWarning($"Item {definition.DisplayName} has no UseBehavior assigned.");
                return false;
            }

            var context = new ItemUseContext(this, user, target ?? user, item);
            if (!behavior.Use(in context))
            {
                return false;
            }

            item.MarkUsed(now);

            item.AddQuantity(-1);
            if (item.Quantity <= 0)
            {
                items.Remove(item);
            }

            RaiseChanged(item, InventoryChangeType.Used, -1);
            return true;
        }

        public InventoryItem FindFirst(ItemDefinition definition)
        {
            if (definition == null)
            {
                return null;
            }

            for (var i = 0; i < items.Count; i++)
            {
                if (items[i].Definition == definition)
                {
                    return items[i];
                }
            }

            return null;
        }

        public void Clear()
        {
            items.Clear();
            changedEvent?.Raise(new InventoryChangedEvent.InventoryChangedPayload
            {
                Source = this,
                Item = null,
                ChangeType = InventoryChangeType.Cleared,
                QuantityDelta = 0
            });
        }

        private void RaiseChanged(InventoryItem item, InventoryChangeType changeType, int quantityDelta)
        {
            if (changedEvent == null)
            {
                return;
            }

            changedEvent.Raise(new InventoryChangedEvent.InventoryChangedPayload
            {
                Source = this,
                Item = item,
                ChangeType = changeType,
                QuantityDelta = quantityDelta
            });
        }
    }
}
