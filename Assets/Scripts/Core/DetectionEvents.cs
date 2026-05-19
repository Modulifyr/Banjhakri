// ============================================================
// DetectionSystem Events
// Add these to your existing event definitions file.
// Keep them consistent with your other event structs.
// ============================================================

using UnityEngine;

// ── Enums ────────────────────────────────────────────────────

/// <summary>
/// Identifies which special handling a villager gets when seen.
/// Set this in the Inspector on each VisionConeController.
/// </summary>
public enum DetectionVillagerType
{
    Normal,   // Standard — faith pauses, then recovers
    Maya,     // Special — triggers MayaSeenEvent story moment
    Skeptic   // Special — triggers investigation side-quest
}

// ── Detection events ─────────────────────────────────────────

/// <summary>
/// Fired by VisionConeController when a villager's detection meter hits 1.0.
/// DetectionSystem subscribes and handles the consequence.
/// </summary>
public struct VillagerDetectionEvent
{
    public string              VillagerId;
    public DetectionVillagerType VillagerType;
    public Vector3             Position;
}

/// <summary>
/// Fired by DetectionSystem after a normal villager's faith pause expires.
/// VillageManager and UI subscribe to resume faith from this villager.
/// </summary>
public struct VillagerDetectionFaithResumedEvent
{
    public string VillagerId;
}

/// <summary>
/// Fired every frame by VisionConeController while a villager's meter is > 0.
/// Used by the spirit-sight UI to draw the detection arc above each villager.
/// Note: this fires frequently — keep subscribers lightweight.
/// </summary>
public struct DetectionMeterChangedEvent
{
    public string VillagerId;
    public float  Level; // 0.0 – 1.0
}

/// <summary>
/// Fired ONCE by VisionConeController when the meter crosses 0.5.
/// This is the player's warning signal — "someone is noticing you."
/// Reset when the meter drops back below 0.5.
/// </summary>
public struct SuspicionRaisedEvent
{
    public string VillagerId;
    public float  Level; // will be 0.5–1.0
}

/// <summary>
/// Fired by DetectionSystem when 3+ villagers see Aarav within the crisis window.
/// VillageManager responds by dropping village-wide faith and triggering
/// the "some villagers want to leave" behaviour.
/// </summary>
public struct VillageCrisisEvent
{
    public int VillagerCount;
}

/// <summary>
/// Fired instead of a standard VillagerSeenEvent when Maya specifically sees Aarav.
/// DialogueManager subscribes to trigger the scripted half-knower story moment.
/// No faith pause — Maya's faith transforms, it doesn't stop.
/// </summary>
public struct MayaDetectionSeenEvent { }

/// <summary>
/// Fired by DetectionSystem when skeptic villager sees Aarav.
/// Triggers investigation side-quest.
/// </summary>
public struct SkepticDetectionInvestigatingEvent { }

/// <summary>
/// Fired by TimeManager when the day/night cycle transitions.
/// VisionConeController subscribes to adjust range and angle.
/// StealthComponent subscribes to adjust base visibility.
/// </summary>
public struct TimeOfDayChangedEvent
{
    public bool  IsDay;
    public float TimeValue; // 0.0 = midnight, 0.5 = noon, 1.0 = midnight again
}
