using Inventory.Definitions;
using Inventory.Runtime;
using UnityEngine;

namespace Inventory.Example
{
    /// <summary>
    /// Bootstraps demo inventory content. Item usage is handled through the UI.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class InventoryDemo : MonoBehaviour
    {
        [SerializeField] private Runtime.Inventory inventory;
        [SerializeField] private ItemDefinition healPotion;
        [SerializeField] private ItemDefinition ammoPack;
        [SerializeField] private ItemDefinition speedBuff;
        [SerializeField] private int addQuantityPerItem = 3;
        [SerializeField] private float demoDamageAmount = 40f;

        private void Start()
        {
            if (inventory == null)
            {
                inventory = GetComponent<Runtime.Inventory>();
            }

            if (inventory == null)
            {
                Debug.LogError("InventoryDemo: Inventory reference is missing.");
                return;
            }

            TryAdd(healPotion);
            TryAdd(ammoPack);
            TryAdd(speedBuff);

            if (demoDamageAmount > 0f)
            {
                GetComponent<HealthComponent>()?.Damage(demoDamageAmount);
            }
        }

        private void TryAdd(ItemDefinition definition)
        {
            if (definition == null)
            {
                return;
            }

            inventory.Add(definition, addQuantityPerItem);
        }
    }
}
