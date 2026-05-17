using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private bool createGameManager = true;
    [SerializeField] private bool createSteamAchievements = true;

    private void Start()
    {
        if (createGameManager && GameManager.Instance == null)
        {
            var go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

        if (createSteamAchievements && SteamAchievements.Instance == null)
        {
            var steamGo = new GameObject("SteamAchievements");
#if !DISABLESTEAMWORKS
            steamGo.AddComponent<SteamAchievements>();
#endif
        }
    }
}