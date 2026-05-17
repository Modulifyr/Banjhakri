using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class ForestEntrance : MonoBehaviour
{
    [Header("Transition")]
    public string targetScene;
    public Vector3 playerSpawnOffset;

    [Header("Requirements")]
    public bool requiresSpiritSight = false;
    public bool requiresForge = false;
    public int requiredVillageStage = 0;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer zoneVisual;
    [SerializeField] private GameObject lockedOverlay;

    private bool isPlayerInside;
    private bool isUnlocked;

    void Start()
    {
        CheckUnlocked();
        EventBus.Subscribe<SpiritSightToggled>(_ => CheckUnlocked());
        EventBus.Subscribe<VillageStageAdvancedEvent>(e => CheckUnlocked());
        EventBus.Subscribe<GameStartedEvent>(_ => CheckUnlocked());
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<SpiritSightToggled>(_ => CheckUnlocked());
        EventBus.Unsubscribe<VillageStageAdvancedEvent>(e => CheckUnlocked());
        EventBus.Unsubscribe<GameStartedEvent>(_ => CheckUnlocked());
    }

    void Update()
    {
        if (!isUnlocked) return;
        if (!isPlayerInside) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            Transition();
        }
    }

    void CheckUnlocked()
    {
        isUnlocked = CanEnter();
        if (lockedOverlay != null)
            lockedOverlay.SetActive(!isUnlocked);
        if (zoneVisual != null)
            zoneVisual.color = isUnlocked ? new Color(0.3f, 0.6f, 1f, 0.5f) : new Color(0.2f, 0.2f, 0.2f, 0.3f);
    }

    bool CanEnter()
    {
        if (requiresSpiritSight && !GameManager.Instance.State.spiritSightUnlocked)
            return false;
        if (requiresForge && !GameManager.Instance.State.forgeUnlocked)
            return false;
        if (requiredVillageStage > 0 && GameManager.Instance.State.villageStage < requiredVillageStage)
            return false;
        return true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerInside = false;
    }

    void Transition()
    {
        if (!isUnlocked || string.IsNullOrEmpty(targetScene)) return;

        GameManager.Instance.Save();
        SceneController.Instance.TransitionToScene(targetScene, () =>
        {
            var setup = FindObjectOfType<VillagePlateauSetup>();
            if (setup != null)
                setup.OnForestEntranceTriggered(this);
        });
    }
}

public class GameStartedEvent
{
    public static GameStartedEvent Default = new GameStartedEvent();
    private GameStartedEvent() { }
}