# Contributing — [GAME_TITLE]

This document covers how work gets done on this project. Read it before opening a pull request.

This is an internal Modulifyr Speedline document. External contributors are not accepted on this repository.

---

## Prerequisites

Before you can contribute, you need:

- Git LFS installed (`git lfs install`) — required before cloning
- Unity [UNITY_VERSION] installed via Unity Hub
- Access to the `modulifyr-lab` GitHub org
- Bitwarden vault access (for any credentials you need)

If you are missing any of these, talk to the studio lead before starting.

---

## Branching Model

| Branch | Purpose | Direct push allowed |
|---|---|---|
| `main` | Stable, releasable state | No — PR only |
| `develop` | Integration branch | No — PR only |
| `feature/[name]` | New features | Yes |
| `fix/[name]` | Bug fixes | Yes |
| `release/[version]` | Release prep, version bump, final QA | No — PR only |
| `hotfix/[name]` | Critical fixes on main | No — PR only |

Branch off `develop` for all feature and fix work. Never branch off `main` directly unless it is a hotfix.

```bash
git checkout develop
git pull
git checkout -b feature/double-jump
```

---

## Commit Messages

This project uses [Conventional Commits](https://www.conventionalcommits.org/). Every commit must follow this format:

```
<type>(<scope>): <short description>

[optional body]

[optional footer]
```

### Types

| Type | When to use |
|---|---|
| `feat` | New mechanic, system, or feature |
| `fix` | Bug fix |
| `refactor` | Code restructure with no behavior change |
| `test` | Adding or updating tests |
| `docs` | Documentation only |
| `perf` | Performance improvement |
| `ci` | CI/CD pipeline changes |
| `chore` | Maintenance — dependency updates, cleanup |
| `revert` | Reverting a previous commit |

### Scope examples

Use the game system or area being changed: `player`, `audio`, `ui`, `inventory`, `save`, `ai`, `camera`, `physics`, `build`.

### Examples

```
feat(player): add wall jump mechanic
fix(audio): resolve SFX overlap on rapid input events
refactor(inventory): extract item stacking logic to separate class
test(save): add edit-mode tests for save file corruption handling
docs(adr): add ADR-005 for input system choice
perf(rendering): reduce draw calls in world chunk loader
```

Do not write vague commit messages:

```
# Bad
update stuff
fix bug
wip

# Good
fix(ui): correct health bar not updating on damage
```

---

## Pull Request Process

1. Create your branch off `develop`
2. Write tests for your changes where applicable (see Testing section)
3. Make sure all tests pass in the Unity Test Runner
4. Make sure there are no compiler errors or warnings introduced by your change
5. Open a PR against `develop`
6. Fill in the PR template (auto-populated on creation)
7. Request review from at least one other engineer
8. Address all review comments before merging
9. Squash-merge into `develop` — keep the commit history clean

**PRs with failing tests are not reviewed until tests pass.**

---

## Unity-Specific Rules

### Scene and Prefab conflicts

Unity YAML merges can produce conflicts that look resolved but are logically broken. Rules to avoid this:

- Do not have two engineers working in the same scene simultaneously. Coordinate via Discord.
- If a scene or prefab conflict occurs, always open the file in Unity to verify the result looks correct — never trust a text merge for Unity YAML.
- Use prefabs aggressively. Keep scene files as thin as possible. Scene changes = more conflicts.

### Script organization

```
Assets/_Game/Scripts/
  Core/         Engine-level, no game-specific logic
  Gameplay/     Game mechanics, player, enemies
  UI/           UI controllers only, no game logic
  Data/         ScriptableObjects, data containers
  Utils/        Extensions, helpers, shared utilities
```

- MonoBehaviour scripts handle Unity lifecycle wiring only. Logic goes in plain C# classes.
- ScriptableObjects for all tunables. No magic numbers in scripts.
- Systems communicate through events, not direct references to each other.

### No console spam

```csharp
// Do not commit this
Debug.Log("testing something");
Debug.LogWarning("maybe a problem");

// Use structured, conditional logging or remove before committing
#if UNITY_EDITOR
Debug.Log($"[InventorySystem] Item added: {item.Name}");
#endif
```

### No hardcoded values in code

```csharp
// Bad
if (player.health > 100) { ... }
Invoke("SpawnEnemy", 3.0f);

// Good — use ScriptableObjects or constants
if (player.health > playerConfig.maxHealth) { ... }
Invoke(nameof(SpawnEnemy), spawnConfig.initialDelay);
```

---

## Testing

Unity Test Runner is at: **Window > General > Test Runner**

- **EditMode tests** — for logic that does not need a running scene. Prefer these.
- **PlayMode tests** — for logic that requires the game loop, physics, or scene lifecycle.

Tests live in `Assets/Tests/EditMode/` and `Assets/Tests/PlayMode/`.

**What must have tests:**
- Save and load system
- Inventory and item logic
- Any game economy or currency system
- Purchase verification and library unlock logic
- Any utility class with non-trivial logic

**What does not need tests:**
- MonoBehaviour wiring components (thin glue code)
- Visual-only components (particle systems, animations)
- Editor-only tooling scripts

---

## Architecture Decision Records

Any significant decision about game architecture must be documented as an ADR.

ADRs live in `docs/ADRs/`. Use this format:

```
docs/ADRs/
  ADR-001-input-system.md
  ADR-002-save-system.md
  ADR-003-audio-architecture.md
```

Template: copy `docs/ADRs/ADR-000-template.md`.

Decisions that require an ADR:
- Choice of input system
- Save and serialization approach
- Multiplayer architecture (if applicable)
- Asset loading strategy (addressables vs. direct reference)
- Any third-party Unity package being added
- Any deviation from project structure conventions

---

## CI/CD

The project runs the following checks on every PR via GitHub Actions (`.github/workflows/`):

| Check | Trigger |
|---|---|
| Unity build (Windows) | All PRs targeting `develop` or `main` |
| Test Runner (EditMode) | All PRs targeting `develop` or `main` |
| Secrets scan | All pushes |

PRs cannot merge if any check fails.

---

## Questions

Post in Discord `#engineering`. Tag the studio lead for anything blocking.

---

*Modulifyr Speedline — A Division of Modulifyr · Birtamode, Jhapa, Nepal*