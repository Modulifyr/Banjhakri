using UnityEngine;

/// <summary>
/// Attached to every Villager prefab.
/// Each villager owns their own vision cone and detection meter.
/// Publishes VillagerSeenEvent through EventBus when meter fills.
/// </summary>
public class VisionConeController : MonoBehaviour
{
    // ── Inspector ──────────────────────────────────────────
    [Header("Villager identity")]
    [Tooltip("Must be unique per villager. Set in the prefab or on spawn.")]
    public string villagerId;
    public DetectionVillagerType villagerType = DetectionVillagerType.Normal;

    [Header("Vision — day")]
    [SerializeField] private float dayVisionAngle = 90f;
    [SerializeField] private float dayVisionRange = 8f;

    [Header("Vision — night")]
    [SerializeField] private float nightVisionAngle = 45f;
    [SerializeField] private float nightVisionRange = 4f;

    [Header("Detection meter")]
    [Tooltip("How fast the meter fills when Aarav is at full visibility (1.0). Multiply by stealth.")]
    [SerializeField] private float detectionSpeed = 0.5f;
    [Tooltip("How fast the meter drains when Aarav leaves the cone.")]
    [SerializeField] private float drainSpeed = 1.0f;

    [Header("Obstacle detection")]
    [Tooltip("Layer mask for walls and buildings that block line of sight.")]
    [SerializeField] private LayerMask obstacleLayer;

    // ── Runtime state ──────────────────────────────────────
    private float _currentAngle;
    private float _currentRange;
    private float _detectionMeter;        // 0–1
    private bool  _hasTriggeredSeen;      // locked after trigger, reset by DetectionSystem

    private Transform      _player;
    private StealthComponent _stealth;

    private bool _suspicionEventFired;   // ensures SuspicionRaisedEvent fires only once per exposure

    // ── Public read ────────────────────────────────────────
    public float DetectionMeter => _detectionMeter;

    // ──────────────────────────────────────────────────────
    private void Start()
    {
        // Cache player references
        GameObject playerGO = GameObject.FindWithTag("Player");
        if (playerGO != null)
        {
            _player  = playerGO.transform;
            _stealth = playerGO.GetComponent<StealthComponent>();
        }
        else
        {
            Debug.LogWarning($"[VisionConeController] No GameObject tagged 'Player' found. " +
                             $"Villager {villagerId} will not detect.");
        }

        // Default to day values — TimeManager will correct on its first event
        SetDaytime(true);
    }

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
        // Don't re-detect while faith is paused for this villager.
        if (_hasTriggeredSeen) return;

        UpdateDetectionMeter();
    }

    // ── Core logic ─────────────────────────────────────────
    private void UpdateDetectionMeter()
    {
        if (_player == null) return;

        if (IsPlayerInVisionCone())
        {
            float visibility = _stealth != null ? _stealth.CurrentVisibility : 1f;
            _detectionMeter += detectionSpeed * visibility * Time.deltaTime;
            _detectionMeter  = Mathf.Min(_detectionMeter, 1f);

            // Publish suspicion warning at 50%
            if (_detectionMeter >= 0.5f && !_suspicionEventFired)
            {
                _suspicionEventFired = true;
                EventBus.Publish(new SuspicionRaisedEvent
                {
                    VillagerId = villagerId,
                    Level      = _detectionMeter
                });
            }

            if (_detectionMeter >= 1f)
                TriggerSeen();
        }
        else
        {
            _detectionMeter -= drainSpeed * Time.deltaTime;
            _detectionMeter  = Mathf.Max(0f, _detectionMeter);

            // Reset suspicion flag once meter drains below 50%
            if (_detectionMeter < 0.5f)
                _suspicionEventFired = false;
        }

        // Always publish meter level so spirit-sight UI can draw the arc
        EventBus.Publish(new DetectionMeterChangedEvent
        {
            VillagerId = villagerId,
            Level      = _detectionMeter
        });
    }

    private bool IsPlayerInVisionCone()
    {
        Vector2 toPlayer = (Vector2)_player.position - (Vector2)transform.position;
        float   distance  = toPlayer.magnitude;

        // Range check
        if (distance > _currentRange) return false;

        // Angle check — compare against facing direction (transform.up for top-down)
        float angle = Vector2.Angle(transform.up, toPlayer);
        if (angle > _currentAngle * 0.5f) return false;

        // Line-of-sight check — does a wall block the view?
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            toPlayer.normalized,
            distance,
            obstacleLayer
        );

        // No hit = clear line of sight
        return hit.collider == null;
    }

    private void TriggerSeen()
    {
        if (_hasTriggeredSeen) return;
        _hasTriggeredSeen = true;

        EventBus.Publish(new VillagerDetectionEvent
        {
            VillagerId   = villagerId,
            VillagerType = villagerType,
            Position     = transform.position
        });
    }

    // ── Called by DetectionSystem after faith pause expires ─
    /// <summary>Resets this cone so the villager can detect again.</summary>
    public void ResetDetection()
    {
        _hasTriggeredSeen    = false;
        _suspicionEventFired = false;
        _detectionMeter      = 0f;
    }

    // ── Time of day ────────────────────────────────────────
    private void SetDaytime(bool isDay)
    {
        _currentAngle = isDay ? dayVisionAngle  : nightVisionAngle;
        _currentRange = isDay ? dayVisionRange  : nightVisionRange;
    }

    private void OnTimeOfDayChanged(TimeOfDayChangedEvent evt)
    {
        SetDaytime(evt.IsDay);
    }

    // ── Gizmos — see the cone in the Scene view ────────────
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        float angle = Application.isPlaying ? _currentAngle : dayVisionAngle;
        float range = Application.isPlaying ? _currentRange : dayVisionRange;

        Gizmos.color = new Color(1f, 0.6f, 0f, 0.25f);

        Vector3 forward = transform.up;
        Vector3 leftBound  = Quaternion.Euler(0, 0,  angle * 0.5f) * forward;
        Vector3 rightBound = Quaternion.Euler(0, 0, -angle * 0.5f) * forward;

        Gizmos.DrawLine(transform.position, transform.position + leftBound  * range);
        Gizmos.DrawLine(transform.position, transform.position + rightBound * range);
        Gizmos.DrawWireSphere(transform.position, range * 0.05f);
    }
#endif
}
