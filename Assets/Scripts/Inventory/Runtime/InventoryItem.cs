using System;
using Inventory.Definitions;
using UnityEngine;

namespace Inventory.Runtime
{
    /// <summary>
    /// Runtime instance of an item. Cooldown state lives here, not on ItemDefinition.
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        [SerializeField] private ItemDefinition definition;
        [SerializeField] private int quantity;
        [SerializeField] private float lastUsedTime;

        public ItemDefinition Definition => definition;
        public int Quantity => quantity;
        public float LastUsedTime => lastUsedTime;

        public InventoryItem(ItemDefinition definition, int quantity)
        {
            this.definition = definition;
            this.quantity = Mathf.Max(0, quantity);
            lastUsedTime = float.NegativeInfinity;
        }

        public bool IsOnCooldown(float now)
        {
            if (definition == null || definition.Cooldown <= 0f)
            {
                return false;
            }

            return now - lastUsedTime < definition.Cooldown;
        }

        public float GetRemainingCooldown(float now)
        {
            if (definition == null || definition.Cooldown <= 0f)
            {
                return 0f;
            }

            return Mathf.Max(0f, definition.Cooldown - (now - lastUsedTime));
        }

        public void MarkUsed(float now)
        {
            lastUsedTime = now;
        }

        public void AddQuantity(int amount)
        {
            quantity = Mathf.Max(0, quantity + amount);
        }

        public void SetQuantity(int amount)
        {
            quantity = Mathf.Max(0, amount);
        }
    }
}
