using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class VillagerController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private VillagerData data;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer auraRenderer;
    [SerializeField] private GameObject worshipIndicator;
    [SerializeField] private ParticleSystem worshipParticles;

    [Header("Seen mechanic")]
    [SerializeField] private bool isSkeptic;
    [SerializeField] private bool isMaya;

    private SpriteRenderer[] allRenderers;
    private float worshipTimer;
    private bool faithPaused;
    private float faithPauseTimer;
    private float currentAuraPulse;
    private bool playerNearby;
    private bool wasSeenThisSession;

    public string VillagerId => data?.villagerId ?? "";
    public VillagerData Data => data;
    public bool FaithPaused => faithPaused;
    public bool IsSkeptic => isSkeptic;
    public bool IsMaya => isMaya;
    public bool WasSeenThisSession => wasSeenThisSession;

    public event System.Action<VillagerController> OnSeenByPlayer;
    public event System.Action<VillagerController> OnFaithResumed;

    void Awake()
    {
        allRenderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void Start()
    {
        worshipTimer = data?.worshipInterval ?? 60f;

        if (data != null)
            SetAuraState(GetAuraState());

        EventBus.Subscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void Update()
    {
        if (faithPaused)
        {
            faithPauseTimer -= Time.deltaTime;
            if (faithPauseTimer <= 0f)
            {
                ResumeFaith();
            }
        }
        else
        {
            worshipTimer -= Time.deltaTime;
            if (worshipTimer <= 0f)
            {
                ProduceWorship();
                worshipTimer = data?.worshipInterval ?? 60f;
            }
        }

        AuraPulse();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    void ProduceWorship()
    {
        if (data == null || faithPaused) return;
        GameManager.Instance.ModifyFaith(data.faithPerContribution);

        if (worshipParticles != null)
            worshipParticles.Emit(5);
    }

    public void MarkAsSeen()
    {
        if (wasSeenThisSession) return;
        wasSeenThisSession = true;

        faithPaused = true;
        faithPauseTimer = GameManager.Config.faithRecoveryTime;
        GameManager.Instance.MarkVillagerSeen(VillagerId);

        if (isSkeptic)
            GameManager.Instance.State.skepticInvestigating = true;

        if (isMaya)
            EventBus.Publish(new MayaSawAaravEvent(this));

        EventBus.Publish(new VillagerSeenEvent(this));
        OnSeenByPlayer?.Invoke(this);
    }

    void ResumeFaith()
    {
        faithPaused = false;
        GameManager.Instance.RecoverVillagerFaith(VillagerId);
        EventBus.Publish(new VillagerFaithResumedEvent(this));
        OnFaithResumed?.Invoke(this);
    }

    AuraState GetAuraState()
    {
        if (isSkeptic && GameManager.Instance.State.skepticInvestigating)
            return AuraState.Dark;
        if (faithPaused)
            return AuraState.Cold;
        return AuraState.Warm;
    }

    public void SetAuraState(AuraState state)
    {
        if (data == null || auraRenderer == null) return;

        switch (state)
        {
            case AuraState.Warm:
                auraRenderer.color = data.auraColorWarm;
                break;
            case AuraState.Cold:
                auraRenderer.color = data.auraColorCold;
                break;
            case AuraState.Dark:
                auraRenderer.color = data.auraColorDark;
                break;
        }

        if (worshipIndicator != null)
            worshipIndicator.SetActive(state == AuraState.Warm);
    }

    void AuraPulse()
    {
        if (auraRenderer == null || !auraRenderer.gameObject.activeSelf) return;
        currentAuraPulse += Time.deltaTime * 2f;
        float alpha = 0.3f + Mathf.Sin(currentAuraPulse) * 0.15f;
        Color c = auraRenderer.color;
        c.a = alpha;
        auraRenderer.color = c;
    }

    void OnSpiritSightToggled(SpiritSightToggled evt)
    {
        if (worshipParticles != null)
            worshipParticles.gameObject.SetActive(evt.active);
    }

    public enum AuraState
    {
        Warm,
        Cold,
        Dark
    }
}

public class VillagerSeenEvent
{
    public VillagerController villager;
    public VillagerSeenEvent(VillagerController villager) => this.villager = villager;
}

public class VillagerFaithResumedEvent
{
    public VillagerController villager;
    public VillagerFaithResumedEvent(VillagerController villager) => this.villager = villager;
}

public class MayaSawAaravEvent
{
    public VillagerController maya;
    public MayaSawAaravEvent(VillagerController maya) => this.maya = maya;
}