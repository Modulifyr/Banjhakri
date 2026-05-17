using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    [Header("Scene definitions")]
    [SerializeField] private SceneDefinition[] sceneDefinitions;

    private AsyncOperation pendingLoad;
    private UnityAction onSceneReady;
    private bool isTransitioning;

    public string CurrentSceneName => SceneManager.GetActiveScene().name;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void TransitionToScene(string sceneName, UnityAction onReady = null)
    {
        if (isTransitioning) return;
        isTransitioning = true;
        onSceneReady = onReady;

        EventBus.Publish(new SceneTransitionStartEvent(sceneName));

        pendingLoad = SceneManager.LoadSceneAsync(sceneName);
        pendingLoad.completed += OnLoadComplete;
    }

    public void TransitionToSceneAdditive(string sceneName)
    {
        if (isTransitioning) return;
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    }

    void OnLoadComplete(AsyncOperation op)
    {
        isTransitioning = false;
        var newScene = SceneManager.GetActiveScene();
        GameManager.Instance.State.currentScene = newScene.name;
        GameManager.Instance.Save();

        EventBus.Publish(new SceneTransitionEndEvent(newScene.name));
        onSceneReady?.Invoke();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single)
        {
            EventBus.Publish(new SceneLoadedEvent(scene.name));
        }
    }

    public SceneDefinition GetSceneDefinition(string sceneName)
    {
        if (sceneDefinitions == null) return null;
        foreach (var def in sceneDefinitions)
            if (def.sceneName == sceneName) return def;
        return null;
    }
}

[System.Serializable]
public class SceneDefinition
{
    public string sceneName;
    public SceneType sceneType;
    public int act;
    public int chapter;
    public bool isHub;
    public string[] connectedScenes;
    public Vector3 playerSpawnPoint;
    public bool requiresSpiritSight;
    public bool requiresForge;

    [Header("Time of day")]
    public float timeOfDay = 6f;
}

public enum SceneType
{
    Overworld,
    Forest,
    Temple,
    BetweenWorld,
    Village,
    Hub
}

public class SceneTransitionStartEvent
{
    public string sceneName;
    public SceneTransitionStartEvent(string sceneName) => this.sceneName = sceneName;
}

public class SceneTransitionEndEvent
{
    public string sceneName;
    public SceneTransitionEndEvent(string sceneName) => this.sceneName = sceneName;
}

public class SceneLoadedEvent
{
    public string sceneName;
    public SceneLoadedEvent(string sceneName) => this.sceneName = sceneName;
}