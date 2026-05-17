using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class SpiritController : MonoBehaviour, IInteractable
{
    [Header("Data")]
    [SerializeField] private SpiritData data;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private GameObject normalVisual;
    [SerializeField] private GameObject spiritSightVisual;
    [SerializeField] private GameObject corruptedEffect;
    [SerializeField] private GameObject questIndicator;

    [Header("Animation")]
    [SerializeField] private float bobSpeed = 1f;
    [SerializeField] private float bobAmount = 0.1f;

    [Header("Combat (corrupted only)")]
    [SerializeField] private UnityEvent OnDefeated;

    private SpriteRenderer[] allRenderers;
    private float bobTimer;
    private Vector3 basePosition;
    private bool interacted;
    private bool questActive;
    private bool questComplete;

    public SpiritData Data => data;
    public string SpiritId => data?.spiritId ?? "";
    public bool IsCorrupted => data?.encounterType == SpiritEncounterType.Corrupted;
    public bool IsQuest => data?.encounterType == SpiritEncounterType.Quest;
    public bool IsQuestComplete => questComplete;

    public event UnityAction<SpiritController> OnSpiritInteracted;
    public event UnityAction<SpiritController> OnSpiritDefeated;

    void Awake()
    {
        allRenderers = GetComponentsInChildren<SpriteRenderer>();
        basePosition = transform.localPosition;
    }

    void Start()
    {
        SetupVisuals();
        EventBus.Subscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void Update()
    {
        BobAnimation();
    }

    void SetupVisuals()
    {
        if (data == null) return;

        if (bodyRenderer != null && data.spiritType != null)
            bodyRenderer.color = data.spiritType.auraColor;

        if (corruptedEffect != null)
            corruptedEffect.SetActive(data.encounterType == SpiritEncounterType.Corrupted);

        if (questIndicator != null)
            questIndicator.SetActive(data.encounterType == SpiritEncounterType.Quest);

        UpdateSpiritSightVisibility(false);
    }

    void UpdateSpiritSightVisibility(bool inSpiritSight)
    {
        if (normalVisual != null)
            normalVisual.SetActive(!inSpiritSight);
        if (spiritSightVisual != null)
            spiritSightVisual.SetActive(inSpiritSight);
    }

    void BobAnimation()
    {
        bobTimer += Time.deltaTime * bobSpeed;
        float offset = Mathf.Sin(bobTimer) * bobAmount;
        transform.localPosition = basePosition + new Vector3(0f, offset, 0f);
    }

    void OnSpiritSightToggled(SpiritSightToggled evt)
    {
        UpdateSpiritSightVisibility(evt.active);
    }

    public void Interact(PlayerController player)
    {
        if (data == null) return;

        switch (data.encounterType)
        {
            case SpiritEncounterType.Corrupted:
                HandleCorruptedEncounter(player);
                break;
            case SpiritEncounterType.Quest:
                HandleQuestEncounter(player);
                break;
            case SpiritEncounterType.Friendly:
            case SpiritEncounterType.Trainer:
                HandleFriendlyEncounter(player);
                break;
        }

        interacted = true;
        OnSpiritInteracted?.Invoke(this);
    }

    void HandleCorruptedEncounter(PlayerController player)
    {
        if (GameManager.Instance.State.spiritPower < 10f)
        {
            EventBus.Publish(new DialogueEvent(null, "Not enough spirit power to engage..."));
            return;
        }

        GameManager.Instance.ModifySpiritPower(-data.spiritPowerReward);

        if (data.spiritType != null)
        {
            GameManager.Instance.AddSpiritFragment(data.spiritType.fragmentId);
        }

        EventBus.Publish(new SpiritDefeatedEvent(this));
        OnSpiritDefeated?.Invoke(this);
        OnDefeated?.Invoke();
    }

    void HandleQuestEncounter(PlayerController player)
    {
        if (questComplete)
        {
            if (data.questCompleteDialogue != null)
                EventBus.Publish(new DialogueEvent(data.questCompleteDialogue, null));
            return;
        }

        if (!questActive)
        {
            questActive = true;
            if (data.questGivenDialogue != null)
                EventBus.Publish(new DialogueEvent(data.questGivenDialogue, null));
            return;
        }

        if (CanCompleteQuest())
        {
            CompleteQuest();
        }
    }

    bool CanCompleteQuest()
    {
        if (data.questRequirements == null || data.questRequirements.Length == 0)
            return true;

        var state = GameManager.Instance.State;
        foreach (var req in data.questRequirements)
        {
            if (!state.discoveredSpells.Contains(req) && !state.knownSpiritFragments.Contains(req))
                return false;
        }
        return true;
    }

    void CompleteQuest()
    {
        questComplete = true;
        GameManager.Instance.ModifySpiritPower(data.spiritPowerReward);
        GameManager.Instance.ModifyFaith(data.faithReward);

        if (!string.IsNullOrEmpty(data.questRewardSpell))
            GameManager.Instance.AddSpell(data.questRewardSpell);

        if (data.spiritType != null)
            GameManager.Instance.AddSpiritFragment(data.spiritType.fragmentId);

        if (questIndicator != null)
            questIndicator.SetActive(false);

        EventBus.Publish(new QuestCompletedEvent(this));
    }

    void HandleFriendlyEncounter(PlayerController player)
    {
        if (data.firstMeetingDialogue != null && !interacted)
        {
            EventBus.Publish(new DialogueEvent(data.firstMeetingDialogue, null));
        }
        else if (data.repeatDialogue != null)
        {
            EventBus.Publish(new DialogueEvent(data.repeatDialogue, null));
        }

        if (data.spiritType != null)
            GameManager.Instance.AddSpiritFragment(data.spiritType.fragmentId);

        GameManager.Instance.ModifySpiritPower(data.spiritPowerReward);
        GameManager.Instance.ModifyFaith(data.faithReward);
    }

    public bool CanInteract()
    {
        return data != null;
    }

    public string GetInteractionPrompt()
    {
        if (data == null) return "Interact";
        return data.encounterType switch
        {
            SpiritEncounterType.Corrupted => $"Attack {data.displayName}",
            SpiritEncounterType.Quest => questComplete ? $"Talk to {data.displayName}" : $"Quest: {data.displayName}",
            SpiritEncounterType.Trainer => $"Learn from {data.displayName}",
            _ => $"Observe {data.displayName}"
        };
    }

    public void SetAuraColor(Color color)
    {
        if (bodyRenderer != null)
            bodyRenderer.color = color;
    }

    public void MarkQuestAvailable() { questActive = true; }
}

public class SpiritDefeatedEvent
{
    public SpiritController spirit;
    public SpiritDefeatedEvent(SpiritController spirit) => this.spirit = spirit;
}

public class QuestCompletedEvent
{
    public SpiritController spirit;
    public QuestCompletedEvent(SpiritController spirit) => this.spirit = spirit;
}