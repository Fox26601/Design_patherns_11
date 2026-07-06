using Inventory.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Compact hover tooltip for inventory slots.
    /// </summary>
    public class InventoryTooltipView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Vector2 screenOffset = new(16f, -16f);

        private void Awake()
        {
            Hide();
        }

        public void Show(InventoryItem item, Vector2 screenPosition)
        {
            if (item == null || item.Definition == null)
            {
                Hide();
                return;
            }

            var definition = item.Definition;
            titleText.text = definition.DisplayName;
            bodyText.text =
                $"Qty: {item.Quantity}\n" +
                $"Cooldown: {definition.Cooldown:F1}s\n" +
                (string.IsNullOrWhiteSpace(definition.Description) ? string.Empty : definition.Description);

            rectTransform.position = screenPosition + screenOffset;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        public void Hide()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }
    }
}
