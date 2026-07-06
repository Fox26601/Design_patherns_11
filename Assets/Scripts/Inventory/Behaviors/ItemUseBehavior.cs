using Inventory.Core;
using UnityEngine;

namespace Inventory.Behaviors
{
    /// <summary>
    /// Strategy pattern: defines how an item is used at runtime.
    /// </summary>
    public abstract class ItemUseBehavior : ScriptableObject
    {
        public abstract bool Use(in ItemUseContext context);
    }
}
