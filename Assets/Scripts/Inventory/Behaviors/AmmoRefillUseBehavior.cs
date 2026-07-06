using Inventory.Core;
using UnityEngine;

namespace Inventory.Behaviors
{
    /// <summary>
    /// Refills ammo on the user via AmmoComponent.
    /// </summary>
    [CreateAssetMenu(fileName = "AmmoRefillUseBehavior", menuName = "Inventory/Behaviors/Ammo Refill Use")]
    public class AmmoRefillUseBehavior : ItemUseBehavior
    {
        [SerializeField] private int ammoAmount = 30;

        public int AmmoAmount => ammoAmount;

        public override bool Use(in ItemUseContext context)
        {
            if (context.User == null)
            {
                return false;
            }

            if (!context.User.TryGetComponent(out Example.AmmoComponent ammo))
            {
                Debug.LogWarning($"AmmoRefillUseBehavior: no AmmoComponent on {context.User.name}.");
                return false;
            }

            ammo.AddAmmo(ammoAmount);
            return true;
        }
    }
}
