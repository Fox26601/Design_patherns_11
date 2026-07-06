using UnityEngine;

namespace Inventory.Example
{
    /// <summary>
    /// Minimal buff holder for BuffUseBehavior demo.
    /// </summary>
    public class BuffComponent : MonoBehaviour
    {
        public void ApplyBuff(string buffId, float duration, float magnitude)
        {
            Debug.Log(
                $"[Buff] {name} received '{buffId}' " +
                $"for {duration:F1}s (magnitude: {magnitude:F1})");
        }
    }
}
