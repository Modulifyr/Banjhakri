# Banjhakri - Architecture

This document provides a deep dive into Banjhakri's technical architecture for developers.

***

## Table of Contents

- [Overview](#overview)
- [System Context Diagram](#system-context-diagram)
- [Architecture Layers](#architecture-layers)
- [Core Systems](#core-systems)
- [Component Architecture](#component-architecture)
- [Data Flow Diagrams](#data-flow-diagrams)
- [Event System](#event-system)
- [File Structure](#file-structure)
- [Adding New Systems](#adding-new-systems)
- [Performance Considerations](#performance-considerations)

***

## Overview

Banjhakri is a spiritual village-building game set in a mystical Himalayan world. The architecture follows these core principles:

1. **Singletons for Core Managers**: GameManager, DialogueManager are singletons
2. **Event-Driven Communication**: Use EventBus for decoupled systems
3. **ScriptableObjects for Data**: All game data lives in ScriptableObjects
4. **Separation of Concerns**: Clear division between systems
5. **DontDestroyOnLoad for Persistence**: Core systems persist between scenes

***

## System Context Diagram

```mermaid
C4Context
    Person(player, "Player", "A player interacting with the game")
    System(bhjGame, "Banjhakri Game", "The main Unity game application")
    System_Ext(steam, "Steam", "Steam platform for achievements and cloud saves")
    System_Ext(disk, "Local Storage", "PlayerPrefs for save data")

    Rel(player, bhjGame, "Plays using keyboard/mouse")
    Rel(bhjGame, steam, "Uses for achievements, cloud saves")
    Rel(bhjGame, disk, "Saves/loads game state")
```

***

## Architecture Layers

```mermaid
graph TB
    subgraph "Presentation Layer"
        UI[UI Components]
        Camera[Isometric Camera]
        Rendering[2D Rendering/URP]
    end

    subgraph "Game Logic Layer"
        Player[Player Controller]
        Dialogue[Dialogue Manager]
        Village[Village Manager]
        Spirit[Spirit System]
        SpellForge[Spell Forge Manager]
    end

    subgraph "Core Layer"
        GameManager[Game Manager]
        EventBus[Event Bus]
        TimeManager[Time Manager]
        SaveManager[Save Manager]
        GameState[Game State]
    end

    subgraph "Data Layer"
        ScriptableObjects[ScriptableObjects]
        Resources[Resources Folder]
        PlayerPrefs[(PlayerPrefs)]
    end

    UI --> GameLogicLayer
    Camera --> GameLogicLayer
    Player --> CoreLayer
    Dialogue --> CoreLayer
    Village --> CoreLayer
    Spirit --> CoreLayer
    SpellForge --> CoreLayer
    GameManager --> DataLayer
    SaveManager --> DataLayer
```

***

## Core Systems

### GameManager (Singleton)

**File**: `Assets/Scripts/Core/GameManager.cs`

**Responsibilities**:

- Central point of access for game state
- Resource modification (Spirit Power, Faith)
- Save/Load coordination
- Progression tracking
- Village stage management
- Spell and spirit fragment discovery

**Access Pattern**:

```csharp
GameManager.Instance.ModifySpiritPower(10f);
GameManager.Instance.State.faith;
```

**Never**:

- Add UI logic to GameManager
- Make it depend on scene-specific objects
- Forget that it persists between scenes

**Events Published**:

- `OnGameStarted`
- `OnGameSaved`
- `OnResourcesChanged`
- `OnVillageStageChanged`
- `OnSpellDiscovered`
- `OnSpiritFragmentLearned`

***

### EventBus

**File**: `Assets/Scripts/Core/EventBus.cs`

The EventBus is a type-safe publish/subscribe system.

**Architecture**:

```mermaid
classDiagram
    class EventBus {
        -Dictionary~Type, Delegate~ _events
        +Subscribe~T~(Action~T~ handler)
        +Unsubscribe~T~(Action~T~ handler)
        +Publish~T~(T eventData)
    }
    class EventBusExtensions {
        +Subscribe~T~(this MonoBehaviour mb, Action~T~ handler)
    }
    class Unsubscriber~T~ {
        -Action~T~ _handler
        +Dispose()
    }
```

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
    EventBus.Subscribe&lt;PlayerMovedEvent&gt;(OnPlayerMoved);
}

private void OnDisable()
{
    EventBus.Unsubscribe&lt;PlayerMovedEvent&gt;(OnPlayerMoved);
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

***

### GameState

**File**: `Assets/Scripts/Core/GameState.cs`

All persistent game data lives here.

```mermaid
classDiagram
    class GameState {
        +float spiritPower
        +float faith
        +float maxSpiritPower
        +int villageStage
        +int villagePopulation
        +List~string~ knownSpiritFragments
        +List~string~ discoveredSpells
        +List~string~ knownRecipes
        +bool spiritSightUnlocked
        +bool forgeUnlocked
        +string currentScene
        +int currentAct
        +List~string~ seenVillagers
        +List~string~ pausedFaithVillagers
        +string skepticVillagerId
        +bool skepticInvestigating
        +int daysPassed
        +float timeOfDay
        +Reset()
    }
```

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

***

### SaveManager

**File**: `Assets/Scripts/Core/SaveManager.cs`

Handles serialization to/from disk using PlayerPrefs.

**Note**: SaveManager is instantiated by GameManager - always access via `GameManager.Instance.SaveManager`.

```mermaid
sequenceDiagram
    participant GM as GameManager
    participant SM as SaveManager
    participant PP as PlayerPrefs
    participant GS as GameState

    GM->>SM: Save(state)
    SM->>GS: JsonUtility.ToJson()
    SM->>PP: SetString(SAVE_KEY, json)
    SM->>PP: Save()
    GM->>GM: OnGameSaved?.Invoke()

    Note over GM,PP: Loading
    GM->>SM: TryLoad(out state)
    SM->>PP: GetString(SAVE_KEY)
    alt Save exists
        SM->>GS: JsonUtility.FromJson()
        SM-->>GM: return true
    else No save
        SM-->>GM: return false
    end
```

***

### TimeManager

**File**: `Assets/Scripts/Core/TimeManager.cs`

Manages day/night cycle and lighting.

**Features**:

- Day/night cycle with configurable speed
- Dynamic lighting based on time
- Spirit Sight toggles day/night cycle
- Sun position calculation

```mermaid
graph LR
    Update[Update Loop]
    Advance[Advance Time]
    CheckDay{>= 24h?}
    IncrementDays[Increment Days]
    UpdateLighting[Update Lighting]

    Update --> Advance
    Advance --> CheckDay
    CheckDay -->|Yes| IncrementDays
    CheckDay -->|No| UpdateLighting
    IncrementDays --> UpdateLighting
```

***

## Game Logic Systems

### DialogueManager (Singleton)

**File**: `Assets/Scripts/Dialogue/DialogueManager.cs`

Handles dialogue flow, choices, and consequences.

```mermaid
sequenceDiagram
    participant Player as Player
    participant DM as DialogueManager
    participant DUI as DialogueUI
    participant GM as GameManager
    participant EB as EventBus

    Player->>DM: StartDialogue(dialogueData)
    DM->>EB: Publish(DialogueEvent)
    DM->>DM: OnDialogueStarted?.Invoke()
    DM->>DUI: OnEntryStarted(entry)
    DUI->>DUI: Display text

    Note over Player,DUI: When choices available
    DM->>DUI: OnChoicesShown?.Invoke()
    DUI->>Player: Show choices
    Player->>DM: SelectChoice(index)
    DM->>GM: Apply consequences
    DM->>DUI: OnChoiceSelected(choice)
    DM->>DM: Advance to next entry

    Note over Player,DUI: Ending
    DM->>EB: Publish(DialogueEndedEvent)
    DM->>DM: OnDialogueEnded?.Invoke()
```

***

### VillageManager

**File**: `Assets/Scripts/World/VillageSystem/VillageManager.cs`

Manages village progression, villagers, and worship.

**Features**:

- 4 village stages with target populations
- Villager spawning and management
- Worship state tracking
- Visual updates based on stage
- Prayer flags, shrine, campfire scaling

```mermaid
stateDiagram-v2
    [*] --> Stage0
    Stage0 --> Stage1: Population >= 3
    Stage1 --> Stage2: Population >= 10
    Stage2 --> Stage3: Population >= 20
    Stage3 --> [*]: Population >= 30

    Stage0: Camp
    Stage1: Small Village
    Stage2: Growing Village
    Stage3: Thriving Village
```

***

### SpellForgeManager

**File**: `Assets/Scripts/World/SpellForge/SpellForgeManager.cs`

Manages spell forging, recipes, and discovery.

```mermaid
graph TB
    Start[TryForge]
    CheckCost{Spirit Power >= Cost?}
    CheckRecipes{Matches Recipe?}
    RollRecipe[Roll for Success]
    FullSuccess[Full Success - Add Spell]
    PartialSuccess[Partial Success]
    Failure[Failure - Return Power]
    Procedural{Procedural Rule?}
    ProceduralSuccess[Procedural Spell]
    NoMatch[No Match]

    Start --> CheckCost
    CheckCost -->|No| NoMatch
    CheckCost -->|Yes| CheckRecipes
    CheckRecipes -->|Yes| RollRecipe
    RollRecipe -->|>= 0.7| FullSuccess
    RollRecipe -->|>= 0.3 &lt; 0.7| PartialSuccess
    RollRecipe -->|&lt; 0.3| Failure
    CheckRecipes -->|No| Procedural
    Procedural -->|Yes| ProceduralSuccess
    Procedural -->|No| NoMatch
```

***

### SpiritController

**File**: `Assets/Scripts/World/SpiritSystem/SpiritController.cs`

Manages spirit interactions, encounters, and quests.

**Spirit Types**:

- **Friendly**: Give fragments and power
- **Trainer**: Teach spells
- **Quest**: Give quests with rewards
- **Corrupted**: Combat encounters

```mermaid
stateDiagram-v2
    [*] --> Approach
    Approach --> Interact
    Interact --> Friendly: Friendly/Trainer
    Interact --> Quest: Quest
    Interact --> Combat: Corrupted

    Friendly --> GiveReward: Give fragments/power
    Quest --> CheckRequirements{Quest Complete?}
    CheckRequirements -->|Yes| GiveQuestReward
    CheckRequirements -->|No| Wait
    Combat --> SpendPower: Spend Spirit Power
    SpendPower --> DefeatSpirit: Defeat Spirit
    DefeatSpirit --> GetFragment: Get Fragment
```

***

### PlayerController

**File**: `Assets/Scripts/Player/PlayerController.cs`

Handles player movement, input, and Spirit Sight.

**Features**:

- Isometric movement
- Sprinting
- Spirit Sight toggle
- Input handling via Unity Input System

```mermaid
graph LR
    Input[Input System]
    Move[OnMove]
    Interact[HandleInteract]
    SpiritSight[OnSpiritSight]
    FastMove[OnFastMove]

    Input --> Move
    Input --> Interact
    Input --> SpiritSight
    Input --> FastMove

    Move --> Rigidbody[Rigidbody2D]
    SpiritSight --> Toggle[ToggleSpiritSight]
    Toggle --> EventBus[Publish SpiritSightToggled]
```

***

## Component Architecture

```mermaid
graph TB
    subgraph "Core Managers (DontDestroyOnLoad)"
        GM[GameManager]
        DM[DialogueManager]
        EB[EventBus]
        SM[SaveManager]
        GS[GameState]
    end

    subgraph "Scene Managers"
        VM[VillageManager]
        SFM[SpellForgeManager]
        TM[TimeManager]
        CC[SceneController]
        ICC[IsometricCameraController]
    end

    subgraph "Game Objects"
        PC[PlayerController]
        SC[SpiritController]
        VC[VillagerController]
        IS[InteractionSystem]
    end

    subgraph "UI Components"
        DUI[DialogueUI]
        SFUI[SpellForgeUI]
        GHUD[GameHUD]
    end

    GM --> SM
    GM --> GS
    GM --> EB
    DM --> EB
    VM --> EB
    VM --> GM
    SFM --> GM
    SFM --> EB
    TM --> EB
    PC --> EB
    SC --> EB
    SC --> GM
    VC --> EB
    DUI --> DM
    SFUI --> SFM
    GHUD --> GM
```

***

## Event System

### All Events Defined

| Event Name                  | File                | Purpose                  |
| --------------------------- | ------------------- | ------------------------ |
| `DialogueEvent`             | DialogueManager.cs  | Dialogue started         |
| `DialogueEndedEvent`        | DialogueManager.cs  | Dialogue ended           |
| `VillageStageAdvancedEvent` | VillageManager.cs   | Village stage changed    |
| `SkepticInvestigatingEvent` | VillageManager.cs   | Skeptic is investigating |
| `SpiritSightToggled`        | PlayerController.cs | Spirit Sight toggled     |
| `SpiritDefeatedEvent`       | SpiritController.cs | Spirit defeated          |
| `QuestCompletedEvent`       | SpiritController.cs | Quest completed          |
| `VillagerSeenEvent`         | (implied)           | Villager was seen        |
| `VillagerFaithResumedEvent` | (implied)           | Villager faith resumed   |

***

## Data Flow Diagrams

### Saving the Game

```mermaid
sequenceDiagram
    participant UI as UI (e.g., Save Button)
    participant GM as GameManager
    participant SM as SaveManager
    participant GS as GameState
    participant PP as PlayerPrefs

    UI->>GM: SaveGame()
    GM->>SM: Save(State)
    SM->>GS: JsonUtility.ToJson(GS)
    SM->>PP: SetString(SAVE_KEY, json)
    SM->>PP: PlayerPrefs.Save()
    GM->>GM: OnGameSaved?.Invoke()
```

### Starting a Dialogue

```mermaid
sequenceDiagram
    participant IS as InteractionSystem
    participant DM as DialogueManager
    participant DUI as DialogueUI
    participant EB as EventBus
    participant GM as GameManager

    IS->>DM: StartDialogue(dialogueData)
    DM->>EB: Publish(DialogueEvent)
    DM->>DM: OnDialogueStarted?.Invoke()
    DM->>DUI: OnEntryStarted(entry)
    DUI->>DUI: Show dialogue
```

***

## Directory Structure Rationale

```
Banjhakri/
├── Assets/
│   ├── Art/                    # All art assets
│   │   ├── Sprites/           # 2D sprites (Characters, UI, World)
│   │   └── Animation/         # Animations and animators
│   ├── Audio/                  # Audio assets
│   │   ├── Music/             # Background music
│   │   └── SFX/               # Sound effects
│   ├── Prefabs/                # Prefab objects
│   ├── Scenes/                 # Unity scenes
│   ├── ScriptableObjects/      # Data assets
│   │   ├── Dialogues/         # Dialogue data
│   │   ├── Spells/            # Spell definitions
│   │   ├── Spirits/           # Spirit definitions
│   │   ├── Village/           # Villager data
│   │   └── World/             # Game configuration
│   ├── Scripts/                # C# scripts
│   │   ├── Core/              # Core game systems
│   │   ├── Player/            # Player mechanics
│   │   ├── Dialogue/          # Dialogue system
│   │   ├── UI/                # UI components
│   │   ├── World/             # World systems (Spells, Spirits, Village)
│   │   └── Scenes/            # Scene management
│   └── Settings/               # Project settings
├── docs/                       # Documentation
│   ├── ARCHITECTURE.md        # This file
│   ├── FAQ.md
│   ├── STYLE_GUIDE.md
│   └── CONTENT_CREATION.md
└── README.md
```

### Why ScriptableObjects?

- **Designer-friendly**: Editable in Inspector without code changes
- **Data-driven**: Balance game without recompiling
- **Source-control friendly**: Mergeable YAML files
- **Reusable**: Same data can be referenced by multiple systems

### Why the EventBus?

- **Decoupling**: Systems don't need to know about each other
- **Flexibility**: Add/remove subscribers without changing publishers
- **Testability**: Systems can be tested in isolation

***

## Scene Flow

```mermaid
graph TB
    Preload[Preload Scene]
    MainMenu[Main Menu]
    Game[Game Scene]

    Preload -->|Instantiate| GM[GameManager]
    Preload -->|Instantiate| DM[DialogueManager]
    Preload --> MainMenu

    MainMenu -->|New Game| Game
    MainMenu -->|Load Game| Game

    GM -.->|DontDestroyOnLoad| Game
    DM -.->|DontDestroyOnLoad| Game

    style GM fill:#2196F3,color:#fff
    style DM fill:#2196F3,color:#fff
```

***

## Adding a New System

1. **Create the script** in appropriate folder under `Scripts/`
2. **Use EventBus** for communication if it needs to talk to other systems
3. **Access GameManager** only when necessary (prefer events)
4. **Create ScriptableObjects** for data if needed
5. **Add to the architecture diagrams** in this file

***

## Performance Considerations

- EventBus uses `Dictionary&lt;Type, Delegate&gt;` - O(1) publish/subscribe
- GameManager is a singleton - no `FindObjectOfType` calls
- Keep Update() methods lean - use coroutines or events where possible
- Use object pooling for frequently spawned objects (villagers, effects)
- Batch UI updates to minimize canvas rebuilds

***

For questions about architecture, ask the lead developer! 🏔️✨