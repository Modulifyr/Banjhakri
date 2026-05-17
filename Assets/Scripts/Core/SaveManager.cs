using System;
using UnityEngine;

public class SaveManager
{
    private const string SAVE_KEY = "Banjhakri_SaveData";
    private const string SLOT_KEY = "Banjhakri_SaveSlot";

    public bool TryLoad(out GameState state)
    {
        state = null;
        try
        {
            string json = PlayerPrefs.GetString(SAVE_KEY, null);
            if (string.IsNullOrEmpty(json))
                return false;

            state = JsonUtility.FromJson<GameState>(json);
            return state != null;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[SaveManager] Failed to load save: {e.Message}");
            return false;
        }
    }

    public void Save(GameState state)
    {
        try
        {
            string json = JsonUtility.ToJson(state);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();
            Debug.Log("[SaveManager] Game saved.");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to save: {e.Message}");
        }
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.Save();
    }

    public bool HasSavedGame()
    {
        return PlayerPrefs.HasKey(SAVE_KEY);
    }

    public void SaveSceneProgress(string sceneName, int act)
    {
        string key = $"{SAVE_KEY}_scene_{sceneName}";
        PlayerPrefs.SetInt(key, act);
        PlayerPrefs.Save();
    }

    public int GetSceneProgress(string sceneName)
    {
        string key = $"{SAVE_KEY}_scene_{sceneName}";
        return PlayerPrefs.GetInt(key, 0);
    }
}