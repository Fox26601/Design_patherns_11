#if UNITY_EDITOR
using System.IO;
using Inventory.Definitions;
using Inventory.Events;
using Inventory.Example;
using Inventory.Runtime;
using Inventory.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Inventory.Editor
{
    public static class InventoryUIBuilder
    {
        private const string ScenePath = "Assets/Scenes/InventoryDemo.unity";
        private const string ConfigPath = "Assets/Data/Inventory/UI/InventoryUIConfig.asset";
        private const string IconsFolder = "Assets/Data/Inventory/Icons";
        private const int UiLayer = 5;

        private static Sprite panelSprite;
        private static Sprite buttonSprite;
        private static Font uiFont;

        [MenuItem("Inventory/Setup Demo Scene With UI")]
        public static void CreateFromMenu()
        {
            Build();
        }

        public static void Build()
        {
            CacheAssets();
            InventoryDemoSceneCreator.Create();

            EnsureFolder("Assets/Data/Inventory/UI");
            EnsureFolder(IconsFolder);

            var config = LoadOrCreateConfig();
            AssignItemIconsAndDescriptions(forceRegenerate: true);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            config = AssetDatabase.LoadAssetAtPath<InventoryUIConfig>(ConfigPath);

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var player = GameObject.Find("InventoryPlayer");
            if (player == null)
            {
                Debug.LogError("InventoryUIBuilder: InventoryPlayer not found.");
                return;
            }

            RemoveExistingUi();

            var canvasRoot = CreateCanvasRoot();
            var overlay = CreateOverlay(canvasRoot.transform, config);
            var hud = CreateStatusHud(canvasRoot.transform, config);
            var panel = CreateInventoryPanel(canvasRoot.transform, config);
            var slotGrid = CreateSlotGrid(panel.transform, config);
            var detail = CreateDetailPanel(panel.transform, config);
            var tooltip = CreateTooltip(canvasRoot.transform);
            var controller = canvasRoot.AddComponent<InventoryUIController>();

            var inventory = player.GetComponent<Runtime.Inventory>();
            var changedEvent = AssetDatabase.LoadAssetAtPath<InventoryChangedEvent>(
                "Assets/Data/Inventory/Events/InventoryChangedEvent.asset");

            WireController(controller, inventory, changedEvent, config, player, overlay, panel, slotGrid, detail, tooltip, hud);
            WirePlayer(player, inventory, changedEvent);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("Adaptive inventory UI built. Press Play, then Tab or I.");
        }

        private static void CacheAssets()
        {
            panelSprite = UiRuntimeAssets.WhiteSprite;
            buttonSprite = UiRuntimeAssets.WhiteSprite;
            uiFont = UiRuntimeAssets.GetFont();
        }

        private static void RemoveExistingUi()
        {
            foreach (var name in new[] { "InventoryCanvas", "EventSystem" })
            {
                var existing = GameObject.Find(name);
                if (existing != null)
                {
                    Object.DestroyImmediate(existing);
                }
            }
        }

        private static InventoryUIConfig LoadOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<InventoryUIConfig>(ConfigPath);
            if (config != null)
            {
                return config;
            }

            config = ScriptableObject.CreateInstance<InventoryUIConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            return config;
        }

        private static void AssignItemIconsAndDescriptions(bool forceRegenerate)
        {
            SetItem("Assets/Data/Inventory/Items/HealPotion.asset", "Restores 25 health when used.",
                CreateIcon("HealPotion.png", new Color(0.9f, 0.25f, 0.3f), forceRegenerate));
            SetItem("Assets/Data/Inventory/Items/AmmoPack.asset", "Adds 30 rounds to your ammo reserve.",
                CreateIcon("AmmoPack.png", new Color(0.95f, 0.78f, 0.2f), forceRegenerate));
            SetItem("Assets/Data/Inventory/Items/SpeedBuff.asset", "Applies a temporary speed boost.",
                CreateIcon("SpeedBuff.png", new Color(0.3f, 0.85f, 1f), forceRegenerate));
        }

        private static void SetItem(string path, string description, Sprite icon)
        {
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (item == null)
            {
                return;
            }

            var so = new SerializedObject(item);
            so.FindProperty("description").stringValue = description;
            so.FindProperty("icon").objectReferenceValue = icon;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite CreateIcon(string fileName, Color color, bool forceRegenerate)
        {
            var path = $"{IconsFolder}/{fileName}";
            if (!forceRegenerate && File.Exists(path))
            {
                var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (existing != null)
                {
                    return existing;
                }
            }

            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var pixels = new Color[64 * 64];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 64f;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static GameObject CreateCanvasRoot()
        {
            var canvasGo = new GameObject("InventoryCanvas");
            SetLayer(canvasGo);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            canvasGo.AddComponent<InventoryUITextBootstrap>();

            var eventSystem = new GameObject("EventSystem");
            SetLayer(eventSystem);
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            return canvasGo;
        }

        private static GameObject CreateOverlay(Transform parent, InventoryUIConfig config)
        {
            var overlay = CreateStretchPanel(parent, "Overlay", config.OverlayColor);
            var group = overlay.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            return overlay;
        }

        private static PlayerStatusHUDView CreateStatusHud(Transform parent, InventoryUIConfig config)
        {
            var root = CreateAnchoredPanel(parent, "StatusHUD",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(460f, 150f),
                new Color(0f, 0f, 0f, 0.7f));

            var healthSlider = CreateSlider(root.transform, "HealthSlider", new Color(0.9f, 0.25f, 0.25f));
            SetAnchoredRect(healthSlider.GetComponent<RectTransform>(), new Vector2(0.05f, 0.56f), new Vector2(0.95f, 0.74f));

            var healthLabel = CreateText(root.transform, "HealthLabel", "HP 100/100", 26, TextAnchor.MiddleLeft);
            SetAnchoredRect(healthLabel.rectTransform, new Vector2(0.05f, 0.76f), new Vector2(0.95f, 0.95f));

            var ammoLabel = CreateText(root.transform, "AmmoLabel", "Ammo 30/120", 24, TextAnchor.MiddleLeft);
            SetAnchoredRect(ammoLabel.rectTransform, new Vector2(0.05f, 0.32f), new Vector2(0.95f, 0.52f));

            var hint = CreateText(root.transform, "HintLabel", "Press Tab or I to open inventory", 22, TextAnchor.MiddleLeft);
            SetAnchoredRect(hint.rectTransform, new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.28f));

            var hud = root.AddComponent<PlayerStatusHUDView>();
            SetRef(hud, "healthSlider", healthSlider);
            SetRef(hud, "healthLabel", healthLabel);
            SetRef(hud, "ammoLabel", ammoLabel);
            SetRef(hud, "hintLabel", hint);
            return hud;
        }

        private static GameObject CreateInventoryPanel(Transform parent, InventoryUIConfig config)
        {
            var panel = CreateStretchPanel(parent, "InventoryPanel", config.PanelColor);
            var stretch = panel.GetComponent<RectTransform>();
            stretch.anchorMin = new Vector2(0.08f, 0.08f);
            stretch.anchorMax = new Vector2(0.92f, 0.92f);
            stretch.offsetMin = Vector2.zero;
            stretch.offsetMax = Vector2.zero;

            var group = panel.AddComponent<CanvasGroup>();
            group.alpha = 0f;

            var title = CreateText(panel.transform, "Title", "INVENTORY", 38, TextAnchor.MiddleLeft);
            SetAnchoredRect(title.rectTransform, new Vector2(0.03f, 0.9f), new Vector2(0.7f, 0.98f));

            CreateButton(panel.transform, "CloseButton", "X", new Vector2(0.97f, 0.94f), new Vector2(56f, 56f), config.AccentColor);

            var status = CreateText(panel.transform, "StatusMessage", "Click a slot to inspect an item.", 22, TextAnchor.MiddleLeft);
            SetAnchoredRect(status.rectTransform, new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.08f));

            return panel;
        }

        private static InventorySlotGridView CreateSlotGrid(Transform panel, InventoryUIConfig config)
        {
            var gridRoot = CreateStretchPanel(panel, "SlotGrid", new Color(0f, 0f, 0f, 0.25f));
            var gridRect = gridRoot.GetComponent<RectTransform>();
            gridRect.anchorMin = new Vector2(0.03f, 0.1f);
            gridRect.anchorMax = new Vector2(0.55f, 0.88f);
            gridRect.offsetMin = Vector2.zero;
            gridRect.offsetMax = Vector2.zero;

            var contentGo = new GameObject("SlotGridContent", typeof(RectTransform));
            SetLayer(contentGo);
            contentGo.transform.SetParent(gridRoot.transform, false);
            Stretch(contentGo.GetComponent<RectTransform>());

            var grid = contentGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(config.SlotSize, config.SlotSize);
            grid.spacing = new Vector2(config.SlotSpacing, config.SlotSpacing);
            grid.padding = new RectOffset(16, 16, 16, 16);
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = config.GridColumns;

            var gridView = gridRoot.AddComponent<InventorySlotGridView>();
            SetRef(gridView, "gridLayout", grid);
            SetRef(gridView, "slotsContainer", contentGo.transform);
            return gridView;
        }

        private static InventoryItemDetailView CreateDetailPanel(Transform panel, InventoryUIConfig config)
        {
            var detailRoot = CreateStretchPanel(panel, "ItemDetail", new Color(0f, 0f, 0f, 0.3f));
            var detailRect = detailRoot.GetComponent<RectTransform>();
            detailRect.anchorMin = new Vector2(0.57f, 0.1f);
            detailRect.anchorMax = new Vector2(0.97f, 0.88f);
            detailRect.offsetMin = Vector2.zero;
            detailRect.offsetMax = Vector2.zero;

            var icon = CreateImage(detailRoot.transform, "Icon", Color.white);
            SetAnchoredRect(icon.rectTransform, new Vector2(0.06f, 0.72f), new Vector2(0.38f, 0.96f));

            var name = CreateText(detailRoot.transform, "Name", "Select an item", 32, TextAnchor.UpperLeft);
            SetAnchoredRect(name.rectTransform, new Vector2(0.42f, 0.82f), new Vector2(0.96f, 0.96f));

            var description = CreateText(detailRoot.transform, "Description",
                "Choose an item from the grid on the left, then press Use Item.", 26, TextAnchor.UpperLeft);
            SetAnchoredRect(description.rectTransform, new Vector2(0.06f, 0.42f), new Vector2(0.94f, 0.72f));

            var stats = CreateText(detailRoot.transform, "Stats", string.Empty, 24, TextAnchor.UpperLeft);
            SetAnchoredRect(stats.rectTransform, new Vector2(0.06f, 0.28f), new Vector2(0.94f, 0.4f));

            var cooldown = CreateText(detailRoot.transform, "Cooldown", string.Empty, 24, TextAnchor.UpperLeft);
            SetAnchoredRect(cooldown.rectTransform, new Vector2(0.06f, 0.16f), new Vector2(0.94f, 0.26f));

            var useButton = CreateButton(detailRoot.transform, "UseButton", "USE ITEM",
                new Vector2(0.5f, 0.07f), new Vector2(220f, 52f), config.AccentColor);

            var detail = detailRoot.AddComponent<InventoryItemDetailView>();
            SetRef(detail, "iconImage", icon);
            SetRef(detail, "nameText", name);
            SetRef(detail, "descriptionText", description);
            SetRef(detail, "statsText", stats);
            SetRef(detail, "cooldownText", cooldown);
            SetRef(detail, "useButton", useButton);
            SetRef(detail, "useButtonLabel", useButton.GetComponentInChildren<Text>());
            return detail;
        }

        private static InventoryTooltipView CreateTooltip(Transform parent)
        {
            var root = CreateAnchoredPanel(parent, "Tooltip", Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(280f, 130f),
                new Color(0.05f, 0.06f, 0.08f, 0.95f));
            var group = root.AddComponent<CanvasGroup>();
            group.alpha = 0f;

            var title = CreateText(root.transform, "Title", string.Empty, 24, TextAnchor.UpperLeft);
            SetAnchoredRect(title.rectTransform, new Vector2(0.06f, 0.55f), new Vector2(0.94f, 0.92f));

            var body = CreateText(root.transform, "Body", string.Empty, 22, TextAnchor.UpperLeft);
            SetAnchoredRect(body.rectTransform, new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.52f));

            var tooltip = root.AddComponent<InventoryTooltipView>();
            SetRef(tooltip, "canvasGroup", group);
            SetRef(tooltip, "rectTransform", root.GetComponent<RectTransform>());
            SetRef(tooltip, "titleText", title);
            SetRef(tooltip, "bodyText", body);
            return tooltip;
        }

        private static void WireController(
            InventoryUIController controller,
            Runtime.Inventory inventory,
            InventoryChangedEvent changedEvent,
            InventoryUIConfig config,
            GameObject player,
            GameObject overlay,
            GameObject panel,
            InventorySlotGridView slotGrid,
            InventoryItemDetailView detail,
            InventoryTooltipView tooltip,
            PlayerStatusHUDView hud)
        {
            SetRef(controller, "inventory", inventory);
            SetRef(controller, "changedEvent", changedEvent);
            SetRef(controller, "config", config);
            SetRef(controller, "player", player);
            SetRef(controller, "overlayCanvasGroup", overlay.GetComponent<CanvasGroup>());
            SetRef(controller, "panelCanvasGroup", panel.GetComponent<CanvasGroup>());
            SetRef(controller, "slotGrid", slotGrid);
            SetRef(controller, "itemDetail", detail);
            SetRef(controller, "tooltip", tooltip);
            SetRef(controller, "statusHud", hud);
            SetRef(controller, "statusMessageText", panel.transform.Find("StatusMessage")?.GetComponent<Text>());
            SetRef(controller, "closeButton", panel.transform.Find("CloseButton")?.GetComponent<Button>());
            SetRef(controller, "useButton", detail.UseButton);
        }

        private static void WirePlayer(GameObject player, Runtime.Inventory inventory, InventoryChangedEvent changedEvent)
        {
            var demo = player.GetComponent<InventoryDemo>();
            var listener = player.GetComponent<InventoryChangedListener>();
            var healPotion = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/Data/Inventory/Items/HealPotion.asset");
            var ammoPack = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/Data/Inventory/Items/AmmoPack.asset");
            var speedBuff = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/Data/Inventory/Items/SpeedBuff.asset");

            SetRef(inventory, "changedEvent", changedEvent);
            if (listener != null)
            {
                SetRef(listener, "changedEvent", changedEvent);
            }

            if (demo != null)
            {
                SetRef(demo, "inventory", inventory);
                SetRef(demo, "healPotion", healPotion);
                SetRef(demo, "ammoPack", ammoPack);
                SetRef(demo, "speedBuff", speedBuff);
                SetInt(demo, "addQuantityPerItem", 3);
            }
        }

        private static GameObject CreateStretchPanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            SetLayer(go);
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            ApplyPanelSprite(image, color);
            Stretch(go.GetComponent<RectTransform>());
            return go;
        }

        private static GameObject CreateAnchoredPanel(
            Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size,
            Color color)
        {
            var go = CreateStretchPanel(parent, name, color);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = anchorMin == anchorMax ? anchorMin : new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            if (anchorMin != anchorMax)
            {
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            return go;
        }

        private static Image CreateImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            SetLayer(go);
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = buttonSprite;
            image.type = Image.Type.Simple;
            image.color = color;
            image.preserveAspect = true;
            return image;
        }

        private static Text CreateText(Transform parent, string name, string value, int fontSize, TextAnchor anchor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            SetLayer(go);
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.text = value;
            text.alignment = anchor;
            text.color = Color.white;
            UiRuntimeAssets.ConfigureReadableText(text, fontSize);
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            SetLayer(go);
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = buttonSprite;
            image.type = Image.Type.Simple;
            image.color = color;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;

            var labelText = CreateText(go.transform, "Label", label, 24, TextAnchor.MiddleCenter);
            Stretch(labelText.rectTransform);

            return go.GetComponent<Button>();
        }

        private static Slider CreateSlider(Transform parent, string name, Color fillColor)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Slider));
            SetLayer(root);
            root.transform.SetParent(parent, false);

            var background = CreateImage(root.transform, "Background", new Color(0.15f, 0.15f, 0.15f, 1f));
            Stretch(background.rectTransform);
            background.type = Image.Type.Simple;
            background.sprite = panelSprite;

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            SetLayer(fillArea);
            fillArea.transform.SetParent(root.transform, false);
            Stretch(fillArea.GetComponent<RectTransform>(), 4f);

            var fill = CreateImage(fillArea.transform, "Fill", fillColor);
            Stretch(fill.rectTransform);
            fill.type = Image.Type.Simple;
            fill.sprite = panelSprite;

            var slider = root.GetComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.targetGraphic = fill;
            slider.interactable = false;
            return slider;
        }

        private static void ApplyPanelSprite(Image image, Color color)
        {
            image.sprite = panelSprite;
            image.type = Image.Type.Simple;
            image.color = color;
        }

        private static void Stretch(RectTransform rect, float padding = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padding, padding);
            rect.offsetMax = new Vector2(-padding, -padding);
        }

        private static void SetAnchoredRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetLayer(GameObject go)
        {
            go.layer = UiLayer;
        }

        private static void SetRef(Object target, string propertyName, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(propertyName);
            if (prop == null)
            {
                Debug.LogError($"Missing property '{propertyName}' on {target.GetType().Name}");
                return;
            }

            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void SetInt(Object target, string propertyName, int value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(propertyName).intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            var folderName = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
#endif
