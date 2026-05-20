using UnityEngine;

[CreateAssetMenu(fileName = "ShamanData", menuName = "Banjhakri/Shaman Data")]
public class ShamanData : ScriptableObject
{
    public string shamanId;
    public string displayName;
    public string region;
    public string tradition;

    [TextArea(3, 6)] public string description;
    public string specialAbilityName;
    [TextArea(2, 4)] public string specialAbilityDescription;

    [Header("Stats (0-5)")]
    public int speed = 3;
    public int spells = 3;
    public int faith = 3;
    public int spirit = 3;
    public int stealth = 3;

    [Header("Spirit Affinity & Starting Fragments")]
    public string[] startingSpiritFragments;
    public string spiritAffinity;

    [Header("Playstyle Tag")]
    public ShamanPlaystyle playstyle;

    [Header("Visuals")]
    public Sprite portrait;
    public Color primaryColor = new Color(0.1f, 0.4f, 0.2f);
    public Color secondaryColor = new Color(0.9f, 0.5f, 0.2f);
}

public enum ShamanPlaystyle
{
    Balanced,
    Stealth,
    SpellMastery,
    VillageBuilder,
    Combat
}
