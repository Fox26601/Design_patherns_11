using Inventory.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Inventory.Events
{
    /// <summary>
    /// MonoBehaviour listener that bridges SO events to UnityEvent / logs.
    /// </summary>
    public class InventoryChangedListener : MonoBehaviour
    {
        [SerializeField] private InventoryChangedEvent changedEvent;
        [SerializeField] private UnityEvent<InventoryChangedEvent.InventoryChangedPayload> onInventoryChanged;

        private void OnEnable()
        {
            if (changedEvent != null)
            {
                changedEvent.Register(HandleInventoryChanged);
            }
        }

        private void OnDisable()
        {
            if (changedEvent != null)
            {
                changedEvent.Unregister(HandleInventoryChanged);
            }
        }

        private void HandleInventoryChanged(InventoryChangedEvent.InventoryChangedPayload payload)
        {
            onInventoryChanged?.Invoke(payload);

            var itemName = payload.Item?.Definition != null
                ? payload.Item.Definition.DisplayName
                : "Unknown";

            Debug.Log(
                $"[InventoryChanged] {payload.ChangeType}: {itemName} " +
                $"(delta: {payload.QuantityDelta}) on {payload.Source?.name}");
        }
    }
}
