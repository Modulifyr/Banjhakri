using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scene-level manager. Place on a single empty GameObject called "DetectionSystem".
/// Listens for VillagerSeenEvent and handles all consequences:
/// faith pausing, special cases (Maya, Skeptic), and village crisis.
/// </summary>
public class DetectionSystem : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("How long (seconds) a villager's faith is paused after seeing Aarav.")]
    [SerializeField] private float faithPauseDuration = 120f;

    [Tooltip("How many seconds the crisis window lasts. If this many villagers" +
             " see Aarav within the window, a crisis fires.")]
    [SerializeField] private float crisisWindowSeconds = 2f;

    [Tooltip("How many villagers seeing Aarav at once triggers a crisis.")]
    [SerializeField] private int crisisThreshold = 3;

    // ── Internal tracking ──────────────────────────────────
    // Tracks all VisionCone components in the scene for resetting
    private readonly List<VisionConeController> _allCones = new();

    // Timestamps of recent VillagerSeenEvents for crisis detection
    private readonly List<float> _recentSeenTimestamps = new();

    // ──────────────────────────────────────────────────────
    private void OnEnable()
    {
        EventBus.Subscribe<VillagerDetectionEvent>(OnVillagerSeen);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<VillagerDetectionEvent>(OnVillagerSeen);
    }

    private void Start()
    {
        // Auto-find all vision cones in the scene
        RefreshConeList();
    }

    // ── Registration ───────────────────────────────────────
    /// <summary>
    /// Call this whenever a new villager is spawned into the scene.
    /// VillageManager should call this after instantiating a villager prefab.
    /// </summary>
    public void RegisterCone(VisionConeController cone)
    {
        if (!_allCones.Contains(cone))
            _allCones.Add(cone);
    }

    public void UnregisterCone(VisionConeController cone)
    {
        _allCones.Remove(cone);
    }

    private void RefreshConeList()
    {
        _allCones.Clear();
        _allCones.AddRange(FindObjectsOfType<VisionConeController>());
    }

    // ── Core event handler ─────────────────────────────────
    private void OnVillagerSeen(VillagerDetectionEvent evt)
    {
        // --- Crisis check ---
        _recentSeenTimestamps.Add(Time.time);

        // Remove timestamps outside the crisis window
        _recentSeenTimestamps.RemoveAll(t => Time.time - t > crisisWindowSeconds);

        if (_recentSeenTimestamps.Count >= crisisThreshold)
        {
            TriggerVillageCrisis();
            return; // Crisis overrides individual handling
        }

        // --- Individual handling ---
        switch (evt.VillagerType)
        {
            case DetectionVillagerType.Maya:
                HandleMayaSeen();
                break;

            case DetectionVillagerType.Skeptic:
                HandleSkepticSeen();
                break;

            default:
                HandleNormalVillagerSeen(evt.VillagerId);
                break;
        }
    }

    // ── Consequence handlers ───────────────────────────────
    private void HandleNormalVillagerSeen(string villagerId)
    {
        // Pause faith for this villager in GameState
        if (!GameManager.Instance.State.pausedFaithVillagers.Contains(villagerId))
            GameManager.Instance.State.pausedFaithVillagers.Add(villagerId);

        // Start the recovery timer
        StartCoroutine(FaithPauseCoroutine(villagerId));
    }

    private void HandleMayaSeen()
    {
        // Maya does NOT lose faith — she becomes a half-knower.
        // Her faith transforms rather than pauses.
        // This fires a story event that DialogueManager picks up.
        EventBus.Publish(new MayaDetectionSeenEvent());

        Debug.Log("[DetectionSystem] Maya has seen Aarav — story event fired.");
    }

    private void HandleSkepticSeen()
    {
        // Mark skeptic as investigating in persistent GameState
        GameManager.Instance.State.skepticInvestigating = true;

        // Fire the event — VillageManager and DialogueManager
        // will both respond to start the investigation side-quest
        EventBus.Publish(new SkepticDetectionInvestigatingEvent());

        Debug.Log("[DetectionSystem] Skeptic has seen Aarav — investigation begins.");
    }

    private void TriggerVillageCrisis()
    {
        // Clear timestamps so crisis doesn't fire repeatedly
        _recentSeenTimestamps.Clear();

        // Publish village-wide crisis event
        EventBus.Publish(new VillageCrisisEvent
        {
            VillagerCount = _recentSeenTimestamps.Count
        });

        Debug.Log("[DetectionSystem] CRISIS — multiple villagers saw Aarav.");
    }

    // ── Faith pause coroutine ──────────────────────────────
    private IEnumerator FaithPauseCoroutine(string villagerId)
    {
        yield return new WaitForSeconds(faithPauseDuration);

        // Remove from paused list
        GameManager.Instance.State.pausedFaithVillagers.Remove(villagerId);

        // Reset the villager's vision cone so they can detect again
        VisionConeController cone = _allCones.Find(c => c.villagerId == villagerId);
        cone?.ResetDetection();

        // Notify the rest of the game — faith from this villager resumes
        EventBus.Publish(new VillagerDetectionFaithResumedEvent { VillagerId = villagerId });

        Debug.Log($"[DetectionSystem] Villager {villagerId} faith resumed.");
    }
}
