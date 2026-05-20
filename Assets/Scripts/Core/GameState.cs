using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameState
{
    public float spiritPower;
    public float faith;
    public float maxSpiritPower;

    public int villageStage;
    public int villagePopulation;

    public List<string> knownSpiritFragments = new List<string>();
    public List<string> discoveredSpells = new List<string>();
    public List<string> knownRecipes = new List<string>();

    public bool spiritSightUnlocked;
    public bool forgeUnlocked;

    public string currentScene;
    public int currentAct;

    public List<string> seenVillagers = new List<string>();
    public List<string> pausedFaithVillagers = new List<string>();
    public string skepticVillagerId;
    public bool skepticInvestigating;

    public int daysPassed;
    public float timeOfDay;

    public string selectedShamanId;

    public GameState()
    {
        Reset();
    }

    public void Reset()
    {
        spiritPower = 0f;
        faith = 0f;
        maxSpiritPower = 100f;
        villageStage = 0;
        villagePopulation = 0;
        knownSpiritFragments.Clear();
        discoveredSpells.Clear();
        knownRecipes.Clear();
        spiritSightUnlocked = false;
        forgeUnlocked = false;
        currentScene = "";
        currentAct = 1;
        seenVillagers.Clear();
        pausedFaithVillagers.Clear();
        skepticVillagerId = null;
        skepticInvestigating = false;
        daysPassed = 0;
        timeOfDay = 0f;
        selectedShamanId = null;
    }
}