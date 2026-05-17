using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class VillageManager : MonoBehaviour
{
    [Header("Stage definitions")]
    [SerializeField] private VillageStage[] stages;

    [Header("Current state")]
    [SerializeField] private int currentStage;
    [SerializeField] private int currentPopulation;

    [Header("Spawn points")]
    [SerializeField] private Transform[] villagerSpawnPoints;
    [SerializeField] private Transform shrineLocation;
    [SerializeField] private Transform fireLocation;

    [Header("Visual references")]
    [SerializeField] private GameObject campfireFire;
    [SerializeField] private GameObject prayerFlagsParent;
    [SerializeField] private GameObject shrineObject;

    private readonly List<VillagerController> activeVillagers = new List<VillagerController>();
    private float worshipCheckTimer = 10f;
    private float dayTimer;

    public int CurrentStage => currentStage;
    public int CurrentPopulation => currentPopulation;
    public int TargetPopulation => stages != null && currentStage < stages.Length ? stages[currentStage].targetPopulation : 30;

    public event UnityAction<int> OnStageAdvanced;
    public event UnityAction<VillagerController> OnVillagerArrived;
    public event UnityAction<VillagerController> OnVillagerLeft;
    public event UnityAction OnWorshipChanged;

    void Start()
    {
        if (stages == null || stages.Length == 0)
            BuildDefaultStages();

        currentStage = GameManager.Instance.State.villageStage;
        currentPopulation = GameManager.Instance.State.villagePopulation;

        EventBus.Subscribe<SpiritSightToggled>(OnSpiritSightToggled);
        EventBus.Subscribe<VillagerSeenEvent>(OnVillagerSeen);
        EventBus.Subscribe<VillagerFaithResumedEvent>(OnVillagerFaithResumed);
        EventBus.Subscribe<QuestCompletedEvent>(OnQuestCompleted);

        UpdateVisuals();
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<SpiritSightToggled>(OnSpiritSightToggled);
        EventBus.Unsubscribe<VillagerSeenEvent>(OnVillagerSeen);
        EventBus.Unsubscribe<VillagerFaithResumedEvent>(OnVillagerFaithResumed);
        EventBus.Unsubscribe<QuestCompletedEvent>(OnQuestCompleted);
    }

    void Update()
    {
        worshipCheckTimer -= Time.deltaTime;
        if (worshipCheckTimer <= 0f)
        {
            worshipCheckTimer = 10f;
            UpdateWorshipState();
        }
    }

    void BuildDefaultStages()
    {
        stages = new VillageStage[4];
        stages[0] = new VillageStage { stageIndex = 0, targetPopulation = 3 };
        stages[1] = new VillageStage { stageIndex = 1, targetPopulation = 10 };
        stages[2] = new VillageStage { stageIndex = 2, targetPopulation = 20 };
        stages[3] = new VillageStage { stageIndex = 3, targetPopulation = 30 };
    }

    public void TryAdvanceStage()
    {
        if (currentStage >= stages.Length) return;
        if (currentPopulation < stages[currentStage].targetPopulation) return;

        currentStage++;
        GameManager.Instance.State.villageStage = currentStage;
        GameManager.Instance.State.villagePopulation = currentPopulation;
        UpdateVisuals();
        OnStageAdvanced?.Invoke(currentStage);
        EventBus.Publish(new VillageStageAdvancedEvent(currentStage));
    }

    public void RegisterVillager(VillagerController villager)
    {
        if (villager == null || activeVillagers.Contains(villager)) return;
        activeVillagers.Add(villager);
        currentPopulation++;
        GameManager.Instance.State.villagePopulation = currentPopulation;
        OnVillagerArrived?.Invoke(villager);
    }

    public bool TrySpawnVillager(VillagerData villagerData)
    {
        if (currentStage >= stages.Length) return false;

        Transform spawnPoint = GetSpawnPoint();
        if (spawnPoint == null) return false;

        var prefab = Resources.Load<GameObject>($"Prefabs/Village/Villager_{villagerData.villagerType}");
        GameObject obj;
        if (prefab != null)
            obj = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        else
            obj = new GameObject($"Villager_{villagerData.displayName}");

        var villager = obj.GetComponent<VillagerController>();
        if (villager == null)
            villager = obj.AddComponent<VillagerController>();

        activeVillagers.Add(villager);
        currentPopulation++;
        GameManager.Instance.State.villagePopulation = currentPopulation;

        OnVillagerArrived?.Invoke(villager);
        TryAdvanceStage();
        return true;
    }

    Transform GetSpawnPoint()
    {
        if (villagerSpawnPoints == null || villagerSpawnPoints.Length == 0)
            return fireLocation;
        int idx = Random.Range(0, villagerSpawnPoints.Length);
        return villagerSpawnPoints[idx];
    }

    void UpdateVisuals()
    {
        if (stages == null) return;

        int flagsCount = currentStage switch
        {
            0 => 0,
            1 => 5,
            2 => 15,
            3 => 30,
            _ => 30
        };

        if (prayerFlagsParent != null)
        {
            prayerFlagsParent.SetActive(flagsCount > 0);
        }

        if (shrineObject != null)
            shrineObject.SetActive(currentStage >= 2);

        if (campfireFire != null)
        {
            float fireScale = currentStage switch
            {
                0 => 0.5f,
                1 => 1f,
                2 => 1.5f,
                3 => 2f,
                _ => 2f
            };
            campfireFire.transform.localScale = Vector3.one * fireScale;
        }
    }

    void UpdateWorshipState()
    {
        int activeWorship = 0;
        foreach (var v in activeVillagers)
        {
            if (!v.FaithPaused) activeWorship++;
        }

        float worshipRatio = activeWorship / (float)Mathf.Max(1, activeVillagers.Count);
        if (campfireFire != null)
        {
            var main = campfireFire.GetComponent<ParticleSystem>()?.main;
            if (main != null)
            {
                float targetEmission = worshipRatio * 50f;
                var emission = campfireFire.GetComponent<ParticleSystem>().emission;
                emission.rateOverTime = targetEmission;
            }
        }

        OnWorshipChanged?.Invoke();
    }

    void OnVillagerSeen(VillagerSeenEvent evt)
    {
        if (evt.villager.IsSkeptic)
        {
            EventBus.Publish(new SkepticInvestigatingEvent(evt.villager));
        }
        UpdateWorshipState();
    }

    void OnVillagerFaithResumed(VillagerFaithResumedEvent evt)
    {
        UpdateWorshipState();
    }

    void OnQuestCompleted(QuestCompletedEvent evt)
    {
        GameManager.Instance.ModifyFaith(5f);
    }

    void OnSpiritSightToggled(SpiritSightToggled evt)
    {
        if (prayerFlagsParent != null && evt.active)
        {
            var renderers = prayerFlagsParent.GetComponentsInChildren<SpriteRenderer>();
            foreach (var r in renderers)
            {
                r.material.SetFloat("_GlowStrength", 1f);
            }
        }
    }

    public VillagerController GetVillager(string id)
    {
        return activeVillagers.Find(v => v.VillagerId == id);
    }
}

[System.Serializable]
public class VillageStage
{
    public int stageIndex;
    public int targetPopulation;
    public int hutsBuilt;
    public bool hasShrine;
    public bool hasWell;
    public bool hasFence;
    public bool hasMarket;
}

public class VillageStageAdvancedEvent
{
    public int newStage;
    public VillageStageAdvancedEvent(int newStage) => this.newStage = newStage;
}

public class SkepticInvestigatingEvent
{
    public VillagerController skeptic;
    public SkepticInvestigatingEvent(VillagerController skeptic) => this.skeptic = skeptic;
}