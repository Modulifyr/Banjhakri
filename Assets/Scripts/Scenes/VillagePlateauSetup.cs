using UnityEngine;
using UnityEngine.SceneManagement;

public class VillagePlateauSetup : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform playerSpawn;

    [Header("Village")]
    [SerializeField] private VillageManager villageManager;
    [SerializeField] private GameObject mayaPrefab;

    [Header("World zones")]
    [SerializeField] private ForestEntrance[] forestEntrances;

    [Header("Time")]
    [SerializeField] private float startingTimeOfDay = 18f;

    void Start()
    {
        SetupPlayer();
        SetupVillage();
        SetupTime();
        SetupWorld();
    }

    void SetupPlayer()
    {
        var player = FindAnyObjectByType<PlayerController>();
        if (player == null) return;

        if (playerSpawn != null)
            player.transform.position = playerSpawn.position;

        var cam = FindAnyObjectByType<IsometricCameraController>();
        if (cam != null) cam.SetTarget(player.transform);
    }

    void SetupVillage()
    {
        if (villageManager == null)
            villageManager = FindAnyObjectByType<VillageManager>();

        if (villageManager == null)
        {
            var go = new GameObject("VillageManager");
            villageManager = go.AddComponent<VillageManager>();
        }

        if (GameManager.Instance.State.villageStage == 0)
        {
            GameManager.Instance.State.villageStage = 1;
            GameManager.Instance.State.villagePopulation = 0;
        }

        if (mayaPrefab != null && GameManager.Instance.State.villagePopulation == 0)
        {
            SpawnMaya();
        }
    }

    void SpawnMaya()
    {
        Transform spawnPoint = GetSpawnPoint("Maya");
        if (spawnPoint == null) spawnPoint = transform;

        var maya = Instantiate(mayaPrefab, spawnPoint.position, Quaternion.identity);

        var villager = maya.GetComponent<VillagerController>();
        if (villager != null && villageManager != null)
        {
            villageManager.RegisterVillager(villager);
        }
    }

    Transform GetSpawnPoint(string name)
    {
        var spawns = FindObjectsByType<Transform>();
        foreach (var s in spawns)
        {
            if (s.name.Contains(name)) return s;
        }
        return null;
    }

    void SetupTime()
    {
        GameManager.Instance.State.timeOfDay = startingTimeOfDay;
        var timeManager = FindAnyObjectByType<TimeManager>();
        if (timeManager != null)
            timeManager.SetTime(startingTimeOfDay);
    }

    void SetupWorld()
    {
        if (forestEntrances == null || forestEntrances.Length == 0)
            forestEntrances = FindObjectsByType<ForestEntrance>();
    }

    public void BootstrapScene()
    {
        if (villageManager == null)
            villageManager = FindAnyObjectByType<VillageManager>();

        if (villageManager == null)
        {
            var go = new GameObject("VillageManager");
            villageManager = go.AddComponent<VillageManager>();
        }

        SetupVillage();
        SetupTime();
        SetupWorld();
    }

    public void OnForestEntranceTriggered(ForestEntrance entrance)
    {
        if (entrance.requiresSpiritSight && !GameManager.Instance.State.spiritSightUnlocked)
            return;

        GameManager.Instance.Save();

        if (!string.IsNullOrEmpty(entrance.targetScene))
            SceneController.Instance.TransitionToScene(entrance.targetScene);
    }
}