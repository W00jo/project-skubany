using System.Collections.Generic;
using cherrydev;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BestiaryUI : MonoBehaviour
{
    public static bool IsAnyOpen { get; private set; }

    [Header("Dependencies")]
    [SerializeField] private BestiaryManager bestiaryManager;
    [SerializeField] private CameraController cameraController;

    [Header("Input")]
    [SerializeField] private Key toggleKey = Key.B;
    [SerializeField] private Key closeKey = Key.Escape;

    [Header("Panel References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform monsterListContainer;
    [SerializeField] private Button closeButton;

    [Header("Detail Column References")]
    [SerializeField] private TextMeshProUGUI monsterTitleText;
    [SerializeField] private TextMeshProUGUI monsterThresholdText;
    [SerializeField] private TextMeshProUGUI monsterDescriptionText;
    [SerializeField] private TextMeshProUGUI monsterRequirementsText;

    [Header("List Item Styling")]
    [SerializeField] private TMP_FontAsset fontAsset;
    [SerializeField] private Color itemNormalColor = new(0.14f, 0.16f, 0.20f, 1f);
    [SerializeField] private Color itemSelectedColor = new(0.26f, 0.34f, 0.44f, 1f);
    [SerializeField] private Color itemTextNormalColor = new(0.84f, 0.87f, 0.92f, 1f);
    [SerializeField] private Color itemTextSelectedColor = Color.white;

    private readonly List<EntryButtonBinding> _spawnedButtons = new();
    private MonsterData _selectedMonster;
    private bool _isOpen;

    private struct EntryButtonBinding
    {
        public MonsterData monster;
        public Button button;
        public Image background;
        public TextMeshProUGUI label;
    }

    public bool IsOpen => _isOpen;
    public MonsterData SelectedMonster => _selectedMonster;

    private void Awake()
    {
        if (bestiaryManager == null)
            bestiaryManager = BestiaryManager.Instance != null
                ? BestiaryManager.Instance
                : FindFirstObjectByType<BestiaryManager>();

        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraController>();

        if (closeButton != null)
            closeButton.onClick.AddListener(Close);

        SetOpenState(false, applyCursorAndCamera: false);
    }

    private void OnEnable()
    {
        if (bestiaryManager == null)
            bestiaryManager = BestiaryManager.Instance != null
                ? BestiaryManager.Instance
                : FindFirstObjectByType<BestiaryManager>();

        if (bestiaryManager != null)
            bestiaryManager.OnMonsterUnlocked += HandleMonsterUnlocked;
    }

    private void OnDisable()
    {
        if (bestiaryManager != null)
            bestiaryManager.OnMonsterUnlocked -= HandleMonsterUnlocked;
    }

    private void OnDestroy()
    {
        if (closeButton != null)
            closeButton.onClick.RemoveListener(Close);

        if (_isOpen)
        {
            IsAnyOpen = false;
            DialogBehaviour.InputBlocked = false;
        }
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (toggleKey != Key.None && keyboard[toggleKey].wasPressedThisFrame)
        {
            Toggle();
            return;
        }

        if (_isOpen && closeKey != Key.None && keyboard[closeKey].wasPressedThisFrame)
        {
            if (ShopModeManager.Instance != null)
                ShopModeManager.Instance.NotifyBestiaryClosedByEscape();
            Close();
        }
    }

    public void Toggle()
    {
        SetOpenState(!_isOpen, applyCursorAndCamera: true);
    }

    public void Open()
    {
        SetOpenState(true, applyCursorAndCamera: true);
    }

    public void Close()
    {
        SetOpenState(false, applyCursorAndCamera: true);
    }

    public void SelectMonster(MonsterData monster)
    {
        _selectedMonster = monster;
        RefreshDetails();
        RefreshSelectionHighlights();
    }

    private void SetOpenState(bool open, bool applyCursorAndCamera)
    {
        _isOpen = open;
        IsAnyOpen = open;
        DialogBehaviour.InputBlocked = open;

        if (panelRoot != null)
            panelRoot.SetActive(open);

        if (open)
        {
            RebuildList();
        }

        if (!applyCursorAndCamera)
            return;

        if (ShopModeManager.Instance != null)
        {
            ShopModeManager.Instance.ApplyCursorAndCameraForCurrentMode();
            return;
        }

        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraController>();

        if (cameraController != null)
            cameraController.RotationLocked = open;

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    private void HandleMonsterUnlocked(MonsterData _)
    {
        if (_isOpen)
        {
            RebuildList();
        }
    }

    public void RebuildList()
    {
        if (monsterListContainer == null)
            return;

        for (int i = monsterListContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(monsterListContainer.GetChild(i).gameObject);
        }
        _spawnedButtons.Clear();

        if (bestiaryManager == null)
            bestiaryManager = BestiaryManager.Instance != null
                ? BestiaryManager.Instance
                : FindFirstObjectByType<BestiaryManager>();

        List<MonsterData> unlocked = bestiaryManager != null
            ? bestiaryManager.GetUnlockedMonsters()
            : new List<MonsterData>();

        if (unlocked.Count == 0)
        {
            _selectedMonster = null;
            RefreshDetails();
            return;
        }

        if (_selectedMonster == null || !unlocked.Contains(_selectedMonster))
        {
            _selectedMonster = unlocked[0];
        }

        for (int i = 0; i < unlocked.Count; i++)
        {
            MonsterData entry = unlocked[i];
            CreateListButton(entry);
        }

        RefreshDetails();
        RefreshSelectionHighlights();
    }

    private void CreateListButton(MonsterData monster)
    {
        var itemGo = new GameObject($"Entry_{monster.Id}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
        itemGo.transform.SetParent(monsterListContainer, false);

        var layoutElement = itemGo.GetComponent<LayoutElement>();
        layoutElement.preferredHeight = 46f;
        layoutElement.minHeight = 46f;
        layoutElement.flexibleWidth = 1f;

        var image = itemGo.GetComponent<Image>();
        image.color = itemNormalColor;

        var button = itemGo.GetComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.12f, 1.12f, 1.15f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.9f, 1f);
        colors.selectedColor = Color.white;
        button.colors = colors;

        var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelGo.transform.SetParent(itemGo.transform, false);
        var labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(16f, 4f);
        labelRect.offsetMax = new Vector2(-12f, -4f);

        var label = labelGo.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null)
            label.font = fontAsset;
        label.text = monster.MonsterName;
        label.fontSize = 20f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.color = itemTextNormalColor;
        label.raycastTarget = false;

        MonsterData captured = monster;
        button.onClick.AddListener(() => SelectMonster(captured));

        _spawnedButtons.Add(new EntryButtonBinding
        {
            monster = monster,
            button = button,
            background = image,
            label = label
        });
    }

    private void RefreshDetails()
    {
        if (_selectedMonster == null)
        {
            if (monsterTitleText != null) monsterTitleText.text = "Brak odblokowanych wpisów";
            if (monsterThresholdText != null) monsterThresholdText.text = string.Empty;
            if (monsterDescriptionText != null) monsterDescriptionText.text = "Odblokuj potwory, aby poznać ich wymagania dotyczące przynęt.";
            if (monsterRequirementsText != null) monsterRequirementsText.text = string.Empty;
            return;
        }

        if (monsterTitleText != null)
            monsterTitleText.text = _selectedMonster.MonsterName;

        if (monsterThresholdText != null)
            monsterThresholdText.text = $"Próg akceptacji przynęty: >= {Mathf.RoundToInt(_selectedMonster.SuccessThresholdPercent)}%";

        if (monsterDescriptionText != null)
            monsterDescriptionText.text = _selectedMonster.Description;

        if (monsterRequirementsText != null)
            monsterRequirementsText.text = _selectedMonster.BuildRequirementsDisplayText();
    }

    private void RefreshSelectionHighlights()
    {
        for (int i = 0; i < _spawnedButtons.Count; i++)
        {
            var binding = _spawnedButtons[i];
            bool selected = binding.monster == _selectedMonster;
            if (binding.background != null)
                binding.background.color = selected ? itemSelectedColor : itemNormalColor;

            if (binding.label != null)
                binding.label.color = selected ? itemTextSelectedColor : itemTextNormalColor;
        }
    }
}
