# Architecture Guide

This document provides a deep dive into Banjhakri's technical architecture for developers.

---

## Core Principles

1. **Singletons for Core Managers**: GameManager, SaveManager are singletons
2. **Event-Driven Communication**: Use EventBus for decoupled systems
3. **ScriptableObjects for Data**: All game data lives in ScriptableObjects
4. **Separation of Concerns**: Clear division between systems

---

## Core Systems Deep Dive

### GameManager (Singleton)

**File**: `Assets/Scripts/Core/GameManager.cs`

**Responsibilities**:
- Central point of access for game state
- Resource modification (Spirit Power, Faith)
- Save/Load coordination
- Progression tracking

**Access Pattern**:
```csharp
GameManager.Instance.ModifySpiritPower(10f);
GameManager.Instance.State.faith;
```

**Never**:
- Add UI logic to GameManager
- Make it depend on scene-specific objects
- Forget that it persists between scenes

---

### EventBus

**File**: `Assets/Scripts/Core/EventBus.cs`

The EventBus is a type-safe publish/subscribe system.

**Defining an Event**:
```csharp
public struct PlayerMovedEvent
{
    public Vector3 position;
}
```

**Subscribing**:
```csharp
private void OnEnable()
{
    EventBus.Subscribe<PlayerMovedEvent>(OnPlayerMoved);
}

private void OnDisable()
{
    EventBus.Unsubscribe<PlayerMovedEvent>(OnPlayerMoved);
}

private void OnPlayerMoved(PlayerMovedEvent evt)
{
    // Handle event
}
```

**Publishing**:
```csharp
EventBus.Publish(new PlayerMovedEvent { position = transform.position });
```

**Best Practices**:
- Use `structs` for event data (immutable, value type)
- Always unsubscribe in `OnDisable()`
- Keep event handling simple - defer complex work
- Prefer EventBus over direct references for cross-system communication

---

### GameState

**File**: `Assets/Scripts/Core/GameState.cs` (implied)

All persistent game data lives here.

**What to put in GameState**:
- Resources (Spirit Power, Faith)
- Discovered spells and fragments
- Village stage
- Days passed, time of day
- Seen villagers

**What NOT to put in GameState**:
- Transient UI state
- Scene-specific object references
- Temporary gameplay values

---

### SaveManager

**File**: `Assets/Scripts/Core/SaveManager.cs`

Handles serialization to/from disk.

**Note**: SaveManager is instantiated by GameManager - always access via `GameManager.Instance.SaveManager`.

---

## Directory Structure Rationale

### Why ScriptableObjects?

- **Designer-friendly**: Editable in Inspector without code changes
- **Data-driven**: Balance game without recompiling
- **Source-control friendly**: Mergeable YAML files
- **Reusable**: Same data can be referenced by multiple systems

### Why the EventBus?

- **Decoupling**: Systems don't need to know about each other
- **Flexibility**: Add/remove subscribers without changing publishers
- **Testability**: Systems can be tested in isolation

---

## Scene Flow

```
[Preload Scene] → [Main Menu] → [Game Scene]
     ↓
GameManager (DontDestroyOnLoad)
EventBus (static)
SaveManager (in GameManager)
```

---

## Adding a New System

1. **Create the script** in appropriate folder under `Scripts/`
2. **Use EventBus** for communication if it needs to talk to other systems
3. **Access GameManager** only when necessary (prefer events)
4. **Create ScriptableObjects** for data if needed
5. **Add to the architecture diagram** in `system_visualization.ipynb`

---

## Performance Considerations

- EventBus uses `Dictionary<Type, Delegate>` - O(1) publish/subscribe
- GameManager is a singleton - no `FindObjectOfType` calls
- Keep Update() methods lean - use coroutines or events where possible

---

For questions about architecture, ask the lead developer!
