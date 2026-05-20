using UnityEngine;
using UnityEngine.SceneManagement;

public class BanjhakriCoreSetup : MonoBehaviour
{
    [Header("Core (auto-created if missing)")]
    [SerializeField] private bool createCoreSystems = true;

    [Header("Scene bootstrap")]
    [SerializeField] private VillagePlateauSetup plateauSetup;

    private static bool systemsCreated;

    void Awake()
    {
        if (systemsCreated) return;
        systemsCreated = true;
        CreateCoreSystems();
    }

    void Start()
    {
        if (plateauSetup != null)
            plateauSetup.BootstrapScene();
    }

    void CreateCoreSystems()
    {
        if (!createCoreSystems) return;

        if (GameManager.Instance == null)
        {
            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            gm.name = "GameManager";
        }

        if (FindAnyObjectByType<SceneController>() == null)
        {
            var sc = new GameObject("SceneController").AddComponent<SceneController>();
            sc.name = "SceneController";
        }

        if (FindAnyObjectByType<DialogueManager>() == null)
        {
            var dm = new GameObject("DialogueManager").AddComponent<DialogueManager>();
            dm.name = "DialogueManager";
        }

        if (FindAnyObjectByType<TimeManager>() == null)
        {
            var tm = new GameObject("TimeManager").AddComponent<TimeManager>();
            tm.name = "TimeManager";
        }

#if !DISABLESTEAMWORKS
        if (SteamAchievements.Instance == null)
        {
            var sa = new GameObject("SteamAchievements").AddComponent<SteamAchievements>();
            sa.name = "SteamAchievements";
        }
#endif

        CreateHUD();
    }

    void CreateHUD()
    {
        if (FindAnyObjectByType<GameHUD>() != null) return;

        var uiRoot = new GameObject("Canvas");
        var canvas = uiRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        uiRoot.AddComponent<UnityEngine.UI.CanvasScaler>();
        uiRoot.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        var hudGo = new GameObject("GameHUD");
        hudGo.transform.SetParent(uiRoot.transform);
        hudGo.AddComponent<GameHUD>();
        hudGo.transform.localPosition = Vector3.zero;

        var dialogueGo = new GameObject("DialogueUI");
        dialogueGo.transform.SetParent(uiRoot.transform);
        dialogueGo.AddComponent<DialogueUI>();
        dialogueGo.transform.localPosition = Vector3.zero;
    }
}