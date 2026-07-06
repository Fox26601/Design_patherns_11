using Inventory.Core;
using UnityEngine;

namespace Inventory.Behaviors
{
    /// <summary>
    /// Applies a timed buff on the user via BuffComponent.
    /// </summary>
    [CreateAssetMenu(fileName = "BuffUseBehavior", menuName = "Inventory/Behaviors/Buff Use")]
    public class BuffUseBehavior : ItemUseBehavior
    {
        [SerializeField] private string buffId = "speed_boost";
        [SerializeField] private float duration = 10f;
        [SerializeField] private float magnitude = 1.5f;

        public string BuffId => buffId;
        public float Duration => duration;
        public float Magnitude => magnitude;

        public override bool Use(in ItemUseContext context)
        {
            if (context.User == null)
            {
                return false;
            }

            if (!context.User.TryGetComponent(out Example.BuffComponent buffs))
            {
                Debug.LogWarning($"BuffUseBehavior: no BuffComponent on {context.User.name}.");
                return false;
            }

            buffs.ApplyBuff(buffId, duration, magnitude);
            return true;
        }
    }
}
