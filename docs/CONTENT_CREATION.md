# Content Creation Guide

This guide is for Designers and Story Writers creating content for Banjhakri.

---

## Table of Contents

- [Working with ScriptableObjects](#working-with-scriptableobjects)
- [Creating Dialogue](#creating-dialogue)
- [Creating Spells](#creating-spells)
- [Creating Spirits](#creating-spirits)
- [Creating Villagers](#creating-villagers)
- [Tweaking Game Balance](#tweaking-game-balance)

---

## Working with ScriptableObjects

All game content is created using ScriptableObjects. These are data assets you can edit directly in the Unity Inspector.

**How to create a ScriptableObject**:
1. Right-click in the Project window
2. Navigate to `Create > Banjhakri > [Type]`
3. Name your asset (use PascalCase, e.g., `FireballSpell`)
4. Double-click to edit in Inspector

---

## Creating Dialogue

**File Type**: `DialogueData`  
**Menu**: `Create > Banjhakri > Dialogue Data`  
**Location**: `Assets/ScriptableObjects/Dialogues/`

### Dialogue Structure

Dialogues are linear conversations. Each dialogue has:
- Speaker name
- Portrait
- Lines of dialogue

### Tips for Writers

- Keep lines concise (1-2 sentences max)
- Use consistent character voices
- Include pauses or emphasis in dialogue tags if needed
- Reference village events and player progress

---

## Creating Spells

**File Type**: `SpellData`  
**Menu**: `Create > Banjhakri > Spell Data`  
**Location**: `Assets/ScriptableObjects/Spells/`

### Spell Properties

| Property | Description |
|----------|-------------|
| Spell Name | Display name of the spell |
| Description | Flavor text for the spell |
| Spirit Power Cost | How much to cast |
| Cooldown | Time between casts (seconds) |
| Damage/Effect | What the spell does |
| Icon | UI icon for the spell |

### Spell Recipes

**File Type**: `SpellRecipe`  
**Menu**: `Create > Banjhakri > Spell Recipe`

Defines which spirit fragments combine to create the spell.

---

## Creating Spirits

**File Type**: `SpiritData`  
**Menu**: `Create > Banjhakri > Spirit Data`  
**Location**: `Assets/ScriptableObjects/Spirits/`

### Spirit Properties

| Property | Description |
|----------|-------------|
| Spirit Name | Display name |
| Type | Elemental type (Fire, Water, Earth, Air, etc.) |
| Description | Lore and backstory |
| Fragment Name | What the spirit fragment is called |
| Rarity | Common, Uncommon, Rare, Legendary |
| Portrait | Sprite for the spirit |

---

## Creating Villagers

**File Type**: `VillagerData`  
**Menu**: `Create > Banjhakri > Villager Data`  
**Location**: `Assets/ScriptableObjects/Village/`

### Villager Properties

| Property | Description |
|----------|-------------|
| Villager Name | Character's name |
| Role | Job in the village (Farmer, Weaver, etc.) |
| Personality Trait | Shy, Bold, Wise, etc. |
| Dialogue | Reference to DialogueData asset |
| Portrait | Character sprite |
| Faith Generation | How much faith they contribute |
| Unlocks at Stage | Which village stage they appear |

### Writing Villager Personalities

- **Farmer**: Down-to-earth, talks about crops and weather
- **Weaver**: Creative, discusses patterns and materials
- **Elder**: Wise, tells stories and lore
- **Child**: Curious, asks questions about spirits

---

## Tweaking Game Balance

**File Type**: `GameConfig`  
**Location**: `Assets/ScriptableObjects/World/GameConfig.asset`

This is the master configuration file. Edit it to balance:

### Resources
- `startingSpiritPower` - How much player starts with
- `startingFaith` - Starting faith
- `maxSpiritPowerBase` - Base max before faith scaling

### Faith Scaling
- `faithPerVillager` - Faith per active villager
- `faithPerSpiritQuest` - Reward for quests
- `faithPerAnonymousHelp` - Small anonymous good deeds

### Village Stages
- `villagersStage1` - Villagers in Stage 1
- `villagersStage2` - Villagers in Stage 2
- etc.

### Spell Forge
- `forgeBaseCost` - Base cost to attempt forging
- `partialSuccessMultiplier` - Refund percentage on partial success

### Testing Balance

Always test changes in-game! Ask yourself:
- Is progression too fast/slow?
- Are resources too easy/hard to get?
- Does the village grow at a satisfying pace?

---

## Asset Naming Conventions

Use these conventions to keep the project organized:

- **ScriptableObjects**: `PascalCase` (e.g., `FireSpirit`, `HealSpell`)
- **Sprites**: `PascalCase_Descriptor` (e.g., `Banjhakri_Portrait`, `Fireball_Icon`)
- **Prefabs**: `PascalCase` (e.g., `PlayerCharacter`, `SpiritOrb`)
- **Scenes**: `PascalCase` (e.g., `VillageScene`, `SpiritRealm`)

---

## Folder Organization

Keep related assets together:
- Dialogues → `Assets/ScriptableObjects/Dialogues/`
- Spells → `Assets/ScriptableObjects/Spells/`
- Spirits → `Assets/ScriptableObjects/Spirits/`
- Villagers → `Assets/ScriptableObjects/Village/`

---

Need help? Ask a developer to pair with you!
