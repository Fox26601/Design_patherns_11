using Inventory.Runtime;
using UnityEngine;

namespace Inventory.Core
{
    /// <summary>
    /// Context passed to item use behaviors at runtime.
    /// </summary>
    public readonly struct ItemUseContext
    {
        public Runtime.Inventory Inventory { get; }
        public GameObject User { get; }
        public GameObject Target { get; }
        public InventoryItem Item { get; }

        public ItemUseContext(Runtime.Inventory inventory, GameObject user, GameObject target, InventoryItem item)
        {
            Inventory = inventory;
            User = user;
            Target = target;
            Item = item;
        }
    }
}
