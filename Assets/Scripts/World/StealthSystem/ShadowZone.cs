using UnityEngine;

/// <summary>
/// Place on any GameObject with a 2D trigger collider.
/// Position behind buildings, under trees, in alleyways.
/// When Aarav enters, tells his StealthComponent to reduce visibility.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ShadowZone : MonoBehaviour
{
    private void Awake()
    {
        // Make sure the collider is always a trigger
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        StealthComponent stealth = other.GetComponent<StealthComponent>();
        if (stealth != null)
            stealth.SetInShadow(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        StealthComponent stealth = other.GetComponent<StealthComponent>();
        if (stealth != null)
            stealth.SetInShadow(false);
    }

#if UNITY_EDITOR
    // Draw the zone in the scene view so designers can see it
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 0.2f, 0.8f, 0.15f);
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            Gizmos.DrawCube(transform.position, col.bounds.size);
    }
#endif
}
