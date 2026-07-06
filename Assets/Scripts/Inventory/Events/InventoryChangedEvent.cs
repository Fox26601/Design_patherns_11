using System;
using Inventory.Runtime;
using UnityEngine;

namespace Inventory.Events
{
    public enum InventoryChangeType
    {
        Added,
        Removed,
        Used,
        Cleared
    }

    /// <summary>
    /// Observer pattern: ScriptableObject event channel for inventory changes.
    /// </summary>
    [CreateAssetMenu(fileName = "InventoryChangedEvent", menuName = "Inventory/Events/Inventory Changed")]
    public class InventoryChangedEvent : ScriptableObject
    {
        [Serializable]
        public class InventoryChangedPayload
        {
            public Runtime.Inventory Source;
            public InventoryItem Item;
            public InventoryChangeType ChangeType;
            public int QuantityDelta;
        }

        private event Action<InventoryChangedPayload> Raised;

        public void Raise(InventoryChangedPayload payload)
        {
            if (payload == null)
            {
                return;
            }

            Raised?.Invoke(payload);
        }

        public void Register(Action<InventoryChangedPayload> listener)
        {
            Raised += listener;
        }

        public void Unregister(Action<InventoryChangedPayload> listener)
        {
            Raised -= listener;
        }
    }
}
