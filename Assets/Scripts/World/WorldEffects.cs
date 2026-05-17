using UnityEngine;
using UnityEngine.Rendering;

public class WorldEffects : MonoBehaviour
{
    [Header("Spirit Sight Overlay")]
    [SerializeField] private Volume spiritSightVolume;
    [SerializeField] private SpriteRenderer[] spiritSightLayers;
    [SerializeField] private SpriteRenderer[] normalSpiritSprites;

    [Header("Color adjustment")]
    [SerializeField] private Color normalAmbient = new Color(0.21f, 0.23f, 0.26f, 1f);
    [SerializeField] private Color spiritAmbient = new Color(0.1f, 0.3f, 0.2f, 1f);
    [SerializeField] private Camera mainCamera;

    private ColorAdjustments colorAdjustments;
    private bool spiritSightActive;

    void Start()
    {
        EventBus.Subscribe<SpiritSightToggled>(OnSpiritSightToggled);

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (spiritSightVolume != null)
            spiritSightVolume.weight = 0f;
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void OnSpiritSightToggled(SpiritSightToggled evt)
    {
        spiritSightActive = evt.active;
        ApplySpiritSightEffect(evt.active);
    }

    void ApplySpiritSightEffect(bool active)
    {
        if (spiritSightVolume != null)
        {
            if (active)
                spiritSightVolume.weight = Mathf.Lerp(spiritSightVolume.weight, 1f, 0.3f);
            else
                spiritSightVolume.weight = Mathf.Lerp(spiritSightVolume.weight, 0f, 0.3f);
        }

        foreach (var sr in normalSpiritSprites)
        {
            if (sr != null) sr.gameObject.SetActive(!active);
        }

        foreach (var sr in spiritSightLayers)
        {
            if (sr != null) sr.gameObject.SetActive(active);
        }

        if (mainCamera != null)
        {
            if (active)
                mainCamera.backgroundColor = spiritAmbient;
            else
                mainCamera.backgroundColor = normalAmbient;
        }
    }

    public void TriggerWorldShake(float intensity, float duration)
    {
        StartCoroutine(WorldShakeRoutine(intensity, duration));
    }

    System.Collections.IEnumerator WorldShakeRoutine(float intensity, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * intensity;
            float y = Random.Range(-1f, 1f) * intensity;
            if (mainCamera != null)
                mainCamera.transform.position += new Vector3(x, y, 0f) * Time.deltaTime;
            elapsed += Time.deltaTime;
            intensity *= 0.95f;
            yield return null;
        }
    }
}