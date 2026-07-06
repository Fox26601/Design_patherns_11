using UnityEngine;

namespace Inventory.Example
{
    /// <summary>
    /// Minimal ammo holder for AmmoRefillUseBehavior demo.
    /// </summary>
    public class AmmoComponent : MonoBehaviour
    {
        [SerializeField] private int maxAmmo = 120;
        [SerializeField] private int currentAmmo = 30;

        public int MaxAmmo => maxAmmo;
        public int CurrentAmmo => currentAmmo;

        public void AddAmmo(int amount)
        {
            currentAmmo = Mathf.Min(maxAmmo, currentAmmo + amount);
            Debug.Log($"[Ammo] {name} ammo: {currentAmmo}/{maxAmmo}");
        }
    }
}
