using UnityEngine;

[RequireComponent(typeof(Camera))]
public class IsometricCameraController : MonoBehaviour
{
    [Header("Isometric angle")]
    [Range(20f, 60f)]
    [SerializeField] private float tiltAngle = 35f;

    [Header("Follow")]
    [SerializeField] private Transform target;
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private float verticalOffset = 0f;

    [Header("Bounds")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Rect boundsRect = new Rect(-20f, -20f, 40f, 40f);

    private Vector3 offset;
    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        ApplyIsometricAngle();
    }

    void ApplyIsometricAngle()
    {
        transform.rotation = Quaternion.Euler(tiltAngle, -45f, 0f);
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = new Vector3(
            target.position.x,
            target.position.y + verticalOffset,
            target.position.z
        );

        if (useBounds)
        {
            desiredPos.x = Mathf.Clamp(desiredPos.x, boundsRect.xMin, boundsRect.xMax);
            desiredPos.y = Mathf.Clamp(desiredPos.y, boundsRect.yMin, boundsRect.yMax);
        }

        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);
    }

    public void SetTarget(Transform newTarget) => target = newTarget;

    public void SetBounds(Rect bounds)
    {
        boundsRect = bounds;
        useBounds = bounds.width > 0;
    }
}