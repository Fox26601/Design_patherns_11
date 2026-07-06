using Inventory.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Creates inventory slot widgets at runtime without prefab dependencies.
    /// </summary>
    public static class InventorySlotFactory
    {
        private static Sprite panelSprite;
        private static Font uiFont;

        public static InventorySlotView Create(Transform parent, InventoryUIConfig config)
        {
            CacheAssets();

            var root = CreateUiObject("Slot", parent);
            var rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(config.SlotSize, config.SlotSize);

            var background = CreateImage(root.transform, "Background", config.SlotEmptyColor, sliced: true);
            Stretch(background.rectTransform, 0f);

            var border = CreateImage(root.transform, "Border", config.SlotBorderColor, sliced: true);
            Stretch(border.rectTransform, 0f);
            border.raycastTarget = false;

            var icon = CreateImage(root.transform, "Icon", Color.white, sliced: false);
            Stretch(icon.rectTransform, 14f);
            icon.preserveAspect = true;

            var fallbackLetter = CreateText(root.transform, "FallbackLetter", string.Empty, 36, TextAnchor.MiddleCenter);
            Stretch(fallbackLetter.rectTransform, 14f);
            fallbackLetter.enabled = false;

            var cooldown = CreateImage(root.transform, "Cooldown", config.CooldownOverlayColor, sliced: false);
            Stretch(cooldown.rectTransform, 0f);
            cooldown.type = Image.Type.Filled;
            cooldown.fillMethod = Image.FillMethod.Radial360;
            cooldown.fillOrigin = (int)Image.Origin360.Top;
            cooldown.fillAmount = 0f;
            cooldown.raycastTarget = false;

            var selection = CreateImage(root.transform, "Selection", config.SlotSelectedColor, sliced: true);
            Stretch(selection.rectTransform, -3f);
            selection.enabled = false;
            selection.raycastTarget = false;

            var quantity = CreateText(root.transform, "Quantity", string.Empty, 26, TextAnchor.LowerRight);
            var quantityRect = quantity.rectTransform;
            quantityRect.anchorMin = Vector2.zero;
            quantityRect.anchorMax = Vector2.one;
            quantityRect.offsetMin = new Vector2(6f, 6f);
            quantityRect.offsetMax = new Vector2(-6f, -6f);

            var slotView = root.AddComponent<InventorySlotView>();
            slotView.Configure(background, icon, cooldown, selection, quantity, fallbackLetter);
            return slotView;
        }

        private static void CacheAssets()
        {
            panelSprite = UiRuntimeAssets.WhiteSprite;
            uiFont = UiRuntimeAssets.GetFont();
        }

        private static GameObject CreateUiObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(parent, false);
            return go;
        }

        private static Image CreateImage(Transform parent, string name, Color color, bool sliced)
        {
            var go = CreateUiObject(name, parent);
            go.AddComponent<CanvasRenderer>();
            var image = go.AddComponent<Image>();
            image.sprite = panelSprite;
            image.type = Image.Type.Simple;
            image.color = color;
            return image;
        }

        private static Text CreateText(Transform parent, string name, string value, int fontSize, TextAnchor anchor)
        {
            var go = CreateUiObject(name, parent);
            go.AddComponent<CanvasRenderer>();
            var text = go.AddComponent<Text>();
            text.text = value;
            text.alignment = anchor;
            text.color = Color.white;
            UiRuntimeAssets.ConfigureReadableText(text, fontSize);
            return text;
        }

        private static void Stretch(RectTransform rect, float padding)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padding, padding);
            rect.offsetMax = new Vector2(-padding, -padding);
        }
    }
}
