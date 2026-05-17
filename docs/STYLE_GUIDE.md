# Style Guide

Consistent coding and content style for the Banjhakri project.

---

## C# Coding Style

### Naming Conventions

| Type | Convention | Example |
|------|------------|---------|
| Classes | PascalCase | `GameManager`, `SpiritController` |
| Interfaces | PascalCase, start with I | `IInteractable`, `ISaveable` |
| Methods | PascalCase | `Start()`, `ModifySpiritPower()` |
| Properties | PascalCase | `Instance`, `State` |
| Public fields | PascalCase | (Use properties instead of public fields) |
| Private/Protected fields | _camelCase | `_eventBus`, `_gameConfig` |
| Constants | PascalCase | `MaxSpiritPower`, `DefaultCooldown` |
| Parameters | camelCase | `delta`, `spellId` |
| Local variables | camelCase | `playerPos`, `currentFaith` |

### Example Class

```csharp
public class SpellCaster : MonoBehaviour
{
    [SerializeField] private SpellData _defaultSpell;
    private float _currentCooldown;

    public bool CanCast => _currentCooldown <= 0f;

    private void Update()
    {
        if (_currentCooldown > 0f)
            _currentCooldown -= Time.deltaTime;
    }

    public bool TryCastSpell(SpellData spell)
    {
        if (!CanCast) return false;
        if (!GameManager.Instance.State.discoveredSpells.Contains(spell.Id)) return false;
        
        CastSpell(spell);
        return true;
    }

    private void CastSpell(SpellData spell)
    {
        GameManager.Instance.ModifySpiritPower(-spell.Cost);
        _currentCooldown = spell.Cooldown;
        EventBus.Publish(new SpellCastEvent { Spell = spell });
    }
}
```

### Formatting

- Use 4 spaces for indentation (not tabs)
- Braces on new lines (Allman style)
- One blank line between methods
- Maximum line length: 120 characters
- Use `var` when type is obvious

### Access Modifiers

- Always explicit (don't omit `private`)
- Order: `public` → `protected` → `private`
- Use `[SerializeField]` for private fields that need Inspector access

---

## Git Commit Messages

Use Conventional Commits:

```
<type>: <description>

[optional body]
```

### Types

- `feat` - New feature
- `fix` - Bug fix
- `docs` - Documentation only
- `style` - Formatting, no code change
- `refactor` - Neither fixes bug nor adds feature
- `test` - Adding/updating tests
- `chore` - Build process, tools, etc.
- `content` - Adding/updating game content (spells, dialogues, etc.)

### Examples

```
feat: add spell discovery animation
fix: resolve dialogue not triggering after load
docs: update content creation guide with villager tips
style: format code according to style guide
refactor: restructure event bus for better performance
content: add 5 new villager dialogues
```

---

## Unity & Asset Style

### Inspector Organization

Use `[Header]` and `[Space]` to group fields:

```csharp
[Header("References")]
[SerializeField] private Animator _animator;
[SerializeField] private SpriteRenderer _spriteRenderer;

[Header("Settings")]
[SerializeField] private float _moveSpeed = 5f;
[SerializeField] private float _jumpForce = 8f;
```

### Prefabs

- Create prefabs for reusable objects
- Nest prefabs for complex objects (e.g., Villager → VillagerVisual → Sprite)
- Use **Prefab Mode** for editing
- Document what each prefab is for

### Scenes

- One main scene for gameplay
- Keep scenes small and focused
- Use `SceneAutoSetup` to initialize
- Mark objects with comments if their purpose isn't obvious

---

## Writing Style (Dialogue & Lore)

### Tone

- **Warm and mystical**: The world feels magical but grounded
- **Respectful**: Himalayan culture and traditions are portrayed with respect
- **Hopeful**: Even in difficult times, there's optimism

### Character Voices

- **Banjhakri**: Wise, ancient, a bit mischievous
- **Villagers**: Simple, honest, hardworking
- **Spirits**: Playful, mysterious, in-tune with nature

### Do's

- Use simple, clear language
- Show, don't tell (reveal personality through dialogue)
- Keep lines short and readable
- Include humor where appropriate

### Don'ts

- Use modern slang or internet speak
- Make dialogue too long or verbose
- Break character voice for convenience
- Include offensive or insensitive content

---

## Art Style Guide

### Visual References

- **Inspiration**: Studio Ghibli, traditional Himalayan art, watercolor paintings
- **Color Palette**: Earth tones (browns, greens), warm accents (orange, gold)
- **Lighting**: Soft, warm, magical glow for spiritual elements

### Sprite Guidelines

- **Resolution**: 32x32, 64x64, or 128x128 (power of two)
- **Pivot**: Bottom-center for characters, center for objects
- **Import Settings**: Point filtering, no compression for pixel art

---

When in doubt, match the existing style in the project!
