using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class SpellCaster : MonoBehaviour
{
    [Header("Casting")]
    [SerializeField] private float globalCastRange = 10f;
    [SerializeField] private LayerMask castLayer;

    private PlayerController player;
    private StealthComponent _stealth;
    private List<SpellData> knownSpells = new List<SpellData>();
    private SpellData selectedSpell;
    private float[] cooldowns;
    private int selectedIndex;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        _stealth = GetComponent<StealthComponent>();
    }

    void Start()
    {
        LoadKnownSpells();
        GameManager.Instance.OnSpellDiscovered += _ => LoadKnownSpells();
    }

    void Update()
    {
        UpdateCooldowns();
        HandleSpellSelection();
        HandleCasting();
    }

    void LoadKnownSpells()
    {
        knownSpells.Clear();
        foreach (var id in GameManager.Instance.State.discoveredSpells)
        {
            var spell = Resources.Load<SpellData>($"Spells/{id}");
            if (spell != null)
            {
                knownSpells.Add(spell);
                if (selectedSpell == null)
                    SelectSpell(0);
            }
        }
        cooldowns = new float[knownSpells.Count];
    }

    void UpdateCooldowns()
    {
        for (int i = 0; i < cooldowns.Length; i++)
        {
            if (cooldowns[i] > 0f)
                cooldowns[i] -= Time.deltaTime;
        }
    }

    void HandleSpellSelection()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            SelectPreviousSpell();
        if (Input.GetKeyDown(KeyCode.E))
            SelectNextSpell();

        for (int i = 0; i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                SelectSpell(i);
        }
    }

    void HandleCasting()
    {
        if (Input.GetMouseButtonDown(1))
            TryCastAtMouse();
        if (Input.GetKeyDown(KeyCode.Space))
            TryCastSelected();
    }

    void SelectSpell(int index)
    {
        if (knownSpells.Count == 0) return;
        selectedIndex = Mathf.Clamp(index, 0, knownSpells.Count - 1);
        selectedSpell = knownSpells[selectedIndex];
        EventBus.Publish(new SpellSelectedEvent(selectedSpell));
    }

    void SelectNextSpell()
    {
        if (knownSpells.Count == 0) return;
        SelectSpell((selectedIndex + 1) % knownSpells.Count);
    }

    void SelectPreviousSpell()
    {
        if (knownSpells.Count == 0) return;
        SelectSpell((selectedIndex - 1 + knownSpells.Count) % knownSpells.Count);
    }

    public void TryCastSelected()
    {
        if (selectedSpell == null) return;
        TryCastSpell(selectedSpell, transform.position + transform.up * 0.5f, null);
    }

    public void TryCastAtMouse()
    {
        if (selectedSpell == null) return;
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        TryCastSpell(selectedSpell, worldPos, null);
    }

    public bool TryCastSpell(SpellData spell, Vector2 position, Collider2D target)
    {
        if (!knownSpells.Contains(spell)) return false;
        int idx = knownSpells.IndexOf(spell);
        if (cooldowns[idx] > 0f) return false;

        if (GameManager.Instance.State.spiritPower < spell.spiritCost)
            return false;

        _stealth.SetCasting(true);
        GameManager.Instance.ModifySpiritPower(-spell.spiritCost);
        cooldowns[idx] = spell.cooldown;

        var instance = InstantiateSpellEffect(spell, position);
        ResolveSpellEffects(spell, position, target);

        EventBus.Publish(new SpellCastEvent(spell));
        _stealth.SetCasting(false);
        return true;
    }

    GameObject InstantiateSpellEffect(SpellData spell, Vector2 position)
    {
        if (spell.spellEffectPrefab == null) return null;
        return Instantiate(spell.spellEffectPrefab, position, Quaternion.identity);
    }

    void ResolveSpellEffects(SpellData spell, Vector2 position, Collider2D target)
    {
        switch (spell.effectType)
        {
            case SpellEffectType.Damage:
                ApplyDamage(spell, position);
                break;
            case SpellEffectType.Heal:
                ApplyHeal(spell);
                break;
            case SpellEffectType.Buff:
                ApplyBuff(spell, position);
                break;
            case SpellEffectType.Purify:
                ApplyPurify(spell, position);
                break;
            case SpellEffectType.Bind:
                ApplyBind(spell, position);
                break;
            case SpellEffectType.Create:
                ApplyCreate(spell, position);
                break;
            case SpellEffectType.Ward:
                ApplyWard(spell, position);
                break;
        }

        RefineSpell(spell);
    }

    void ApplyDamage(SpellData spell, Vector2 position)
    {
        float radius = spell.target == SpellTarget.Area ? spell.range : spell.range * 0.5f;
        var hits = Physics2D.OverlapCircleAll(position, radius, castLayer);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out SpiritController spirit) && spirit.IsCorrupted)
            {
                EventBus.Publish(new SpiritDamagedEvent(spirit, spell.basePower));
            }
        }
    }

    void ApplyHeal(SpellData spell)
    {
        GameManager.Instance.ModifySpiritPower(spell.basePower);
    }

    void ApplyBuff(SpellData spell, Vector2 position)
    {
        player.SetMoveSpeed(GameManager.Config.playerMoveSpeed * 1.5f);
        Invoke(nameof(RemoveBuff), spell.duration);
    }

    void RemoveBuff()
    {
        player.SetMoveSpeed(GameManager.Config.playerMoveSpeed);
    }

    void ApplyPurify(SpellData spell, Vector2 position)
    {
        float radius = spell.target == SpellTarget.Area ? spell.range : 1f;
        var hits = Physics2D.OverlapCircleAll(position, radius);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out SpiritController spirit) && spirit.IsCorrupted)
            {
                EventBus.Publish(new SpiritPurifiedEvent(spirit));
            }
        }
    }

    void ApplyBind(SpellData spell, Vector2 position)
    {
        var hits = Physics2D.OverlapCircleAll(position, spell.range, castLayer);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out SpiritController spirit) && spirit.IsCorrupted)
            {
                hit.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                hit.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                Invoke(nameof(Unbind), spell.duration);
            }
        }
    }

    void Unbind()
    {
        var spirits = FindObjectsByType<SpiritController>();
        foreach (var s in spirits)
        {
            var rb = s.GetComponent<Rigidbody2D>();
            if (rb != null && rb.bodyType == RigidbodyType2D.Kinematic)
                rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    void ApplyCreate(SpellData spell, Vector2 position)
    {
        EventBus.Publish(new SpellCreatedEffect(spell, position));
    }

    void ApplyWard(SpellData spell, Vector2 position)
    {
        EventBus.Publish(new WardPlacedEvent(position, spell.duration));
    }

    void RefineSpell(SpellData spell)
    {
        spell.masteryLevel += 0.1f;
    }

    public float GetCooldown(int spellIndex)
    {
        if (spellIndex < 0 || spellIndex >= cooldowns.Length) return 0f;
        return Mathf.Max(0f, cooldowns[spellIndex]);
    }

    public SpellData GetSelectedSpell() => selectedSpell;
}

public class SpellSelectedEvent
{
    public SpellData spell;
    public SpellSelectedEvent(SpellData spell) => this.spell = spell;
}

public class SpellCastEvent
{
    public SpellData spell;
    public SpellCastEvent(SpellData spell) => this.spell = spell;
}

public class SpiritDamagedEvent
{
    public SpiritController spirit;
    public float damage;
    public SpiritDamagedEvent(SpiritController spirit, float damage)
    {
        this.spirit = spirit;
        this.damage = damage;
    }
}

public class SpiritPurifiedEvent
{
    public SpiritController spirit;
    public SpiritPurifiedEvent(SpiritController spirit) => this.spirit = spirit;
}

public class SpellCreatedEffect
{
    public SpellData spell;
    public Vector2 position;
    public SpellCreatedEffect(SpellData spell, Vector2 position)
    {
        this.spell = spell;
        this.position = position;
    }
}

public class WardPlacedEvent
{
    public Vector2 position;
    public float duration;
    public WardPlacedEvent(Vector2 position, float duration)
    {
        this.position = position;
        this.duration = duration;
    }
}