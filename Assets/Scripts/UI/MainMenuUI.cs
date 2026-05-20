using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject shamanSelectionPanel;
    [SerializeField] private GameObject loadGamePanel;

    [Header("Main Menu Buttons")]
    [SerializeField] private Button btnNewGame;
    [SerializeField] private Button btnLoadGame;
    [SerializeField] private Button btnQuit;
    [SerializeField] private Button btnBackFromSelection;
    [SerializeField] private Button btnBackFromLoad;

    [Header("Shaman Selection")]
    [SerializeField] private Transform shamanListParent;
    [SerializeField] private GameObject shamanButtonPrefab;
    [SerializeField] private TextMeshProUGUI shamanNameText;
    [SerializeField] private TextMeshProUGUI shamanDescText;
    [SerializeField] private TextMeshProUGUI shamanStatsText;
    [SerializeField] private Image shamanPortraitImage;
    [SerializeField] private Button btnStartRun;

    [Header("Load Game")]
    [SerializeField] private Transform saveSlotParent;
    [SerializeField] private GameObject saveSlotPrefab;

    private ShamanData selectedShaman;
    private List<ShamanData> availableShamans;

    void Start()
    {
        btnNewGame.onClick.AddListener(OnNewGameClicked);
        btnLoadGame.onClick.AddListener(OnLoadGameClicked);
        btnQuit.onClick.AddListener(Application.Quit);
        btnBackFromSelection.onClick.AddListener(ShowMainMenu);
        btnBackFromLoad.onClick.AddListener(ShowMainMenu);
        btnStartRun.onClick.AddListener(StartSelectedShaman);

        availableShamans = GameManager.Instance.GetAvailableShamans();

        ShowMainMenu();
        PopulateShamanList();
        
        // Disable load button if no saves exist
        btnLoadGame.interactable = GameManager.Instance.HasSavedGame;
    }

    void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        shamanSelectionPanel.SetActive(false);
        loadGamePanel.SetActive(false);
    }

    void OnNewGameClicked()
    {
        mainMenuPanel.SetActive(false);
        shamanSelectionPanel.SetActive(true);
        if (availableShamans.Count > 0 && selectedShaman == null)
            SelectShaman(availableShamans[0]);
    }

    void OnLoadGameClicked()
    {
        mainMenuPanel.SetActive(false);
        loadGamePanel.SetActive(true);
        PopulateSaveSlots();
    }

    void PopulateShamanList()
    {
        foreach (Transform child in shamanListParent) Destroy(child.gameObject);

        foreach (var shaman in availableShamans)
        {
            var btnObj = Instantiate(shamanButtonPrefab, shamanListParent);
            var btn = btnObj.GetComponent<Button>();
            var txt = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null) txt.text = shaman.displayName;

            btn.onClick.AddListener(() => SelectShaman(shaman));
        }
    }

    void SelectShaman(ShamanData shaman)
    {
        selectedShaman = shaman;
        shamanNameText.text = shaman.displayName;
        shamanDescText.text = $"{shaman.region}\n{shaman.tradition}\n\n{shaman.description}\n\n<color=#e07f30><b>{shaman.specialAbilityName}</b></color>\n{shaman.specialAbilityDescription}";
        shamanStatsText.text = $"Speed: {shaman.speed}  Spells: {shaman.spells}  Faith: {shaman.faith}  Spirit: {shaman.spirit}  Stealth: {shaman.stealth}";
        
        if (shaman.portrait != null)
        {
            shamanPortraitImage.sprite = shaman.portrait;
            shamanPortraitImage.color = Color.white;
        }
        else
        {
            shamanPortraitImage.color = shaman.primaryColor;
        }
    }

    void StartSelectedShaman()
    {
        if (selectedShaman != null)
        {
            GameManager.Instance.StartNewGame(selectedShaman);
            // In a real project, we would load the game scene here
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainGameScene");
        }
    }

    void PopulateSaveSlots()
    {
        foreach (Transform child in saveSlotParent) Destroy(child.gameObject);

        for (int i = 0; i < GameManager.Instance.SaveManager.MaxSlots; i++)
        {
            int slotIndex = i;
            var slotObj = Instantiate(saveSlotPrefab, saveSlotParent);
            var btn = slotObj.GetComponent<Button>();
            var txt = slotObj.GetComponentInChildren<TextMeshProUGUI>();

            if (GameManager.Instance.SaveManager.HasSavedGame(slotIndex))
            {
                txt.text = $"Save Slot {slotIndex + 1}";
                btn.onClick.AddListener(() => LoadSaveSlot(slotIndex));
            }
            else
            {
                txt.text = $"Slot {slotIndex + 1} (Empty)";
                btn.interactable = false;
            }
        }
    }

    void LoadSaveSlot(int slotIndex)
    {
        GameManager.Instance.SaveManager.CurrentSlot = slotIndex;
        GameManager.Instance.LoadGame();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainGameScene");
    }
}
