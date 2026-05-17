using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpellForgeUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject fragmentPanel;
    [SerializeField] private GameObject spellsPanel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private GameObject hintPanel;

    [Header("Fragment list")]
    [SerializeField] private Transform fragmentListParent;
    [SerializeField] private GameObject fragmentButtonPrefab;

    [Header("Selected")]
    [SerializeField] private Transform selectedFragmentsParent;
    [SerializeField] private TextMeshProUGUI selectedText;

    [Header("Forge")]
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Button forgeButton;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Image resultColorIndicator;
    [SerializeField] private TextMeshProUGUI hintText;

    [Header("Tabs")]
    [SerializeField] private Button fragmentTabButton;
    [SerializeField] private Button spellsTabButton;

    private readonly List<string> selectedFragments = new List<string>();
    private SpellForgeManager forgeManager;
    private bool isOpen;

    void Awake()
    {
        forgeManager = FindObjectOfType<SpellForgeManager>();
        gameObject.SetActive(false);
    }

    void Start()
    {
        forgeButton.onClick.AddListener(AttemptForge);
        fragmentTabButton.onClick.AddListener(() => ShowTab(fragmentPanel));
        spellsTabButton.onClick.AddListener(() => ShowTab(spellsPanel));

        EventBus.Subscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<SpiritSightToggled>(OnSpiritSightToggled);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && GameManager.Instance.State.forgeUnlocked)
        {
            Toggle();
        }
    }

    public void Toggle()
    {
        if (isOpen) Close();
        else Open();
    }

    public void Open()
    {
        if (!GameManager.Instance.State.forgeUnlocked) return;

        isOpen = true;
        gameObject.SetActive(true);
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        RefreshFragmentList();
        ShowTab(fragmentPanel);
        resultPanel.SetActive(false);
    }

    public void Close()
    {
        isOpen = false;
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        selectedFragments.Clear();
        gameObject.SetActive(false);
    }

    void ShowTab(GameObject tab)
    {
        fragmentPanel.SetActive(tab == fragmentPanel);
        spellsPanel.SetActive(tab == spellsPanel);
    }

    void RefreshFragmentList()
    {
        foreach (Transform child in fragmentListParent)
            Destroy(child.gameObject);

        var fragments = forgeManager.GetKnownFragments();
        foreach (var fragmentId in fragments)
        {
            var btn = Instantiate(fragmentButtonPrefab, fragmentListParent);
            var label = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = fragmentId;

            var button = btn.GetComponent<Button>();
            button.onClick.AddListener(() => SelectFragment(fragmentId));

            bool isSelected = selectedFragments.Contains(fragmentId);
            btn.GetComponent<Image>().color = isSelected
                ? new Color(0.3f, 0.6f, 0.3f)
                : Color.white;
        }
    }

    void SelectFragment(string fragmentId)
    {
        if (selectedFragments.Contains(fragmentId))
        {
            selectedFragments.Remove(fragmentId);
        }
        else if (selectedFragments.Count < 3)
        {
            selectedFragments.Add(fragmentId);
        }

        UpdateSelectedDisplay();
        RefreshFragmentList();
        UpdateHint();
    }

    void UpdateSelectedDisplay()
    {
        if (selectedFragments.Count == 0)
        {
            selectedText.text = "Select fragments to experiment...";
        }
        else
        {
            selectedText.text = string.Join(" + ", selectedFragments);
        }

        float cost = forgeManager.GetType().GetMethod("TryForge",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            != null ? GameManager.Config.forgeBaseCost + selectedFragments.Count * 5f : 0f;

        costText.text = $"Cost: {Mathf.RoundToInt(cost)} Spirit Power";
    }

    void UpdateHint()
    {
        if (selectedFragments.Count < 2)
        {
            hintText.text = "Select at least 2 fragments to experiment...";
            return;
        }

        var rule = forgeManager.FindMatchingRule(selectedFragments.ToArray());
        if (rule != null)
        {
            hintText.text = "The fragments feel like they want to combine...";
        }
        else
        {
            hintText.text = "The fragments resist each other. Experimentation may still teach something.";
        }
    }

    void AttemptForge()
    {
        if (selectedFragments.Count < 2) return;

        resultPanel.SetActive(true);
        var result = forgeManager.TryForge(selectedFragments.ToArray());

        switch (result.outcome)
        {
            case ForgeOutcome.FullSuccess:
                ShowResult($"Spell discovered: {result.spell.displayName}!", Color.green);
                selectedFragments.Clear();
                break;
            case ForgeOutcome.PartialSuccess:
                ShowResult($"Partial success: {result.spell.displayName} (weakened)", Color.yellow);
                selectedFragments.Clear();
                break;
            case ForgeOutcome.Failure:
                ShowResult($"Experiment failed. {result.spiritReturned:F0} spirit power returned. Hint: {result.hintFragment}",
                    Color.gray);
                break;
            case ForgeOutcome.InsufficientPower:
                ShowResult($"Not enough Spirit Power. Need {result.cost:F0}.", Color.red);
                break;
            case ForgeOutcome.NoRecipeMatch:
                ShowResult("These fragments don't combine. Keep experimenting...", Color.gray);
                break;
        }

        RefreshFragmentList();
        UpdateSelectedDisplay();
    }

    void ShowResult(string text, Color color)
    {
        resultText.text = text;
        resultColorIndicator.color = color;
    }

    void OnSpiritSightToggled(SpiritSightToggled evt)
    {
        if (isOpen && evt.active)
            Close();
    }
}