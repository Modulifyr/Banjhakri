using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("UI references")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image speakerPortrait;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image emotionIndicator;

    [Header("Choices")]
    [SerializeField] private Transform choicesParent;
    [SerializeField] private GameObject choiceButtonPrefab;

    [Header("Settings")]
    [SerializeField] private float textRevealSpeed = 20f;
    [SerializeField] private KeyCode advanceKey = KeyCode.Space;
    [SerializeField] private KeyCode skipKey = KeyCode.Space;

    private float revealTimer;
    private int revealCharIndex;
    private bool isRevealing;
    private string fullText;
    private List<GameObject> activeChoiceButtons = new List<GameObject>();

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        Hide();
    }

    void Start()
    {
        DialogueManager.Instance.OnDialogueStarted += Show;
        DialogueManager.Instance.OnEntryStarted += OnEntryStarted;
        DialogueManager.Instance.OnChoicesShown += ShowChoices;
        DialogueManager.Instance.OnDialogueEnded += Hide;
        EventBus.Subscribe<DialogueEvent>(OnDialogueEvent);
    }

    void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStarted -= Show;
            DialogueManager.Instance.OnEntryStarted -= OnEntryStarted;
            DialogueManager.Instance.OnChoicesShown -= ShowChoices;
            DialogueManager.Instance.OnDialogueEnded -= Hide;
        }
        EventBus.Unsubscribe<DialogueEvent>(OnDialogueEvent);
    }

    void Update()
    {
        if (!canvasGroup.gameObject.activeSelf) return;

        if (isRevealing)
        {
            revealTimer += Time.deltaTime * textRevealSpeed;
            revealCharIndex = Mathf.Min(fullText.Length, Mathf.FloorToInt(revealTimer));
            dialogueText.text = fullText.Substring(0, revealCharIndex);

            if (revealCharIndex >= fullText.Length)
            {
                isRevealing = false;
                if (DialogueManager.Instance.CurrentEntry?.isAutoAdvance == true)
                    Invoke(nameof(AdvanceDialogue), DialogueManager.Instance.CurrentEntry.autoAdvanceDelay);
            }
        }
    }

    void OnGUI()
    {
        if (!canvasGroup.gameObject.activeSelf) return;
        if (DialogueManager.Instance == null || !DialogueManager.Instance.IsRunning) return;
        if (isRevealing && Event.current.keyCode == skipKey && Event.current.type == EventType.KeyDown)
        {
            InstantReveal();
        }
        else if (!isRevealing && !DialogueManager.Instance.IsRunning)
        {
            Hide();
        }
    }

    void OnDialogueEvent(DialogueEvent evt)
    {
        evt.dialogue.StartDialogue(null);
    }

    void OnEntryStarted(DialogueEntry entry)
    {
        CancelInvoke();
        ClearChoices();

        if (speakerPortrait != null)
        {
            if (entry.speakerPortrait != null)
            {
                speakerPortrait.sprite = entry.speakerPortrait;
                speakerPortrait.gameObject.SetActive(true);
            }
            else
            {
                speakerPortrait.gameObject.SetActive(false);
            }
        }

        if (speakerNameText != null)
        {
            speakerNameText.text = entry.isNarration ? "" : entry.speakerName;
        }

        if (emotionIndicator != null)
        {
            emotionIndicator.color = GetEmotionColor(entry.emotion);
        }

        fullText = entry.text;
        revealTimer = 0f;
        revealCharIndex = 0;
        isRevealing = true;
    }

    void ShowChoices()
    {
        var entry = DialogueManager.Instance.CurrentEntry;
        if (entry == null || entry.choices == null || entry.choices.Length == 0) return;

        ClearChoices();

        foreach (var choice in entry.choices)
        {
            var btnObj = Instantiate(choiceButtonPrefab, choicesParent);
            var btn = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (btn != null) btn.text = choice.choiceText;
            var button = btnObj.GetComponent<Button>();
            int idx = System.Array.IndexOf(entry.choices, choice);
            button.onClick.AddListener(() => DialogueManager.Instance.SelectChoice(idx));
            activeChoiceButtons.Add(btnObj);
        }
    }

    void ClearChoices()
    {
        foreach (var btn in activeChoiceButtons)
            if (btn != null) Destroy(btn);
        activeChoiceButtons.Clear();
    }

    void AdvanceDialogue()
    {
        DialogueManager.Instance.Advance();
    }

    void InstantReveal()
    {
        isRevealing = false;
        dialogueText.text = fullText;
        if (DialogueManager.Instance.CurrentEntry?.isAutoAdvance == true)
            Invoke(nameof(AdvanceDialogue), DialogueManager.Instance.CurrentEntry.autoAdvanceDelay);
    }

    void Show()
    {
        canvasGroup.gameObject.SetActive(true);
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }

    void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        isRevealing = false;
    }

    Color GetEmotionColor(SpeakerEmotion emotion)
    {
        return emotion switch
        {
            SpeakerEmotion.Happy => new Color(1f, 0.8f, 0.2f),
            SpeakerEmotion.Sad => new Color(0.4f, 0.5f, 0.9f),
            SpeakerEmotion.Angry => new Color(0.9f, 0.3f, 0.2f),
            SpeakerEmotion.Frightened => new Color(0.6f, 0.3f, 0.9f),
            SpeakerEmotion.Mysterious => new Color(0.5f, 0.2f, 0.8f),
            SpeakerEmotion.Ancient => new Color(0.2f, 0.7f, 0.4f),
            _ => Color.white
        };
    }
}