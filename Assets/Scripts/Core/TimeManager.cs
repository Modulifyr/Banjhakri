using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [Header("Day/Night cycle")]
    [SerializeField] private bool useDayNightCycle = true;
    [SerializeField] private float hoursPerRealSecond = 0.5f;
    [SerializeField] private Gradient nightColor;
    [SerializeField] private Gradient dayColor;

    [Header("Lighting")]
    [SerializeField] private Light directionalLight;
    [SerializeField] private float maxLightIntensity = 1f;

    private float currentTime;
    private float dayDuration => 24f / hoursPerRealSecond;
    private bool _lastWasDay;

    public float TimeOfDay => currentTime;
    public bool IsNight => currentTime < 6f || currentTime > 19f;

    void Start()
    {
        currentTime = GameManager.Instance.State.timeOfDay;
        _lastWasDay = !IsNight;
        EventBus.Subscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void Update()
    {
        if (!useDayNightCycle) return;

        currentTime += Time.deltaTime * hoursPerRealSecond;
        if (currentTime >= 24f)
        {
            currentTime -= 24f;
            GameManager.Instance.State.daysPassed++;
        }

        GameManager.Instance.State.timeOfDay = currentTime;
        
        bool isDay = !IsNight;
        if (isDay != _lastWasDay)
        {
            _lastWasDay = isDay;
            EventBus.Publish(new TimeOfDayChangedEvent
            {
                IsDay = isDay,
                TimeValue = currentTime / 24f
            });
        }

        UpdateLighting();
    }

    void UpdateLighting()
    {
        float t = GetSunPosition();
        if (directionalLight != null)
        {
            directionalLight.color = Color.Lerp(
                nightColor.Evaluate(t),
                dayColor.Evaluate(t),
                t
            );
            directionalLight.intensity = Mathf.Lerp(0.2f, maxLightIntensity, t);
            directionalLight.transform.rotation = Quaternion.Euler(
                Mathf.Lerp(-30f, 60f, t),
                -45f,
                0f
            );
        }
    }

    float GetSunPosition()
    {
        if (currentTime < 6f) return 0f;
        if (currentTime > 18f) return 1f;
        return (currentTime - 6f) / 12f;
    }

    void OnSpiritSightToggled(SpiritSightToggled evt)
    {
        useDayNightCycle = !evt.active;
    }

    public void SetTime(float hour)
    {
        currentTime = Mathf.Clamp(hour, 0f, 24f);
    }

    public float GetTimeDifference(float from, float to)
    {
        if (to >= from) return to - from;
        return (24f - from) + to;
    }
}