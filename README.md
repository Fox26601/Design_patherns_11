# Inventory ScriptableObject System

Unity C# inventory with **Observer** (ScriptableObject events), **Strategy** (item use behaviors), and a full **uGUI** interface.

## Architecture

```mermaid
classDiagram
    class ItemDefinition {
        +string Id
        +string Description
        +int MaxStack
        +float Cooldown
        +ItemUseBehavior UseBehavior
    }
    class InventoryItem {
        +ItemDefinition Definition
        +int Quantity
        +float LastUsedTime
    }
    class Inventory {
        +Add(def, qty)
        +Remove(def, qty)
        +Use(item, user)
    }
    class InventoryChangedEvent {
        <<SO event channel>>
        +Raise(payload)
    }
    class InventoryUIController {
        +TogglePanel()
        +RefreshAll()
    }
    class InventorySlotView
    class InventoryItemDetailView
    class PlayerStatusHUDView

    Inventory --> InventoryChangedEvent : raises
    InventoryUIController --> InventoryChangedEvent : observes
    InventoryUIController --> Inventory : reads/writes
    InventoryUIController --> InventorySlotView : manages
    InventoryUIController --> InventoryItemDetailView : selection
```

## Quick start

1. Open `Assets/Scenes/InventoryDemo.unity`
2. Press **Play**
3. Press **Tab** or **I** to open inventory
4. Click a slot → inspect item → press **Use Item**
5. Watch HP / Ammo HUD update in the top-left corner

To rebuild scene + UI: **Inventory → Setup Demo Scene With UI**

## UI features

| Component | Responsibility |
|-----------|----------------|
| `InventoryUIController` | Toggle panel, observe events, selection, use item |
| `InventorySlotGridView` | Grid of slots (configurable count) |
| `InventorySlotView` | Icon, stack count, cooldown overlay, click/hover |
| `InventoryItemDetailView` | Name, description, stats, Use button |
| `InventoryTooltipView` | Hover tooltip |
| `PlayerStatusHUDView` | HP bar + ammo counter |
| `InventoryUIConfig` | Slot count, colors, toggle keys (ScriptableObject) |

## Key rule

**Cooldown config** is on `ItemDefinition`. **Runtime cooldown** (`LastUsedTime`) is on `InventoryItem` — never on the ScriptableObject.

## File layout

- `Assets/Scripts/Inventory/UI/` — all UI scripts
- `Assets/Scripts/Inventory/Editor/InventoryUIBuilder.cs` — programmatic UI setup
- `Assets/Prefabs/UI/InventorySlot.prefab` — slot widget prefab
- `Assets/Data/Inventory/UI/InventoryUIConfig.asset` — UI tuning
- `Assets/Data/Inventory/Icons/` — generated item icons

## Input Manager notice

Unity may warn that the legacy **Input Manager** is deprecated. The UI uses `Input.GetKeyDown` (Tab / I) via the built-in Input Manager. This is intentional for a zero-dependency demo and does not block Play mode.
