#if UNITY_EDITOR
using System.IO;
using Inventory.Behaviors;
using Inventory.Definitions;
using Inventory.Events;
using Inventory.Example;
using Inventory.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Inventory.Editor
{
    public static class InventoryDemoSceneCreator
    {
        private const string ScenePath = "Assets/Scenes/InventoryDemo.unity";

        [MenuItem("Inventory/Setup Demo Scene")]
        public static void CreateFromMenu()
        {
            Create();
        }

        public static void Create()
        {
            EnsureFolder("Assets/Data/Inventory/Behaviors");
            EnsureFolder("Assets/Data/Inventory/Items");
            EnsureFolder("Assets/Data/Inventory/Events");
            EnsureFolder("Assets/Scenes");

            var healBehavior = LoadOrCreate<HealUseBehavior>(
                "Assets/Data/Inventory/Behaviors/HealUseBehavior.asset");
            var ammoBehavior = LoadOrCreate<AmmoRefillUseBehavior>(
                "Assets/Data/Inventory/Behaviors/AmmoRefillUseBehavior.asset");
            var buffBehavior = LoadOrCreate<BuffUseBehavior>(
                "Assets/Data/Inventory/Behaviors/BuffUseBehavior.asset");
            var changedEvent = LoadOrCreate<InventoryChangedEvent>(
                "Assets/Data/Inventory/Events/InventoryChangedEvent.asset");

            var healPotion = LoadOrCreateItem(
                "Assets/Data/Inventory/Items/HealPotion.asset",
                "heal_potion",
                "Heal Potion",
                10,
                2f,
                healBehavior);
            var ammoPack = LoadOrCreateItem(
                "Assets/Data/Inventory/Items/AmmoPack.asset",
                "ammo_pack",
                "Ammo Pack",
                20,
                1f,
                ammoBehavior);
            var speedBuff = LoadOrCreateItem(
                "Assets/Data/Inventory/Items/SpeedBuff.asset",
                "speed_buff",
                "Speed Buff",
                5,
                5f,
                buffBehavior);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var player = new GameObject("InventoryPlayer");
            var inventory = player.AddComponent<Runtime.Inventory>();
            var listener = player.AddComponent<InventoryChangedListener>();
            var demo = player.AddComponent<InventoryDemo>();
            player.AddComponent<HealthComponent>();
            player.AddComponent<AmmoComponent>();
            player.AddComponent<BuffComponent>();

            SetSerializedReference(inventory, "changedEvent", changedEvent);
            SetSerializedReference(listener, "changedEvent", changedEvent);
            SetSerializedReference(demo, "inventory", inventory);
            SetSerializedReference(demo, "healPotion", healPotion);
            SetSerializedReference(demo, "ammoPack", ammoPack);
            SetSerializedReference(demo, "speedBuff", speedBuff);
            SetSerializedInt(demo, "addQuantityPerItem", 2);

            EditorUtility.SetDirty(player);
            EditorUtility.SetDirty(inventory);
            EditorUtility.SetDirty(listener);
            EditorUtility.SetDirty(demo);
            EditorSceneManager.MarkSceneDirty(scene);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);

            Debug.Log($"Inventory demo scene created at {ScenePath}. Press Play to run the demo.");
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static ItemDefinition LoadOrCreateItem(
            string path,
            string id,
            string displayName,
            int maxStack,
            float cooldown,
            ItemUseBehavior behavior)
        {
            var asset = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<ItemDefinition>();
                AssetDatabase.CreateAsset(asset, path);
            }

            var serializedObject = new SerializedObject(asset);
            serializedObject.FindProperty("id").stringValue = id;
            serializedObject.FindProperty("displayName").stringValue = displayName;
            serializedObject.FindProperty("maxStack").intValue = maxStack;
            serializedObject.FindProperty("cooldown").floatValue = cooldown;
            serializedObject.FindProperty("useBehavior").objectReferenceValue = behavior;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            return asset;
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

        private static void SetSerializedReference(Object target, string propertyName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            var property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogError($"Missing serialized property '{propertyName}' on {target.GetType().Name}.");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void SetSerializedInt(Object target, string propertyName, int value)
        {
            var serializedObject = new SerializedObject(target);
            serializedObject.FindProperty(propertyName).intValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var scene in scenes)
            {
                if (scene.path == scenePath)
                {
                    return;
                }
            }

            var updated = new EditorBuildSettingsScene[scenes.Length + 1];
            scenes.CopyTo(updated, 0);
            updated[scenes.Length] = new EditorBuildSettingsScene(scenePath, true);
            EditorBuildSettings.scenes = updated;
        }
    }
}
#endif
