using UnityEngine;

[CreateAssetMenu(fileName = "VillagerData", menuName = "Banjhakri/Villager Data")]
public class VillagerData : ScriptableObject
{
    public string villagerId;
    public string displayName;
    public VillagerType villagerType;

    [TextArea(2, 4)] public string description;

    public Sprite portrait;

    [Header("Faith contribution")]
    public float faithPerContribution = 2f;
    public float worshipInterval = 60f;

    [Header("Knowledge they provide")]
    public string fragmentId;
    public string relatedSpellId;

    [Header("Visuals")]
    public Color auraColorWarm = new Color(1f, 0.6f, 0.2f);
    public Color auraColorCold = new Color(0.4f, 0.4f, 0.6f);
    public Color auraColorDark = Color.gray;
}

public enum VillagerType
{
    Farmer,
    Hunter,
    Healer,
    Pujari,
    Trader,
    Elder,
    Child,
    Skeptic
}