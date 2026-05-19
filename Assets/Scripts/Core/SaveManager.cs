using System;
using System.IO;
using UnityEngine;

public class SaveManager
{
    public const int MinSupportedSaveSlots = 5;

    private const string SaveFolderName = "saves";
    private const string SelectedSlotKey = "Banjhakri_SelectedSaveSlot";
    private const string LegacySaveKey = "Banjhakri_SaveData";

    public int MaxSlots => MinSupportedSaveSlots;

    public int CurrentSlot
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(SelectedSlotKey, 0), 0, MaxSlots - 1);
        set
        {
            int clamped = Mathf.Clamp(value, 0, MaxSlots - 1);
            PlayerPrefs.SetInt(SelectedSlotKey, clamped);
            PlayerPrefs.Save();
        }
    }

    public bool TryLoad(out GameState state) => TryLoad(CurrentSlot, out state);

    public bool TryLoad(int slot, out GameState state)
    {
        state = null;
        if (!IsValidSlot(slot))
        {
            Debug.LogWarning($"[SaveManager] Invalid slot {slot}. Valid range is 0-{MaxSlots - 1}.");
            return false;
        }

        try
        {
            string path = GetSavePath(slot);
            if (!File.Exists(path))
                return TryLoadLegacySave(out state);

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json))
                return false;

            state = JsonUtility.FromJson<GameState>(json);
            return state != null;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[SaveManager] Failed to load slot {slot}: {e.Message}");
            return false;
        }
    }

    public void Save(GameState state) => Save(CurrentSlot, state);

    public void Save(int slot, GameState state)
    {
        if (!IsValidSlot(slot))
        {
            Debug.LogWarning($"[SaveManager] Invalid slot {slot}. Save aborted.");
            return;
        }

        try
        {
            string json = JsonUtility.ToJson(state, true);
            Directory.CreateDirectory(GetSaveDirectory());
            File.WriteAllText(GetSavePath(slot), json);
            Debug.Log($"[SaveManager] Game saved to slot {slot}.");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to save slot {slot}: {e.Message}");
        }
    }

    public void DeleteSave() => DeleteSave(CurrentSlot);

    public void DeleteSave(int slot)
    {
        if (!IsValidSlot(slot))
            return;

        string path = GetSavePath(slot);
        if (File.Exists(path))
            File.Delete(path);
    }

    public bool HasSavedGame() => HasSavedGame(CurrentSlot);

    public bool HasSavedGame(int slot)
    {
        if (!IsValidSlot(slot))
            return false;

        return File.Exists(GetSavePath(slot));
    }

    public void SaveSceneProgress(string sceneName, int act)
    {
        if (!TryLoad(CurrentSlot, out var state) || state == null)
            state = new GameState();

        state.currentScene = sceneName;
        state.currentAct = act;
        Save(CurrentSlot, state);
    }

    public int GetSceneProgress(string sceneName)
    {
        if (!TryLoad(CurrentSlot, out var state) || state == null)
            return 0;

        return state.currentScene == sceneName ? state.currentAct : 0;
    }

    private bool IsValidSlot(int slot) => slot >= 0 && slot < MaxSlots;

    private string GetSaveDirectory() => Path.Combine(Application.persistentDataPath, SaveFolderName);

    private string GetSavePath(int slot) => Path.Combine(GetSaveDirectory(), $"slot_{slot}.json");

    private bool TryLoadLegacySave(out GameState state)
    {
        state = null;

        if (!PlayerPrefs.HasKey(LegacySaveKey))
            return false;

        try
        {
            string json = PlayerPrefs.GetString(LegacySaveKey, null);
            if (string.IsNullOrWhiteSpace(json))
                return false;

            state = JsonUtility.FromJson<GameState>(json);
            if (state == null)
                return false;

            Save(CurrentSlot, state);
            PlayerPrefs.DeleteKey(LegacySaveKey);
            PlayerPrefs.Save();
            Debug.Log("[SaveManager] Migrated legacy PlayerPrefs save to file-based slot save.");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[SaveManager] Failed to migrate legacy save: {e.Message}");
            return false;
        }
    }
}
