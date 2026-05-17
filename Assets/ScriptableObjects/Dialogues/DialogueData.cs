using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Banjhakri/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public string dialogueId;
    public DialogueEntry[] entries;
}

[Serializable]
public class DialogueEntry
{
    public string speakerName;
    public Sprite speakerPortrait;
    public SpeakerEmotion emotion = SpeakerEmotion.Neutral;

    [TextArea(2, 6)]
    public string text;

    public DialogueChoice[] choices;

    public bool isNarration;
    public bool isAutoAdvance;
    public float autoAdvanceDelay = 3f;
}

[Serializable]
public class DialogueChoice
{
    public string choiceText;
    public string nextEntryLabel;
    public string[] grantedFragments;
    public string[] grantedSpells;
    public float faithReward;
}

public enum SpeakerEmotion
{
    Neutral,
    Happy,
    Sad,
    Angry,
    Frightened,
    Mysterious,
    Ancient
}