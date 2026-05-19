using UnityEngine;

/// <summary>
/// Attached to the Player GameObject.
/// Computes Aarav's current visibility as a 0–1 float.
/// 0 = invisible, 1 = fully visible.
/// VisionConeController multiplies detection speed by this value.
/// </summary>
public class StealthComponent : MonoBehaviour
{
    [Header("Base visibility by time of day")]
    [Tooltip("Visibility when standing still at night")]
    [SerializeField] private float nightBaseVisibility = 0.10f;
    [Tooltip("Visibility when out during daylight")]
    [SerializeField] private float dayBaseVisibility = 0.90f;

    [Header("Modifiers (additive)")]
    [Tooltip("Added when Aarav is moving")]
    [SerializeField] private float movementPenalty = 0.20f;
    [Tooltip("Added when Aarav is casting a spell")]
    [SerializeField] private float spellcastingPenalty = 0.40f;
    [Tooltip("Subtracted when Aarav is inside a ShadowZone")]
    [SerializeField] private float shadowBonus = 0.15f;

    // ── State ──────────────────────────────────────────────
    private bool _isMoving;
    private bool _isCasting;
    private bool _inShadow;
    private bool _isDay;

    // ── Public read ────────────────────────────────────────
    /// <summary>Current visibility 0–1. Read by VisionConeController.</summary>
    public float CurrentVisibility { get; private set; }

    // ──────────────────────────────────────────────────────
    private void OnEnable()
    {
        EventBus.Subscribe<TimeOfDayChangedEvent>(OnTimeOfDayChanged);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<TimeOfDayChangedEvent>(OnTimeOfDayChanged);
    }

    private void Update()
    {
        ComputeVisibility();
    }

    // ── Computation ────────────────────────────────────────
    private void ComputeVisibility()
    {
        float base_ = _isDay ? dayBaseVisibility : nightBaseVisibility;
        float modifiers = 0f;

        if (_isMoving)    modifiers += movementPenalty;
        if (_isCasting)   modifiers += spellcastingPenalty;
        if (_inShadow)    modifiers -= shadowBonus;

        CurrentVisibility = Mathf.Clamp01(base_ + modifiers);
    }

    // ── Setters — called by PlayerController / SpellForge ─
    /// <summary>Call from PlayerController when movement input changes.</summary>
    public void SetMoving(bool moving) => _isMoving = moving;

    /// <summary>Call from SpellForgeManager when a cast begins/ends.</summary>
    public void SetCasting(bool casting) => _isCasting = casting;

    /// <summary>Called by ShadowZone trigger colliders.</summary>
    public void SetInShadow(bool inShadow) => _inShadow = inShadow;

    // ── Event handlers ─────────────────────────────────────
    private void OnTimeOfDayChanged(TimeOfDayChangedEvent evt)
    {
        _isDay = evt.IsDay;
    }

    // ── Editor helper ──────────────────────────────────────
#if UNITY_EDITOR
    private void OnGUI()
    {
        // Only show in editor play mode for debugging
        GUI.Label(new Rect(10, 10, 200, 20),
            $"Stealth visibility: {CurrentVisibility:F2}");
    }
#endif
}
