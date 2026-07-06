using Inventory.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Shows detailed info and actions for the selected inventory item.
    /// </summary>
    public class InventoryItemDetailView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text cooldownText;
        [SerializeField] private Button useButton;
        [SerializeField] private Text useButtonLabel;

        private InventoryItem currentItem;

        public Button UseButton => useButton;

        public void ShowEmpty()
        {
            currentItem = null;
            iconImage.enabled = false;
            nameText.text = "Select an item";
            descriptionText.text = "Choose an item from the grid on the left, then press USE ITEM.";
            statsText.text = string.Empty;
            cooldownText.text = string.Empty;
            useButton.interactable = false;
            useButtonLabel.text = "Use";
        }

        public void Show(InventoryItem item, InventoryUIConfig config)
        {
            currentItem = item;

            if (item == null || item.Definition == null)
            {
                ShowEmpty();
                return;
            }

            var definition = item.Definition;
            iconImage.enabled = true;
            iconImage.sprite = definition.Icon;
            iconImage.color = definition.Icon != null ? Color.white : config.AccentColor;
            nameText.text = definition.DisplayName;
            descriptionText.text = string.IsNullOrWhiteSpace(definition.Description)
                ? "No description available."
                : definition.Description;
            statsText.text = $"Quantity: {item.Quantity}\nMax stack: {definition.MaxStack}";

            RefreshCooldownState();
        }

        public void RefreshCooldownState()
        {
            if (currentItem == null || currentItem.Definition == null)
            {
                return;
            }

            var definition = currentItem.Definition;
            var onCooldown = currentItem.IsOnCooldown(Time.time);
            var remaining = currentItem.GetRemainingCooldown(Time.time);

            if (definition.Cooldown > 0f)
            {
                cooldownText.text = onCooldown
                    ? $"Cooldown: {remaining:F1}s / {definition.Cooldown:F1}s"
                    : $"Cooldown: {definition.Cooldown:F1}s";
            }
            else
            {
                cooldownText.text = "Cooldown: none";
            }

            var canUse = definition.UseBehavior != null && !onCooldown && currentItem.Quantity > 0;
            useButton.interactable = canUse;
            useButtonLabel.text = onCooldown ? "On Cooldown" : "Use Item";
        }

        public InventoryItem GetCurrentItem()
        {
            return currentItem;
        }
    }
}
