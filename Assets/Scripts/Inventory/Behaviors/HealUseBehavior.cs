using Inventory.Core;
using UnityEngine;

namespace Inventory.Behaviors
{
    /// <summary>
    /// Restores health on the target via HealthComponent.
    /// </summary>
    [CreateAssetMenu(fileName = "HealUseBehavior", menuName = "Inventory/Behaviors/Heal Use")]
    public class HealUseBehavior : ItemUseBehavior
    {
        [SerializeField] private float healAmount = 25f;

        public float HealAmount => healAmount;

        public override bool Use(in ItemUseContext context)
        {
            var target = context.Target != null ? context.Target : context.User;
            if (target == null)
            {
                return false;
            }

            if (!target.TryGetComponent(out Example.HealthComponent health))
            {
                Debug.LogWarning($"HealUseBehavior: no HealthComponent on {target.name}.");
                return false;
            }

            health.Heal(healAmount);
            return true;
        }
    }
}
