using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SceneAutoSetup : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private bool autoCreatePlayer = true;
    [SerializeField] private GameObject playerPrefab;

    [Header("Camera")]
    [SerializeField] private bool autoSetupCamera = true;

    [Header("Managers")]
    [SerializeField] private bool autoCreateManagers = false;

    [Header("Ground plane")]
    [SerializeField] private bool autoCreateGround = true;
    [SerializeField] private Color groundColor = new Color(0.2f, 0.25f, 0.18f);
    [SerializeField] private Vector2 groundSize = new Vector2(50f, 50f);

    void Awake()
    {
        if (autoCreateManagers)
        {
            EnsureManagersExist();
        }

        if (autoSetupCamera)
        {
            SetupIsometricCamera();
        }

        if (autoCreatePlayer)
        {
            EnsurePlayerExists();
        }

        if (autoCreateGround)
        {
            EnsureGroundExists();
        }
    }

    void EnsureManagersExist()
    {
        if (GameManager.Instance == null)
        {
            var go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

        if (FindAnyObjectByType<SceneController>() == null)
        {
            var sc = new GameObject("SceneController");
            sc.AddComponent<SceneController>();
        }

        if (FindAnyObjectByType<DialogueManager>() == null)
        {
            var dm = new GameObject("DialogueManager");
            dm.AddComponent<DialogueManager>();
        }
    }

    void SetupIsometricCamera()
    {
        var cam = GetComponent<Camera>();
        cam.orthographic = false;
        cam.transform.rotation = Quaternion.Euler(35f, -45f, 0f);
        cam.fieldOfView = 60f;

        var iso = cam.GetComponent<IsometricCameraController>();
        if (iso == null)
            cam.gameObject.AddComponent<IsometricCameraController>();

        if (autoCreatePlayer)
        {
            var player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                iso.SetTarget(player.transform);
        }
    }

    void EnsurePlayerExists()
    {
        if (FindAnyObjectByType<PlayerController>() != null) return;

        GameObject player;
        if (playerPrefab != null)
            player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        else
            player = CreateDefaultPlayer();

        var cam = FindAnyObjectByType<IsometricCameraController>();
        if (cam != null) cam.SetTarget(player.transform);
    }

    GameObject CreateDefaultPlayer()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Player_Aarav";
        go.transform.position = Vector3.zero;
        go.layer = LayerMask.NameToLayer("Default");

        go.AddComponent<Rigidbody2D>().gravityScale = 0f;
        go.AddComponent<PlayerController>();
        go.AddComponent<PlayerInputHandler>();
        go.AddComponent<InteractionSystem>();
        go.AddComponent<SpellCaster>();

        return go;
    }

    void EnsureGroundExists()
    {
        if (FindAnyObjectByType<Collider2D>() != null) return;

        var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = "Ground";
        go.transform.position = Vector3.zero;
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        go.transform.localScale = new Vector3(groundSize.x, groundSize.y, 1f);

        var rend = go.GetComponent<Renderer>();
        if (rend != null)
            rend.material.color = groundColor;
    }
}