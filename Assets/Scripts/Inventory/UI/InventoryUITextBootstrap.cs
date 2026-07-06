using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Normalizes legacy UI text so it stays readable at runtime without rebuilding the scene.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class InventoryUITextBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Apply(transform);
        }

        public static void Apply(Transform root)
        {
            if (root == null)
            {
                return;
            }

            var scaler = root.GetComponent<CanvasScaler>();
            UiRuntimeAssets.ConfigureCanvasScaler(scaler);

            foreach (var text in root.GetComponentsInChildren<Text>(true))
            {
                UiRuntimeAssets.ConfigureReadableText(text, UiRuntimeAssets.ResolveFontSize(text.gameObject.name));
            }
        }
    }
}
