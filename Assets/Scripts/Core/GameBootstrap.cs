using UnityEngine;
using System.Collections;

public class GameBootstrap : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private bool createGameManager = true;
    [SerializeField] private bool createSteamAchievements = true;

    [Header("Startup")]
    [SerializeField] private bool playIntroOnStart = true;
    [SerializeField] private string introScene = "Intro";

    private IEnumerator Start()
    {
        yield return null;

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

        if (playIntroOnStart && !string.IsNullOrEmpty(introScene))
        {
            if (GameManager.Instance.HasSavedGame)
            {
                EventBus.Publish(new MainMenuRequestEvent());
            }
            else
            {
                SceneController.Instance.TransitionToScene(introScene, () =>
                {
                    EventBus.Publish(new IntroStartedEvent());
                });
            }
        }
    }
}

public class MainMenuRequestEvent { }
public class IntroStartedEvent { }