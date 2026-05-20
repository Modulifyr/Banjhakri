using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [Header("Spirit Power")]
    [SerializeField] private Image spiritPowerFill;
    [SerializeField] private TextMeshProUGUI spiritPowerText;

    [Header("Faith indicator")]
    [SerializeField] private Image faithGlow;
    [SerializeField] private TextMeshProUGUI faithText;

    [Header("Spirit Sight")]
    [SerializeField] private Image spiritSightIndicator;
    [SerializeField] private TextMeshProUGUI spiritSightTimerText;

    [Header("Village")]
    [SerializeField] private TextMeshProUGUI villageStageText;
    [SerializeField] private TextMeshProUGUI populationText;

    [Header("Day/Night")]
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private TextMeshProUGUI timeText;

    [Header("Interaction prompt")]
    [SerializeField] private CanvasGroup interactionPromptGroup;
    [SerializeField] private TextMeshProUGUI interactionPromptText;

    [Header("Spell bar")]
    [SerializeField] private Image[] spellSlotImages;
    [SerializeField] private Image[] spellCooldownFills;
    [SerializeField] private TextMeshProUGUI[] spellKeyLabels;

    void Start()
    {
        GameManager.Instance.OnResourcesChanged += UpdateResourceDisplay;
        EventBus.Subscribe<SpiritSightToggled>(OnSpiritSightToggled);
        EventBus.Subscribe<InteractionPromptChanged>(OnInteractionPromptChanged);
        EventBus.Subscribe<VillageStageAdvancedEvent>(OnVillageStageAdvanced);
        EventBus.Subscribe<SpellSelectedEvent>(OnSpellSelected);

        UpdateResourceDisplay();
        UpdateVillageDisplay();
        UpdateSpiritSightDisplay();

        if (interactionPromptGroup != null)
            interactionPromptGroup.alpha = 0f;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnResourcesChanged -= UpdateResourceDisplay;
        EventBus.Unsubscribe<SpiritSightToggled>(OnSpiritSightToggled);
        EventBus.Unsubscribe<InteractionPromptChanged>(OnInteractionPromptChanged);
        EventBus.Unsubscribe<VillageStageAdvancedEvent>(OnVillageStageAdvanced);
        EventBus.Unsubscribe<SpellSelectedEvent>(OnSpellSelected);
    }

    void Update()
    {
        UpdateTimeDisplay();
        UpdateSpiritSightTimer();
        UpdateCooldownDisplays();
    }

    void UpdateResourceDisplay()
    {
        var state = GameManager.Instance.State;

        if (spiritPowerFill != null)
        {
            float ratio = Mathf.Clamp01(state.spiritPower / state.maxSpiritPower);
            spiritPowerFill.fillAmount = ratio;
        }

        if (spiritPowerText != null)
            spiritPowerText.text = Mathf.FloorToInt(state.spiritPower).ToString();

        if (faithGlow != null)
        {
            float faithRatio = Mathf.Clamp01(state.faith / 100f);
            faithGlow.color = new Color(1f, 0.7f, 0.2f, faithRatio * 0.8f);
        }

        if (faithText != null)
            faithText.text = Mathf.FloorToInt(state.faith).ToString();
    }

    void UpdateVillageDisplay()
    {
        var state = GameManager.Instance.State;
        if (villageStageText != null)
            villageStageText.text = $"Stage {state.villageStage}";
        if (populationText != null)
            populationText.text = $"{state.villagePopulation} villagers";
    }

    void UpdateTimeDisplay()
    {
        var state = GameManager.Instance.State;
        if (dayText != null)
            dayText.text = $"Day {state.daysPassed + 1}";

        if (timeText != null)
        {
            float hours = state.timeOfDay;
            int h = Mathf.FloorToInt(hours);
            int m = Mathf.FloorToInt((hours - h) * 60f);
            timeText.text = $"{h:D2}:{m:D2}";
        }
    }

    void UpdateSpiritSightDisplay()
    {
        bool unlocked = GameManager.Instance.State.spiritSightUnlocked;
        if (spiritSightIndicator != null)
            spiritSightIndicator.gameObject.SetActive(unlocked);
    }

    void UpdateSpiritSightTimer()
    {
        // Updated by PlayerController events
    }

    void OnSpiritSightToggled(SpiritSightToggled evt)
    {
        if (spiritSightIndicator != null)
        {
            spiritSightIndicator.gameObject.SetActive(true);
            spiritSightIndicator.color = evt.active
                ? new Color(0.3f, 0.8f, 1f, 0.8f)
                : new Color(0.3f, 0.3f, 0.3f, 0.5f);
        }
    }

    void OnInteractionPromptChanged(InteractionPromptChanged evt)
    {
        if (interactionPromptGroup == null) return;
        interactionPromptGroup.alpha = evt.show ? 1f : 0f;
        if (interactionPromptText != null && evt.show)
            interactionPromptText.text = evt.prompt;
    }

    void OnVillageStageAdvanced(VillageStageAdvancedEvent evt)
    {
        UpdateVillageDisplay();
    }

    void UpdateCooldownDisplays()
    {
        var caster = FindAnyObjectByType<SpellCaster>();
        if (caster == null) return;

        for (int i = 0; i < spellCooldownFills.Length; i++)
        {
            float cd = caster.GetCooldown(i);
            if (spellCooldownFills[i] != null)
            {
                spellCooldownFills[i].fillAmount = Mathf.Clamp01(cd / 5f);
            }
        }
    }

    void OnSpellSelected(SpellSelectedEvent evt)
    {
        if (evt.spell != null && evt.spell.icon != null && spellSlotImages.Length > 0)
        {
            spellSlotImages[0].sprite = evt.spell.icon;
        }
    }
}