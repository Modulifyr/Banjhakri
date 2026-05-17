using System;
using System.Collections.Generic;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    private DialogueData currentDialogue;
    private int currentEntryIndex;
    private Stack<int> history = new Stack<int>();
    private bool isRunning;
    private bool choicesPending;

    public bool IsRunning => isRunning;
    public DialogueEntry CurrentEntry => currentDialogue?.entries != null && currentEntryIndex < currentDialogue.entries.Length
        ? currentDialogue.entries[currentEntryIndex] : null;

    public event Action<DialogueEntry> OnEntryStarted;
    public event Action<DialogueEntry> OnEntryEnded;
    public event Action OnDialogueStarted;
    public event Action OnDialogueEnded;
    public event Action<DialogueChoice> OnChoiceSelected;
    public event Action OnChoicesShown;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (!isRunning || choicesPending) return;

        if (CurrentEntry != null && CurrentEntry.isAutoAdvance)
        {
            // Handled by UI
        }
    }

    public void StartDialogue(DialogueData dialogue)
    {
        if (dialogue == null || dialogue.entries == null || dialogue.entries.Length == 0)
            return;

        currentDialogue = dialogue;
        currentEntryIndex = 0;
        history.Clear();
        isRunning = true;
        choicesPending = false;

        EventBus.Publish(new DialogueEvent(dialogue, null));
        OnDialogueStarted?.Invoke();
        AdvanceToEntry(0);
    }

    public void Advance()
    {
        if (!isRunning) return;
        if (choicesPending) return;

        AdvanceToEntry(currentEntryIndex + 1);
    }

    public void SelectChoice(int choiceIndex)
    {
        if (!choicesPending) return;
        if (currentDialogue.entries == null) return;
        if (currentEntryIndex >= currentDialogue.entries.Length) return;

        var entry = currentDialogue.entries[currentEntryIndex];
        if (entry.choices == null || choiceIndex >= entry.choices.Length) return;

        var choice = entry.choices[choiceIndex];
        ApplyChoiceConsequences(choice);
        OnChoiceSelected?.Invoke(choice);
        choicesPending = false;

        int nextIndex = FindEntryByLabel(choice.nextEntryLabel);
        AdvanceToEntry(nextIndex);
    }

    void ApplyChoiceConsequences(DialogueChoice choice)
    {
        if (choice.grantedFragments != null)
            foreach (var f in choice.grantedFragments)
                GameManager.Instance.AddSpiritFragment(f);

        if (choice.grantedSpells != null)
            foreach (var s in choice.grantedSpells)
                GameManager.Instance.AddSpell(s);

        if (choice.faithReward > 0)
            GameManager.Instance.ModifyFaith(choice.faithReward);
    }

    void AdvanceToEntry(int index)
    {
        if (currentDialogue == null || currentDialogue.entries == null)
        {
            EndDialogue();
            return;
        }

        if (index < 0 || index >= currentDialogue.entries.Length)
        {
            EndDialogue();
            return;
        }

        if (index > 0)
            history.Push(currentEntryIndex);

        currentEntryIndex = index;
        var entry = currentDialogue.entries[currentEntryIndex];

        OnEntryStarted?.Invoke(entry);

        if (entry.choices != null && entry.choices.Length > 0)
        {
            choicesPending = true;
            OnChoicesShown?.Invoke();
        }
    }

    int FindEntryByLabel(string label)
    {
        if (currentDialogue.entries == null) return -1;
        for (int i = 0; i < currentDialogue.entries.Length; i++)
        {
            if (currentDialogue.entries[i].speakerName == label)
                return i;
        }
        return currentDialogue.entries.Length;
    }

    public void EndDialogue()
    {
        isRunning = false;
        choicesPending = false;
        OnDialogueEnded?.Invoke();
        EventBus.Publish(new DialogueEndedEvent());
    }

    public void CancelDialogue()
    {
        isRunning = false;
        choicesPending = false;
        OnDialogueEnded?.Invoke();
    }
}

public class DialogueEvent
{
    public DialogueData dialogue;
    public Action onComplete;
    public DialogueEvent(DialogueData dialogue, Action onComplete)
    {
        this.dialogue = dialogue;
        this.onComplete = onComplete;
    }
}

public class DialogueEndedEvent { }