# Banjhakri

A spiritual village-building game set in a mystical Himalayan world.

## Table of Contents

- [About the Game](#about-the-game)
- [Team Roles](#team-roles)
- [Project Structure](#project-structure)
- [Core Systems](#core-systems)
- [Getting Started](#getting-started)
- [Development Workflow](#development-workflow)
- [Content Creation](#content-creation)
- [Git Guidelines](#git-guidelines)

---

## About the Game

Banjhakri is a game where players take on the role of a spiritual guide who helps a village grow by forging spells, befriending spirits, and building faith among the villagers.

### Key Features:
- **Spirit System**: Discover and befriend mystical spirits
- **Spell Forge**: Create powerful spells using spirit fragments
- **Village Building**: Help the village grow through 4 stages
- **Faith Mechanic**: Build and maintain the villagers' faith
- **Steam Integration**: Achievements and cloud saves

---

## Team Roles

### 🎮 **Developers**
- Implement game systems and mechanics
- Write clean, maintainable code
- Test and debug gameplay
- Optimize performance

### 🎨 **Designers**
- Create game balance and mechanics
- Design levels and gameplay flow
- Balance resources and progression
- Create ScriptableObject data assets

### ✍️ **Story Writers**
- Craft character dialogues and narratives
- Develop world lore and backstory
- Write quest descriptions and story beats
- Create villager personalities

---

## Project Structure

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
│   │   ├── Player/            # Player prefabs
│   │   ├── Spells/            # Spell prefabs
│   │   ├── Spirits/           # Spirit prefabs
│   │   └── Village/           # Village and villager prefabs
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
│   │   ├── Scenes/            # Scene management
│   │   └── Steamworks.NET/    # Steam integration
│   └── Settings/               # Project settings
├── .gitignore
├── .gitattributes
└── README.md
```

---

## Core Systems

### 1. Game Manager (`GameManager.cs`)
The central singleton that manages:
- Game state and progression
- Save/load functionality
- Resource management (Spirit Power, Faith)
- Village stage progression
- Spell and spirit fragment discovery

**Key Events:**
- `OnGameStarted` - Game begins
- `OnGameSaved` - Game saved
- `OnResourcesChanged` - Spirit Power or Faith changed
- `OnVillageStageChanged` - Village advanced to next stage
- `OnSpellDiscovered` - New spell unlocked
- `OnSpiritFragmentLearned` - New spirit fragment learned

### 2. Event Bus (`EventBus.cs`)
A decoupled event system for communication between systems:
- Subscribe to events
- Unsubscribe from events
- Publish events with data

**Usage Example:**
```csharp
// Subscribe
EventBus.Subscribe<MyEvent>(HandleMyEvent);

// Publish
EventBus.Publish(new MyEvent { Data = value });

// Unsubscribe
EventBus.Unsubscribe<MyEvent>(HandleMyEvent);
```

### 3. Save System (`SaveManager.cs`)
Handles persisting game data to disk:
- Save game state
- Load game state
- Check for existing saves

### 4. Spirit System
- Discover and befriend spirits
- Collect spirit fragments
- Use fragments in the Spell Forge

### 5. Spell Forge System
- Combine spirit fragments to create spells
- Experiment with different combinations
- Discover new spells through experimentation

### 6. Village System
- 4 progressive village stages
- Villager interactions and dialogues
- Faith generation and recovery
- "Seen" mechanic with faith cooldown

---

## Getting Started

### Prerequisites
- Unity 6000.4.5f1 (recommended; see `ProjectSettings/ProjectVersion.txt`)
- Git (with LFS enabled)
- Visual Studio 2022 / Rider (for C# development)
- Steam (for testing Steam features)

### Setup

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd Banjhakri
   ```

2. **Initialize Git LFS:**
   ```bash
   git lfs install
   ```

3. **Open in Unity:**
   - Open Unity Hub
   - Add project from disk
   - Select the `Banjhakri` folder

4. **Configure Steam (if needed):**
   - Update Steam App ID in settings
   - Log into Steam with test account

---

## Development Workflow

### Branching Strategy
- `main` - Stable, production-ready code
- `develop` - Integration branch for features
- `feature/your-feature-name` - Feature development
- `bugfix/your-bug-name` - Bug fixes
- `content/your-content-name` - Content additions

### Commit Messages
Use conventional commits:
```
feat: add new spell crafting system
fix: resolve dialogue trigger bug
docs: update readme with new systems
style: format code according to guidelines
refactor: restructure event bus
test: add unit tests for save system
```

---

## Content Creation

### For Designers & Story Writers

#### Creating Dialogue Data
1. Right-click in Project window
2. Select `Create > Banjhakri > Dialogue Data`
3. Fill in dialogue lines and speaker info

#### Creating Spell Data
1. Right-click in Project window
2. Select `Create > Banjhakri > Spell Data`
3. Define spell properties, cost, and effects

#### Creating Spirit Data
1. Right-click in Project window
2. Select `Create > Banjhakri > Spirit Data`
3. Define spirit characteristics and fragments

#### Creating Villager Data
1. Right-click in Project window
2. Select `Create > Banjhakri > Villager Data`
3. Define villager personality and dialogue

---

## Git Guidelines

### Large Files
All binary assets (images, audio, models, etc.) are tracked using Git LFS. The `.gitattributes` file is already configured to handle this automatically.

### What NOT to Commit
- `/Library/` folder
- `/Temp/` folder
- `/Obj/` folder
- `/Build/` folder
- Visual Studio solution files (`.sln`, `.csproj`)
- User-specific settings

### What TO Commit
- All code files (`.cs`)
- All assets in `/Assets/` (LFS handles large files)
- ScriptableObject data assets
- Prefabs
- Scenes
- Configuration files

---

## Need Help?

- Check the `docs/` folder for detailed guides
- Ask the team in your communication channel
- Look at existing code patterns and examples

---

**Happy developing! 🏔️✨**
