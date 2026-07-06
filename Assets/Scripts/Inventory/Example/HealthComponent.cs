using UnityEngine;

namespace Inventory.Example
{
    /// <summary>
    /// Minimal health holder for HealUseBehavior demo.
    /// </summary>
    public class HealthComponent : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth = 100f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;

        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            Debug.Log($"[Health] {name} healed to {currentHealth}/{maxHealth}");
        }

        public void Damage(float amount)
        {
            currentHealth = Mathf.Max(0f, currentHealth - amount);
            Debug.Log($"[Health] {name} damaged to {currentHealth}/{maxHealth}");
        }
    }
}
