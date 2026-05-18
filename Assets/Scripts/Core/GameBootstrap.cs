using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private bool createGameManager = true;
#if !DISABLESTEAMWORKS
    [SerializeField] private bool createSteamAchievements = true;
#endif

    private void Start()
    {
        if (createGameManager && GameManager.Instance == null)
        {
            var go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

#if !DISABLESTEAMWORKS
        if (createSteamAchievements && SteamAchievements.Instance == null)
        {
            var steamGo = new GameObject("SteamAchievements");
            steamGo.AddComponent<SteamAchievements>();
        }
#endif
    }
}
