using UnityEngine;

[CreateAssetMenu(fileName = "SpellData", menuName = "Banjhakri/Spell Data")]
public class SpellData : ScriptableObject
{
    public string spellId;
    public string displayName;
    [TextArea(2, 5)] public string description;

    public SpellSchool school;
    public SpellTarget target;
    public SpellEffectType effectType;

    [Header("Effect values")]
    public float basePower = 10f;
    public float spiritCost = 10f;
    public float cooldown = 5f;
    public float range = 3f;
    public float duration;

    [Header("Refinement")]
    public float masteryLevel;
    public float efficiencyPerUse;

    [Header("Visual")]
    public Sprite icon;
    public GameObject spellEffectPrefab;
    public Color spellColor = Color.white;
}

public enum SpellSchool
{
    Fire,
    Water,
    Earth,
    Wind,
    Binding,
    Memory,
    Restoration,
    Ward
}

public enum SpellTarget
{
    Self,
    Single,
    Area,
    Ground,
    Ally,
    Enemy
}

public enum SpellEffectType
{
    Damage,
    Heal,
    Buff,
    Debuff,
    Create,
    Purify,
    Bind,
    Teleport,
    Ward
}
