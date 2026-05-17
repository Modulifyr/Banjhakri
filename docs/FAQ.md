# Frequently Asked Questions

Answers to common questions from the team.

---

## General Questions

### Q: What is Banjhakri about?
A: Banjhakri is a spiritual village-building game set in a mystical Himalayan world. Players act as a spiritual guide who helps a village grow by forging spells, befriending spirits, and building faith among the villagers.

### Q: What engine are we using?
A: Unity 2022.3 LTS with Universal Render Pipeline (URP) for 2D.

### Q: Do we need Steam to test the game?
A: No, but Steam features (achievements, cloud saves) won't work without it. You can still play the full game without Steam.

---

## Development Questions

### Q: How do I access the GameManager?
A: Use the singleton: `GameManager.Instance`

### Q: When should I use EventBus vs direct references?
A: 
- **EventBus**: Cross-system communication, anything that might have multiple listeners
- **Direct References**: Objects in the same prefab/scene that are tightly coupled

### Q: How do I save data?
A: Add it to `GameState`, then call `GameManager.Instance.SaveGame()`.

### Q: My code isn't finding a ScriptableObject!
A: Make sure:
1. The asset exists in your Project window
2. You've assigned it in the Inspector
3. The reference isn't null (add a null check!)

---

## Content Creation Questions

### Q: Can I edit ScriptableObjects while the game is playing?
A: Yes! Changes will persist after you exit Play Mode. Great for quick testing.

### Q: How do I add a new spell?
A: 
1. Create a `SpellData` asset
2. (Optional) Create a `SpellRecipe` for it
3. Add it to the game (ask a dev if you need help)

### Q: My dialogue isn't showing up!
A: Check:
1. Is the DialogueData assigned to the VillagerData?
2. Is the villager unlocked at the current village stage?
3. Have you talked to them before (check Seen Villagers in GameState)?

### Q: How do I balance the game?
A: Edit `Assets/ScriptableObjects/World/GameConfig.asset`. Everything from starting resources to village stages is there.

---

## Git Questions

### Q: Why are some files greyed out in GitHub?
A: Those are tracked with Git LFS (Large File Storage). The actual binary data lives elsewhere.

### Q: Can I commit .meta files?
A: **YES! Always commit .meta files**. Unity uses them to track asset GUIDs.

### Q: I accidentally committed the Library/ folder!
A: Don't panic. Ask a dev to help you remove it from git history.

---

## Art Questions

### Q: What resolution should sprites be?
A: 32x32, 64x64, or 128x128 (power of two). Ask the art lead for specifics.

### Q: What's the art style?
A: Soft, mystical, inspired by Studio Ghibli and traditional Himalayan art.

---

Still stuck? Ask in the team channel!
