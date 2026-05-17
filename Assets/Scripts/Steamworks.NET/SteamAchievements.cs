#if !DISABLESTEAMWORKS
using Steamworks;
using System.Collections.Generic;
using UnityEngine;

public class SteamAchievements : MonoBehaviour
{
    public static SteamAchievements Instance { get; private set; }

    [SerializeField] private bool debugLog = true;

    private HashSet<string> unlockedAchievements = new HashSet<string>();

    // Achievement IDs (replace with actual Steam App IDs when available)
    public static class AchievementIds
    {
        public const string FirstSpirit = "ACH_FIRST_SPIRIT";
        public const string FirstSpell = "ACH_FIRST_SPELL";
        public const string VillageStage2 = "ACH_VILLAGE_STAGE_2";
        public const string VillageStage4 = "ACH_VILLAGE_STAGE_4";
        public const string MayaSawYou = "ACH_MAYA_SAW_YOU";
        public const string SkepticConverted = "ACH_SKEPTIC_CONVERTED";
        public const string FullFaith = "ACH_FULL_FAITH";
        public const string AllFragments = "ACH_ALL_FRAGMENTS";
        public const string FirstBlood = "ACH_FIRST_BLOOD";
        public const string GameComplete = "ACH_GAME_COMPLETE";
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SubscribeToGameEvents();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void SubscribeToGameEvents()
    {
        EventBus.Subscribe<SpiritDefeatedEvent>(OnSpiritDefeated);
        EventBus.Subscribe<SpellCastEvent>(OnSpellCast);
        EventBus.Subscribe<VillageStageAdvancedEvent>(OnVillageStageAdvanced);
        EventBus.Subscribe<MayaSawAaravEvent>(OnMayaSawYou);
        EventBus.Subscribe<QuestCompletedEvent>(OnQuestCompleted);
    }

    public void Unlock(string achievementId)
    {
#if !DISABLESTEAMWORKS
        if (!SteamManager.Initialized) return;
        if (unlockedAchievements.Contains(achievementId)) return;

        try
        {
            var ach = new Achievement_t(achievementId);
            SteamUserStats.SetAchievement(ach.m_AchievementID);
            SteamUserStats.StoreStats();
            unlockedAchievements.Add(achievementId);

            if (debugLog)
                Debug.Log($"[SteamAchievements] Unlocked: {achievementId}");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[SteamAchievements] Failed to unlock {achievementId}: {e.Message}");
        }
#endif
    }

    public void SetStat(string statName, int value)
    {
#if !DISABLESTEAMWORKS
        if (!SteamManager.Initialized) return;
        try
        {
            SteamUserStats.SetStat(statName, value);
            SteamUserStats.StoreStats();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[SteamAchievements] Failed to set stat {statName}: {e.Message}");
        }
#endif
    }

    public void IncrementStat(string statName, int delta = 1)
    {
#if !DISABLESTEAMWORKS
        if (!SteamManager.Initialized) return;
        try
        {
            SteamUserStats.GetStat(statName, out int current);
            SteamUserStats.SetStat(statName, current + delta);
            SteamUserStats.StoreStats();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[SteamAchievements] Failed to increment stat {statName}: {e.Message}");
        }
#endif
    }

    void OnSpiritDefeated(SpiritDefeatedEvent evt)
    {
        Unlock(AchievementIds.FirstSpirit);
        Unlock(AchievementIds.FirstBlood);
    }

    void OnSpellCast(SpellCastEvent evt)
    {
        Unlock(AchievementIds.FirstSpell);
    }

    void OnVillageStageAdvanced(VillageStageAdvancedEvent evt)
    {
        if (evt.newStage >= 2) Unlock(AchievementIds.VillageStage2);
        if (evt.newStage >= 4) Unlock(AchievementIds.VillageStage4);
    }

    void OnMayaSawYou(MayaSawAaravEvent evt)
    {
        Unlock(AchievementIds.MayaSawYou);
    }

    void OnQuestCompleted(QuestCompletedEvent evt)
    {
        if (GameManager.Instance.State.discoveredSpells.Count >= 10)
            Unlock(AchievementIds.AllFragments);
    }

    public void OnGameCompleted()
    {
        Unlock(AchievementIds.GameComplete);
        if (GameManager.Instance.State.villageStage >= 4)
            Unlock(AchievementIds.FullFaith);
    }
}

#endif