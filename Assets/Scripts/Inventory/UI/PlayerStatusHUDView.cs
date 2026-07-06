using Inventory.Example;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Lightweight HUD for player stats affected by inventory items.
    /// </summary>
    public class PlayerStatusHUDView : MonoBehaviour
    {
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Text healthLabel;
        [SerializeField] private Text ammoLabel;
        [SerializeField] private Text hintLabel;

        private HealthComponent health;
        private AmmoComponent ammo;

        public void Initialize(GameObject player, string inventoryToggleHint)
        {
            health = player.GetComponent<HealthComponent>();
            ammo = player.GetComponent<AmmoComponent>();

            if (hintLabel != null)
            {
                hintLabel.text = inventoryToggleHint;
            }

            Refresh();
        }

        public void Refresh()
        {
            if (health != null)
            {
                healthSlider.minValue = 0f;
                healthSlider.maxValue = health.MaxHealth;
                healthSlider.value = health.CurrentHealth;
                healthLabel.text = $"HP {health.CurrentHealth:F0}/{health.MaxHealth:F0}";
            }

            if (ammo != null && ammoLabel != null)
            {
                ammoLabel.text = $"Ammo {ammo.CurrentAmmo}/{ammo.MaxAmmo}";
            }
        }
    }
}
