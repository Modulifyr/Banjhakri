using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameConfig config;
    [SerializeField] private List<ShamanData> availableShamans;
    public static GameConfig Config => Instance != null ? Instance.config : null;

    public GameState State { get; private set; }
    public SaveManager SaveManager { get; private set; }

    public event Action OnGameStarted;
    public event Action OnGameSaved;
    public event Action OnResourcesChanged;
    public event Action<int> OnVillageStageChanged;
    public event Action<string> OnSpellDiscovered;
    public event Action<string> OnSpiritFragmentLearned;
    public event Action<ShamanData> OnShamanSelected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SaveManager = new SaveManager();
        State = new GameState();
    }

    private void Start()
    {
        LoadGame();
        OnGameStarted?.Invoke();
    }

    public void StartNewGame(ShamanData shaman)
    {
        State.Reset();
        State.selectedShamanId = shaman.shamanId;
        ApplyConfigDefaults();
        ApplyShamanStartingFragments(shaman);
        OnShamanSelected?.Invoke(shaman);
        SaveGame();
    }

    private void ApplyConfigDefaults()
    {
        State.spiritPower = config.startingSpiritPower;
        State.faith = config.startingFaith;
        State.maxSpiritPower = config.maxSpiritPowerBase;
    }

    private void ApplyShamanStartingFragments(ShamanData shaman)
    {
        if (shaman.startingSpiritFragments != null)
        {
            foreach (var fragmentId in shaman.startingSpiritFragments)
            {
                AddSpiritFragment(fragmentId);
            }
        }
    }

    public ShamanData GetSelectedShaman()
    {
        if (string.IsNullOrEmpty(State.selectedShamanId))
            return null;
        return availableShamans?.Find(s => s.shamanId == State.selectedShamanId);
    }

    public List<ShamanData> GetAvailableShamans()
    {
        return availableShamans ?? new List<ShamanData>();
    }

    public void SaveGame()
    {
        SaveManager.Save(State);
        OnGameSaved?.Invoke();
    }

    public void Save() => SaveGame();

    public void LoadGame()
    {
        if (SaveManager.TryLoad(out var loaded))
        {
            State = loaded;
        }
        else
        {
            State = new GameState();
            ApplyConfigDefaults();
        }
    }

    public bool HasSavedGame => SaveManager.HasSavedGame();

    public void ModifySpiritPower(float delta)
    {
        State.spiritPower = Mathf.Clamp(State.spiritPower + delta, 0f, State.maxSpiritPower);
        OnResourcesChanged?.Invoke();
    }

    public void ModifyFaith(float delta)
    {
        State.faith = Mathf.Max(0f, State.faith + delta);
        RecalculateMaxSpiritPower();
        OnResourcesChanged?.Invoke();
    }

    public void RecalculateMaxSpiritPower()
    {
        State.maxSpiritPower = config.maxSpiritPowerBase + State.faith * 0.5f;
    }

    public void AddSpiritFragment(string fragmentId)
    {
        if (!State.knownSpiritFragments.Contains(fragmentId))
        {
            State.knownSpiritFragments.Add(fragmentId);
            OnSpiritFragmentLearned?.Invoke(fragmentId);
        }
    }

    public void AddSpell(string spellId)
    {
        if (!State.discoveredSpells.Contains(spellId))
        {
            State.discoveredSpells.Add(spellId);
            OnSpellDiscovered?.Invoke(spellId);
        }
    }

    public void AdvanceVillageStage()
    {
        int newStage = State.villageStage + 1;
        if (newStage != State.villageStage)
        {
            State.villageStage = newStage;
            OnVillageStageChanged?.Invoke(newStage);
        }
    }

    public void MarkVillagerSeen(string villagerId)
    {
        if (!State.seenVillagers.Contains(villagerId))
            State.seenVillagers.Add(villagerId);

        if (!State.pausedFaithVillagers.Contains(villagerId))
            State.pausedFaithVillagers.Add(villagerId);
    }

    public void RecoverVillagerFaith(string villagerId)
    {
        State.pausedFaithVillagers.Remove(villagerId);
    }

    public void AdvanceTime(float hours)
    {
        State.timeOfDay += hours;
        if (State.timeOfDay >= 24f)
        {
            State.timeOfDay -= 24f;
            State.daysPassed++;
        }
    }
}