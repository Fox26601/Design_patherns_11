using System.Collections;
using Inventory.Events;
using Inventory.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Inventory.UI
{
    /// <summary>
    /// Main inventory UI controller. Observes inventory changes and handles user interaction.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class InventoryUIController : MonoBehaviour
    {
        [SerializeField] private Runtime.Inventory inventory;
        [SerializeField] private InventoryChangedEvent changedEvent;
        [SerializeField] private InventoryUIConfig config;
        [SerializeField] private GameObject player;
        [SerializeField] private CanvasGroup overlayCanvasGroup;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private InventorySlotGridView slotGrid;
        [SerializeField] private InventoryItemDetailView itemDetail;
        [SerializeField] private InventoryTooltipView tooltip;
        [SerializeField] private PlayerStatusHUDView statusHud;
        [SerializeField] private Text statusMessageText;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button useButton;

        private int selectedSlotIndex = -1;
        private bool isOpen;

        private void Awake()
        {
            var canvas = GetComponent<Canvas>() ?? GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                InventoryUITextBootstrap.Apply(canvas.transform);
            }

            if (player == null)
            {
                player = GameObject.Find("InventoryPlayer");
            }

            if (inventory == null && player != null)
            {
                inventory = player.GetComponent<Runtime.Inventory>();
            }

            if (statusHud != null && player != null && config != null)
            {
                var hint = $"Press {config.ToggleKey} or {config.AlternateToggleKey} to open inventory";
                statusHud.Initialize(player, hint);
            }

            if (itemDetail != null)
            {
                itemDetail.ShowEmpty();
            }

            if (useButton == null && itemDetail != null)
            {
                useButton = itemDetail.UseButton;
            }

            if (useButton != null)
            {
                useButton.onClick.AddListener(HandleUseClicked);
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(ClosePanel);
            }

            SetPanelOpen(false);
        }

        private void Start()
        {
            ValidateReferences();
            EnsureSlotsBuilt();
            StartCoroutine(RefreshAfterInventoryBootstrap());
        }

        private IEnumerator RefreshAfterInventoryBootstrap()
        {
            yield return null;
            yield return null;
            EnsureSlotsBuilt();
            RefreshAll();
        }

        private void ValidateReferences()
        {
            if (inventory == null)
            {
                Debug.LogError("InventoryUIController: inventory reference is missing.");
            }

            if (config == null)
            {
                Debug.LogError("InventoryUIController: config reference is missing.");
            }

            if (slotGrid == null)
            {
                Debug.LogError("InventoryUIController: slotGrid reference is missing.");
            }
        }

        private void EnsureSlotsBuilt()
        {
            if (config == null || slotGrid == null)
            {
                return;
            }

            if (slotGrid.Slots.Count > 0)
            {
                return;
            }

            UnsubscribeSlots();
            slotGrid.Build(config);
            SubscribeSlots();
        }

        private void OnEnable()
        {
            if (changedEvent != null)
            {
                changedEvent.Register(HandleInventoryChanged);
            }
        }

        private void OnDisable()
        {
            if (changedEvent != null)
            {
                changedEvent.Unregister(HandleInventoryChanged);
            }

            UnsubscribeSlots();
        }

        private void Update()
        {
            if (config == null)
            {
                return;
            }

            if (Input.GetKeyDown(config.ToggleKey) || Input.GetKeyDown(config.AlternateToggleKey))
            {
                TogglePanel();
            }

            if (isOpen)
            {
                slotGrid?.RefreshCooldowns(config);
                itemDetail?.RefreshCooldownState();
            }

            statusHud?.Refresh();
        }

        public void TogglePanel()
        {
            SetPanelOpen(!isOpen);
        }

        public void ClosePanel()
        {
            SetPanelOpen(false);
        }

        private void SetPanelOpen(bool open)
        {
            isOpen = open;

            if (overlayCanvasGroup != null)
            {
                overlayCanvasGroup.alpha = open ? 1f : 0f;
                overlayCanvasGroup.blocksRaycasts = open;
                overlayCanvasGroup.interactable = open;
            }

            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.alpha = open ? 1f : 0f;
                panelCanvasGroup.blocksRaycasts = open;
                panelCanvasGroup.interactable = open;
            }

            if (!open)
            {
                tooltip?.Hide();
                return;
            }

            EnsureSlotsBuilt();
            SubscribeSlots();
            RefreshAll();
        }

        private void HandleInventoryChanged(InventoryChangedEvent.InventoryChangedPayload payload)
        {
            if (payload.Source != inventory)
            {
                return;
            }

            RefreshAll();

            if (payload.ChangeType == InventoryChangeType.Used && payload.Item?.Definition != null)
            {
                SetStatusMessage($"Used {payload.Item.Definition.DisplayName}.");
            }
        }

        private void RefreshAll()
        {
            if (inventory == null || config == null || slotGrid == null)
            {
                return;
            }

            ClampSelection();
            slotGrid.Refresh(inventory.Items, config, selectedSlotIndex);
            RefreshDetailPanel();
            statusHud?.Refresh();
        }

        private void RefreshDetailPanel()
        {
            if (itemDetail == null || inventory == null)
            {
                return;
            }

            var item = GetSelectedItem();
            if (item == null)
            {
                itemDetail.ShowEmpty();
                return;
            }

            itemDetail.Show(item, config);
        }

        private void HandleUseClicked()
        {
            var item = GetSelectedItem();
            if (item == null || inventory == null || player == null)
            {
                SetStatusMessage("Select an item to use.");
                return;
            }

            if (item.IsOnCooldown(Time.time))
            {
                SetStatusMessage($"{item.Definition.DisplayName} is on cooldown.");
                return;
            }

            var used = inventory.Use(item, player);
            if (!used)
            {
                SetStatusMessage($"Could not use {item.Definition.DisplayName}.");
                return;
            }

            selectedSlotIndex = Mathf.Clamp(selectedSlotIndex, 0, Mathf.Max(0, inventory.Items.Count - 1));
            if (inventory.Items.Count == 0)
            {
                selectedSlotIndex = -1;
            }

            RefreshAll();
        }

        private void HandleSlotClicked(int slotIndex)
        {
            if (inventory == null || slotIndex < 0 || slotIndex >= inventory.Items.Count)
            {
                selectedSlotIndex = -1;
            }
            else
            {
                selectedSlotIndex = slotIndex;
            }

            RefreshAll();
        }

        private void HandleSlotHoverEntered(int slotIndex, InventoryItem item)
        {
            if (!isOpen || tooltip == null)
            {
                return;
            }

            tooltip.Show(item, Input.mousePosition);
        }

        private void HandleSlotHoverExited()
        {
            tooltip?.Hide();
        }

        private InventoryItem GetSelectedItem()
        {
            if (inventory == null || selectedSlotIndex < 0 || selectedSlotIndex >= inventory.Items.Count)
            {
                return null;
            }

            return inventory.Items[selectedSlotIndex];
        }

        private void ClampSelection()
        {
            if (inventory.Items.Count == 0)
            {
                selectedSlotIndex = -1;
                return;
            }

            if (selectedSlotIndex >= inventory.Items.Count)
            {
                selectedSlotIndex = inventory.Items.Count - 1;
            }
        }

        private void SetStatusMessage(string message)
        {
            if (statusMessageText != null)
            {
                statusMessageText.text = message;
            }
        }

        private void SubscribeSlots()
        {
            if (slotGrid == null)
            {
                return;
            }

            UnsubscribeSlots();

            for (var i = 0; i < slotGrid.Slots.Count; i++)
            {
                var slot = slotGrid.Slots[i];
                slot.SlotClicked += HandleSlotClicked;
                slot.SlotHoverEntered += HandleSlotHoverEntered;
                slot.SlotHoverExited += HandleSlotHoverExited;
            }
        }

        private void UnsubscribeSlots()
        {
            if (slotGrid == null)
            {
                return;
            }

            for (var i = 0; i < slotGrid.Slots.Count; i++)
            {
                var slot = slotGrid.Slots[i];
                slot.SlotClicked -= HandleSlotClicked;
                slot.SlotHoverEntered -= HandleSlotHoverEntered;
                slot.SlotHoverExited -= HandleSlotHoverExited;
            }
        }
    }
}
