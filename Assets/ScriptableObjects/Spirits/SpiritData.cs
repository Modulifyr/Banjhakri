using UnityEngine;

public enum SpiritEncounterType
{
    Corrupted,
    Friendly,
    Quest,
    Trainer
}

[CreateAssetMenu(fileName = "SpiritData", menuName = "Banjhakri/Spirit Data")]
public class SpiritData : ScriptableObject
{
    public string spiritId;
    public SpiritType spiritType;
    public SpiritEncounterType encounterType = SpiritEncounterType.Friendly;

    public string displayName;
    [TextArea(2, 5)] public string description;

    public int spiritPowerReward;
    public float faithReward;

    [Header("Quest data (for Quest type)")]
    [TextArea(2, 5)] public string questDescription;
    public string[] questRequirements;
    public string questRewardSpell;

    [Header("Combat data (for Corrupted type)")]
    public int health;
    public int damage;
    public float attackRange = 1f;
    public float attackCooldown = 2f;

    [Header("Dialogue")]
    public DialogueData firstMeetingDialogue;
    public DialogueData repeatDialogue;
    public DialogueData questCompleteDialogue;
    public DialogueData questGivenDialogue;

    public bool isBoss;
    public bool isUnique;
}