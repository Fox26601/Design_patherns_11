using System;
using Inventory.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Single inventory slot widget. Displays icon, stack count, and cooldown overlay.
    /// </summary>
    public class InventorySlotView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private Image backgroundImage;
        private Image iconImage;
        private Image cooldownOverlay;
        private Image selectionBorder;
        private Text quantityText;
        private Text fallbackLetterText;

        private InventoryItem boundItem;
        private int slotIndex;

        public int SlotIndex => slotIndex;
        public InventoryItem BoundItem => boundItem;
        public bool HasItem => boundItem != null && boundItem.Definition != null;

        public event Action<int> SlotClicked;
        public event Action<int, InventoryItem> SlotHoverEntered;
        public event Action SlotHoverExited;

        public void Configure(
            Image background,
            Image icon,
            Image cooldown,
            Image selection,
            Text quantity,
            Text fallbackLetter)
        {
            backgroundImage = background;
            iconImage = icon;
            cooldownOverlay = cooldown;
            selectionBorder = selection;
            quantityText = quantity;
            fallbackLetterText = fallbackLetter;
        }

        public void Initialize(int index, InventoryUIConfig config)
        {
            slotIndex = index;
            SetSelected(false);
            Clear(config);
        }

        public void Bind(InventoryItem item, InventoryUIConfig config)
        {
            boundItem = item;

            if (!HasItem)
            {
                Clear(config);
                return;
            }

            var definition = item.Definition;
            backgroundImage.color = config.SlotFilledColor;

            if (definition.Icon != null)
            {
                iconImage.enabled = true;
                iconImage.sprite = definition.Icon;
                iconImage.color = Color.white;
                SetFallbackLetter(string.Empty);
            }
            else
            {
                iconImage.enabled = false;
                iconImage.sprite = null;
                var letter = string.IsNullOrEmpty(definition.DisplayName)
                    ? "?"
                    : definition.DisplayName.Substring(0, 1).ToUpperInvariant();
                SetFallbackLetter(letter);
            }

            quantityText.text = item.Quantity.ToString();
            quantityText.enabled = true;
            cooldownOverlay.fillAmount = item.IsOnCooldown(Time.time) ? 1f : 0f;
            cooldownOverlay.color = config.CooldownOverlayColor;
        }

        public void Clear(InventoryUIConfig config)
        {
            boundItem = null;
            backgroundImage.color = config.SlotEmptyColor;
            iconImage.enabled = false;
            iconImage.sprite = null;
            SetFallbackLetter(string.Empty);
            quantityText.text = string.Empty;
            quantityText.enabled = false;
            cooldownOverlay.fillAmount = 0f;
            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            if (selectionBorder != null)
            {
                selectionBorder.enabled = selected;
            }
        }

        public void RefreshCooldown(InventoryUIConfig config)
        {
            if (!HasItem)
            {
                cooldownOverlay.fillAmount = 0f;
                return;
            }

            var remaining = boundItem.GetRemainingCooldown(Time.time);
            var total = boundItem.Definition.Cooldown;
            cooldownOverlay.fillAmount = total > 0f ? remaining / total : 0f;
            cooldownOverlay.color = config.CooldownOverlayColor;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SlotClicked?.Invoke(slotIndex);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (HasItem)
            {
                SlotHoverEntered?.Invoke(slotIndex, boundItem);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SlotHoverExited?.Invoke();
        }

        private void SetFallbackLetter(string letter)
        {
            if (fallbackLetterText == null)
            {
                return;
            }

            fallbackLetterText.text = letter;
            fallbackLetterText.enabled = !string.IsNullOrEmpty(letter);
        }
    }
}
