using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Runtime UI assets that do not depend on editor-only builtin resources.
    /// </summary>
    public static class UiRuntimeAssets
    {
        private static Sprite whiteSprite;
        private static Font uiFont;

        public static Sprite WhiteSprite
        {
            get
            {
                if (whiteSprite != null)
                {
                    return whiteSprite;
                }

                var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color[16];
                for (var i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Color.white;
                }

                texture.SetPixels(pixels);
                texture.Apply();
                whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
                return whiteSprite;
            }
        }

        public static Font GetFont()
        {
            if (uiFont != null)
            {
                return uiFont;
            }

            uiFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Arial", "Helvetica Neue", "Segoe UI", "Lucida Grande" },
                32);

            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return uiFont;
        }

        public static void ConfigureCanvasScaler(CanvasScaler scaler)
        {
            if (scaler == null)
            {
                return;
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        public static int ResolveFontSize(string objectName)
        {
            switch (objectName)
            {
                case "Title":
                    return 38;
                case "Name":
                    return 32;
                case "Description":
                    return 26;
                case "Stats":
                case "Cooldown":
                    return 24;
                case "StatusMessage":
                    return 22;
                case "HealthLabel":
                    return 26;
                case "AmmoLabel":
                    return 24;
                case "HintLabel":
                    return 22;
                case "Body":
                    return 22;
                case "Quantity":
                    return 26;
                case "Label":
                    return 24;
                case "FallbackLetter":
                    return 36;
                default:
                    return 22;
            }
        }

        public static void ConfigureReadableText(Text text, int minFontSize)
        {
            if (text == null)
            {
                return;
            }

            text.font = GetFont();
            text.fontSize = Mathf.Max(text.fontSize, minFontSize);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.resizeTextForBestFit = false;
            text.alignByGeometry = false;
            text.lineSpacing = 1.1f;

            if (text.color.a < 0.75f)
            {
                text.color = new Color(0.94f, 0.96f, 0.98f, 1f);
            }

            RemoveOutline(text);
        }

        public static void RemoveOutline(Text text)
        {
            if (text == null)
            {
                return;
            }

            var outline = text.GetComponent<Outline>();
            if (outline != null)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(outline);
                }
                else
                {
                    Object.DestroyImmediate(outline);
                }
            }
        }
    }
}
