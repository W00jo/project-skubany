using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorkshopStationController : MonoBehaviour
{
    public static bool IsBaseSelectionOpen { get; private set; }

    [Header("Workshop Rig References")]
    [SerializeField] private Camera workshopCamera;
    [SerializeField] private GameObject workshopRigRoot;
    [SerializeField] private AnimalMakerDawid animalMaker;
    [SerializeField] private GameObject workshopActionBarRoot;

    [Header("Action Bar Buttons")]
    [SerializeField] private Button changeBaseButton;
    [SerializeField] private Image currentBaseSwatchImage;
    [SerializeField] private TextMeshProUGUI currentBaseLabelText;
    [SerializeField] private Button finishAndTakeButton;
    [SerializeField] private Button returnToShopButton;
    [SerializeField] private Button bestiaryButton;

    [Header("Bait Base / Filling Selection Modal")]
    [SerializeField] private GameObject baseSelectionOverlayRoot;
    [SerializeField] private Transform baseSelectionTopRow;
    [SerializeField] private Transform baseSelectionBottomRow;
    [SerializeField] private Button baseSelectionBestiaryButton;
    [SerializeField] private Button baseSelectionSecondaryButton;
    [SerializeField] private TextMeshProUGUI baseSelectionSecondaryLabel;

    [Header("Crafted Bait Visual Settings")]
    [SerializeField] private TMP_FontAsset labelFontAsset;
    [SerializeField] private float craftedBaitMaxSize = 0.36f;

    private struct FillingCardBinding
    {
        public EBaitFilling Filling;
        public Outline BorderOutline;
        public Image CardBackground;
    }

    private readonly List<FillingCardBinding> _fillingCards = new();
    private bool _cardsBuilt;
    private bool _hasChosenBaseForCurrentProject;
    private EBaitFilling _selectedFilling = EBaitFilling.None;
    private int _craftedCounter;

    public EBaitFilling SelectedFilling => _selectedFilling;
    public bool HasChosenBaseForCurrentProject => _hasChosenBaseForCurrentProject;

    private void Awake()
    {
        if (changeBaseButton != null)
            changeBaseButton.onClick.AddListener(OpenBaseSelection);

        if (finishAndTakeButton != null)
            finishAndTakeButton.onClick.AddListener(HandleFinishAndTakeClicked);

        if (returnToShopButton != null)
            returnToShopButton.onClick.AddListener(HandleReturnClicked);

        if (bestiaryButton != null)
            bestiaryButton.onClick.AddListener(HandleBestiaryClicked);

        if (baseSelectionBestiaryButton != null)
            baseSelectionBestiaryButton.onClick.AddListener(HandleBestiaryClicked);

        if (baseSelectionSecondaryButton != null)
            baseSelectionSecondaryButton.onClick.AddListener(HandleBaseSelectionSecondaryClicked);

        BuildBaseSelectionCardsIfNeeded();
        RefreshBaseBadge();
    }

    private void OnDestroy()
    {
        IsBaseSelectionOpen = false;

        if (changeBaseButton != null)
            changeBaseButton.onClick.RemoveListener(OpenBaseSelection);

        if (finishAndTakeButton != null)
            finishAndTakeButton.onClick.RemoveListener(HandleFinishAndTakeClicked);

        if (returnToShopButton != null)
            returnToShopButton.onClick.RemoveListener(HandleReturnClicked);

        if (bestiaryButton != null)
            bestiaryButton.onClick.RemoveListener(HandleBestiaryClicked);

        if (baseSelectionBestiaryButton != null)
            baseSelectionBestiaryButton.onClick.RemoveListener(HandleBestiaryClicked);

        if (baseSelectionSecondaryButton != null)
            baseSelectionSecondaryButton.onClick.RemoveListener(HandleBaseSelectionSecondaryClicked);
    }

    public void EnsureInactiveAtStart()
    {
        IsBaseSelectionOpen = false;

        if (workshopRigRoot != null)
            workshopRigRoot.SetActive(false);

        if (workshopActionBarRoot != null)
            workshopActionBarRoot.SetActive(false);

        if (baseSelectionOverlayRoot != null)
            baseSelectionOverlayRoot.SetActive(false);

        if (workshopCamera != null)
        {
            workshopCamera.tag = "Untagged";
            workshopCamera.enabled = false;
        }
    }

    public void ActivateWorkshop()
    {
        // Tag and enable workshop camera FIRST so AnimalMaker's Camera.main lookups bind to it cleanly!
        if (workshopCamera != null)
        {
            workshopCamera.tag = "MainCamera";
            workshopCamera.enabled = true;
        }

        if (workshopRigRoot != null)
            workshopRigRoot.SetActive(true);

        if (workshopActionBarRoot != null)
            workshopActionBarRoot.SetActive(true);

        BuildBaseSelectionCardsIfNeeded();

        if (!_hasChosenBaseForCurrentProject)
        {
            OpenBaseSelection();
        }
        else
        {
            CloseBaseSelection();
            if (animalMaker != null)
                animalMaker.SetBaitFilling(_selectedFilling);
            RefreshBaseBadge();
        }
    }

    public void DeactivateWorkshopVisualsAndInput()
    {
        CloseBaseSelection();

        if (workshopRigRoot != null)
            workshopRigRoot.SetActive(false);

        if (workshopActionBarRoot != null)
            workshopActionBarRoot.SetActive(false);

        if (workshopCamera != null)
        {
            workshopCamera.tag = "Untagged";
            workshopCamera.enabled = false;
        }
    }

    public void OpenBaseSelection()
    {
        BuildBaseSelectionCardsIfNeeded();
        IsBaseSelectionOpen = true;

        if (baseSelectionOverlayRoot != null)
            baseSelectionOverlayRoot.SetActive(true);

        if (baseSelectionSecondaryLabel != null)
            baseSelectionSecondaryLabel.text = _hasChosenBaseForCurrentProject ? "Anuluj" : "Wróć do sklepu";

        RefreshCardSelectionHighlights();
    }

    public void CloseBaseSelection()
    {
        IsBaseSelectionOpen = false;

        if (baseSelectionOverlayRoot != null)
            baseSelectionOverlayRoot.SetActive(false);
    }

    public void SelectBaitFilling(EBaitFilling filling)
    {
        if (filling == EBaitFilling.None)
            return;

        _selectedFilling = filling;
        _hasChosenBaseForCurrentProject = true;

        if (animalMaker != null)
        {
            animalMaker.SetBaitFilling(filling);
        }

        RefreshBaseBadge();
        RefreshCardSelectionHighlights();
        CloseBaseSelection();

        Debug.Log($"[WorkshopStationController] Selected bait base/filling: {BaitFillingCatalog.GetPolishName(filling)} ({filling}).");
    }

    public void HandleFinishAndTakeClicked()
    {
        if (IsBaseSelectionOpen)
            return;

        if (animalMaker == null || animalMaker.RootPart == null)
        {
            Debug.LogWarning("[WorkshopStationController] AnimalMaker or RootPart is null.");
            return;
        }

        if (!_hasChosenBaseForCurrentProject || _selectedFilling == EBaitFilling.None)
        {
            OpenBaseSelection();
            return;
        }

        if (animalMaker.AttachedPartCount <= 0)
        {
            if (CommunicateManager.Instance != null)
            {
                CommunicateManager.Instance.ShowCommunicate("Dodaj przynajmniej jedną część do przynęty!", new Color(0.95f, 0.35f, 0.30f, 1f));
            }
            Debug.Log("[WorkshopStationController] Cannot finish bait without at least 1 attached part.");
            return;
        }

        var assembledParts = animalMaker.CollectAssembledParts();
        EBaitFilling craftedFilling = _selectedFilling;
        TestBaitInteractable craftedBait = BuildCraftedBaitObject(animalMaker.RootPart.gameObject, assembledParts, craftedFilling);

        // Reset workbench & base choice so the next new bait starts with the Base Selection screen!
        _hasChosenBaseForCurrentProject = false;
        _selectedFilling = EBaitFilling.None;
        animalMaker.ResetWorkspace();
        RefreshBaseBadge();

        // Return to shop in FreeRoam FIRST so Player camera/HUD are active, then place crafted bait into hand!
        if (ShopModeManager.Instance != null)
        {
            ShopModeManager.Instance.EnterFreeRoam();
        }

        if (BaitHoldController.Instance != null)
        {
            BaitHoldController.Instance.AcceptNewlyCraftedBait(craftedBait);
        }

        Debug.Log($"[WorkshopStationController] Finished crafting '{craftedBait.DisplayName}' (filling: {craftedFilling}) with {assembledParts.Count} part(s).");
    }

    public void HandleReturnClicked()
    {
        if (ShopModeManager.Instance != null)
        {
            ShopModeManager.Instance.EnterFreeRoam();
        }
    }

    private void HandleBaseSelectionSecondaryClicked()
    {
        if (_hasChosenBaseForCurrentProject)
        {
            CloseBaseSelection();
        }
        else
        {
            HandleReturnClicked();
        }
    }

    private void HandleBestiaryClicked()
    {
        var bestiaryUI = FindFirstObjectByType<BestiaryUI>();
        if (bestiaryUI != null)
        {
            bestiaryUI.Toggle();
        }
    }

    private void BuildBaseSelectionCardsIfNeeded()
    {
        if (_cardsBuilt || baseSelectionTopRow == null || baseSelectionBottomRow == null)
            return;

        ClearChildren(baseSelectionTopRow);
        ClearChildren(baseSelectionBottomRow);
        _fillingCards.Clear();

        var all = BaitFillingCatalog.AllSelectable;
        for (int i = 0; i < all.Count; i++)
        {
            Transform targetRow = i < 4 ? baseSelectionTopRow : baseSelectionBottomRow;
            CreateFillingCard(targetRow, all[i]);
        }

        _cardsBuilt = true;
        RefreshCardSelectionHighlights();
    }

    private void CreateFillingCard(Transform parentRow, BaitFillingInfo info)
    {
        var cardGo = new GameObject($"FillingCard_{info.Filling}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
        cardGo.transform.SetParent(parentRow, false);

        var le = cardGo.GetComponent<LayoutElement>();
        le.preferredWidth = 224f;
        le.minWidth = 224f;
        le.preferredHeight = 152f;
        le.minHeight = 152f;

        var cardBg = cardGo.GetComponent<Image>();
        cardBg.color = new Color(0.11f, 0.14f, 0.18f, 0.98f);

        var cardOutline = cardGo.AddComponent<Outline>();
        cardOutline.effectColor = new Color(0.28f, 0.34f, 0.42f, 0.85f);
        cardOutline.effectDistance = new Vector2(1.5f, -1.5f);

        var btn = cardGo.GetComponent<Button>();
        btn.targetGraphic = cardBg;
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.20f, 1.24f, 1.32f, 1f);
        colors.pressedColor = new Color(0.86f, 0.88f, 0.92f, 1f);
        colors.selectedColor = Color.white;
        btn.colors = colors;

        EBaitFilling capturedFilling = info.Filling;
        btn.onClick.AddListener(() => SelectBaitFilling(capturedFilling));

        // Top Color Swatch Strip (preview of torso base color!)
        var swatchGo = new GameObject("ColorSwatch", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        swatchGo.transform.SetParent(cardGo.transform, false);
        var swatchRect = swatchGo.GetComponent<RectTransform>();
        swatchRect.anchorMin = new Vector2(0f, 1f);
        swatchRect.anchorMax = new Vector2(1f, 1f);
        swatchRect.pivot = new Vector2(0.5f, 1f);
        swatchRect.offsetMin = new Vector2(12f, -46f);
        swatchRect.offsetMax = new Vector2(-12f, -12f);

        var swatchImg = swatchGo.GetComponent<Image>();
        swatchImg.color = info.TorsoColor;
        swatchImg.raycastTarget = false;

        var swatchBorder = swatchGo.AddComponent<Outline>();
        swatchBorder.effectColor = new Color(0.85f, 0.88f, 0.94f, 0.38f);
        swatchBorder.effectDistance = new Vector2(1f, -1f);

        // Filling Name
        var titleGo = new GameObject("Title", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        titleGo.transform.SetParent(cardGo.transform, false);
        var titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.offsetMin = new Vector2(12f, -80f);
        titleRect.offsetMax = new Vector2(-12f, -52f);

        var titleTmp = titleGo.GetComponent<TextMeshProUGUI>();
        if (labelFontAsset != null) titleTmp.font = labelFontAsset;
        titleTmp.text = info.PolishName;
        titleTmp.fontSize = 19f;
        titleTmp.enableAutoSizing = true;
        titleTmp.fontSizeMin = 15f;
        titleTmp.fontSizeMax = 19f;
        titleTmp.textWrappingMode = TextWrappingModes.NoWrap;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.MidlineLeft;
        titleTmp.color = new Color(0.96f, 0.95f, 0.92f, 1f);
        titleTmp.raycastTarget = false;

        // Description
        var descGo = new GameObject("Description", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        descGo.transform.SetParent(cardGo.transform, false);
        var descRect = descGo.GetComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0f, 0f);
        descRect.anchorMax = new Vector2(1f, 1f);
        descRect.offsetMin = new Vector2(12f, 10f);
        descRect.offsetMax = new Vector2(-12f, -82f);

        var descTmp = descGo.GetComponent<TextMeshProUGUI>();
        if (labelFontAsset != null) descTmp.font = labelFontAsset;
        descTmp.text = info.Description;
        descTmp.fontSize = 13.5f;
        descTmp.alignment = TextAlignmentOptions.TopLeft;
        descTmp.textWrappingMode = TextWrappingModes.Normal;
        descTmp.color = new Color(0.76f, 0.80f, 0.86f, 1f);
        descTmp.raycastTarget = false;

        _fillingCards.Add(new FillingCardBinding
        {
            Filling = info.Filling,
            BorderOutline = cardOutline,
            CardBackground = cardBg
        });
    }

    private void RefreshCardSelectionHighlights()
    {
        for (int i = 0; i < _fillingCards.Count; i++)
        {
            var c = _fillingCards[i];
            bool selected = _hasChosenBaseForCurrentProject && c.Filling == _selectedFilling;
            if (c.BorderOutline != null)
            {
                c.BorderOutline.effectColor = selected
                    ? new Color(0.95f, 0.80f, 0.36f, 1f)
                    : new Color(0.28f, 0.34f, 0.42f, 0.85f);
                c.BorderOutline.effectDistance = selected ? new Vector2(2.5f, -2.5f) : new Vector2(1.5f, -1.5f);
            }

            if (c.CardBackground != null)
            {
                c.CardBackground.color = selected
                    ? new Color(0.17f, 0.21f, 0.28f, 0.98f)
                    : new Color(0.11f, 0.14f, 0.18f, 0.98f);
            }
        }
    }

    private void RefreshBaseBadge()
    {
        BaitFillingInfo info = BaitFillingCatalog.GetInfo(_selectedFilling);

        if (currentBaseSwatchImage != null)
        {
            currentBaseSwatchImage.color = _hasChosenBaseForCurrentProject
                ? info.TorsoColor
                : new Color(0.45f, 0.48f, 0.54f, 1f);
        }

        if (currentBaseLabelText != null)
        {
            currentBaseLabelText.text = _hasChosenBaseForCurrentProject
                ? $"Baza: {info.PolishName} (Zmień)"
                : "Wybierz bazę";
        }
    }

    private TestBaitInteractable BuildCraftedBaitObject(GameObject sourceRoot, List<AnimalPartData> assembledParts, EBaitFilling filling)
    {
        _craftedCounter++;
        string displayName = GenerateBaitDisplayName(assembledParts, filling, _craftedCounter);

        int interactableLayer = LayerMask.NameToLayer("Interactable");
        if (interactableLayer < 0) interactableLayer = 6;

        var baitRoot = new GameObject($"CraftedBait_{_craftedCounter}");
        baitRoot.layer = interactableLayer;

        var box = baitRoot.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.16f, 0f);
        box.size = new Vector3(0.32f, 0.32f, 0.32f);

        // Clone the player's actual assembled 3D mascot visual (preserving colored root torso material!)
        var visualClone = Instantiate(sourceRoot);
        visualClone.name = "CraftedVisual";
        visualClone.transform.SetParent(null, false);
        visualClone.transform.position = Vector3.zero;
        visualClone.transform.rotation = Quaternion.identity;

        // Strip interactive/physics scripts & colliders from cloned visual
        foreach (var partComp in visualClone.GetComponentsInChildren<AnimalPart>(true))
            Destroy(partComp);
        foreach (var rb in visualClone.GetComponentsInChildren<Rigidbody>(true))
            Destroy(rb);
        foreach (var col in visualClone.GetComponentsInChildren<Collider>(true))
            Destroy(col);

        // Normalize visual bounds so any crafted mascot fits nicely in hand & showcase shelves
        var renderers = visualClone.GetComponentsInChildren<Renderer>(true);
        Bounds combinedBounds = new Bounds(Vector3.zero, Vector3.one * 0.25f);
        bool hasBounds = false;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null || !renderers[i].enabled) continue;
            if (!hasBounds)
            {
                combinedBounds = renderers[i].bounds;
                hasBounds = true;
            }
            else
            {
                combinedBounds.Encapsulate(renderers[i].bounds);
            }
        }

        float maxAxis = Mathf.Max(combinedBounds.size.x, combinedBounds.size.y, combinedBounds.size.z);
        float scaleFactor = maxAxis > 0.001f ? (craftedBaitMaxSize / maxAxis) : 0.25f;

        var holder = new GameObject("VisualHolder");
        holder.transform.SetParent(baitRoot.transform, false);
        holder.layer = interactableLayer;

        visualClone.transform.SetParent(holder.transform, false);
        Vector3 bottomCenterOffset = new Vector3(combinedBounds.center.x, combinedBounds.min.y, combinedBounds.center.z);
        visualClone.transform.localScale = visualClone.transform.localScale * scaleFactor;
        visualClone.transform.localPosition = -bottomCenterOffset * scaleFactor;

        SetLayerRecursively(holder.transform, interactableLayer);

        // Crisp world-space label above crafted bait when placed in Witryna
        var labelGo = new GameObject("WorldLabel");
        labelGo.transform.SetParent(baitRoot.transform, false);
        labelGo.transform.localPosition = new Vector3(0f, craftedBaitMaxSize + 0.13f, 0f);
        labelGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        var tmp = labelGo.AddComponent<TextMeshPro>();
        if (labelFontAsset != null) tmp.font = labelFontAsset;
        tmp.text = displayName;
        tmp.fontSize = 0.92f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.rectTransform.sizeDelta = new Vector2(0.75f, 0.26f);

        var interactable = baitRoot.AddComponent<TestBaitInteractable>();
        interactable.InitializeAsCrafted(displayName, assembledParts, filling, tmp);
        return interactable;
    }

    private static string GenerateBaitDisplayName(List<AnimalPartData> parts, EBaitFilling filling, int index)
    {
        var totals = new Dictionary<EAnimalSpecies, int>();
        foreach (var part in parts)
        {
            if (part == null || part.SpeciesPoints == null) continue;
            foreach (var row in part.SpeciesPoints)
            {
                if (totals.ContainsKey(row.key)) totals[row.key] += row.value;
                else totals[row.key] = row.value;
            }
        }

        string baseName;
        if (totals.Count == 0)
        {
            baseName = $"Przynęta #{index}";
        }
        else
        {
            var topSpecies = totals
                .OrderByDescending(kvp => kvp.Value)
                .Take(2)
                .Select(kvp => GetShortPolishSpecies(kvp.Key))
                .ToArray();

            baseName = string.Join("-", topSpecies);
        }

        if (filling != EBaitFilling.None)
        {
            return $"{baseName} ({BaitFillingCatalog.GetPolishName(filling)})";
        }

        return $"Przynęta: {baseName}";
    }

    private static string GetShortPolishSpecies(EAnimalSpecies species)
    {
        return species switch
        {
            EAnimalSpecies.Sheep => "Owca",
            EAnimalSpecies.Duck => "Kaczka",
            EAnimalSpecies.Goose => "Gęś",
            EAnimalSpecies.Dog => "Pies",
            EAnimalSpecies.Wolf => "Wilk",
            EAnimalSpecies.Horse => "Koń",
            EAnimalSpecies.Cow => "Krowa",
            EAnimalSpecies.Bear => "Niedźwiedź",
            EAnimalSpecies.Tiger => "Tygrys",
            EAnimalSpecies.Robot => "Robot",
            _ => species.ToString()
        };
    }

    private static void ClearChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }

    private static void SetLayerRecursively(Transform current, int layer)
    {
        current.gameObject.layer = layer;
        for (int i = 0; i < current.childCount; i++)
        {
            SetLayerRecursively(current.GetChild(i), layer);
        }
    }
}
