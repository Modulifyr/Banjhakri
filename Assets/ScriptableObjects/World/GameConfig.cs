using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Banjhakri/Game Config")]
public class GameConfig : ScriptableObject
{
    [Header("Resources")]
    public float startingSpiritPower = 0f;
    public float startingFaith = 0f;
    public float maxSpiritPowerBase = 100f;

    [Header("Faith scaling")]
    public float faithPerVillager = 5f;
    public float faithPerSpiritQuest = 10f;
    public float faithPerAnonymousHelp = 2f;

    [Header("Village Stages")]
    public int villagersStage1 = 3;
    public int villagersStage2 = 10;
    public int villagersStage3 = 20;
    public int villagersStage4 = 30;

    [Header("Spirit Sight")]
    public float spiritSightDuration = 10f;
    public float spiritSightCooldown = 5f;

    [Header("Seen mechanic")]
    public float faithRecoveryTime = 120f;

    [Header("Movement")]
    public float playerMoveSpeed = 5f;
    public float playerFastMoveSpeed = 8f;

    [Header("Spell Forge")]
    public float forgeBaseCost = 10f;
    public float partialSuccessMultiplier = 0.5f;
}