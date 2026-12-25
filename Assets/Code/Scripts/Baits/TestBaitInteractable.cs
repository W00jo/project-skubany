using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TestBaitInteractable : MonoBehaviour, IInteractable, IInteractablePrompt, IBaitStatsProvider
{
    [Header("Bait Definition")]
    [SerializeField] private BaitData baitData;

    [Header("Hand Presentation")]
    [SerializeField] private Vector3 heldLocalPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 heldLocalEulerAngles = new(0f, 35f, 0f);
    [SerializeField] private float heldLocalScaleMultiplier = 0.65f;

    [Header("Optional World Label")]
    [SerializeField] private TextMeshPro worldLabel;

    private Transform _homeParent;
    private Vector3 _homeLocalPosition;
    private Quaternion _homeLocalRotation;
    private Vector3 _homeLocalScale;
    private bool _homeCaptured;

    private Collider[] _colliders;
    private readonly Dictionary<Transform, int> _originalLayers = new();

    private bool _isHeld;
    private bool _isRespawning;
    private bool _isCraftedRuntime;
    private string _runtimeDisplayName;
    private EBaitFilling _runtimeFilling = EBaitFilling.None;
    private readonly List<AnimalPartData> _runtimeParts = new();
    private BaitShowcase _currentShowcase;
    private int _currentShowcaseSlot = -1;

    public BaitData BaitData => baitData;
    public bool IsCraftedDisposable => _isCraftedRuntime;
    public EBaitFilling Filling => _isCraftedRuntime ? _runtimeFilling : (baitData != null ? baitData.Filling : EBaitFilling.None);
    public BaitShowcase CurrentShowcase => _currentShowcase;
    public int CurrentShowcaseSlot => _currentShowcaseSlot;

    public string DisplayName
    {
        get
        {
            if (_isCraftedRuntime && !string.IsNullOrWhiteSpace(_runtimeDisplayName))
                return _runtimeDisplayName;

            return baitData != null ? baitData.DisplayName : name;
        }
    }

    public bool IsHeld => _isHeld;
    public bool IsRespawning => _isRespawning;

    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Pickable;

    public bool CanInteract => !_isHeld &&
                               !_isRespawning &&
                               !BestiaryUI.IsAnyOpen &&
                               (ShopModeManager.Instance == null ||
                                ShopModeManager.Instance.CurrentMode == ShopGameplayMode.FreeRoam ||
                                ShopModeManager.Instance.CurrentMode == ShopGameplayMode.CounterStation);

    public string PromptText
    {
        get
        {
            bool playerHoldingAnother = BaitHoldController.Instance != null &&
                                        BaitHoldController.Instance.HasHeldBait &&
                                        BaitHoldController.Instance.HeldBait != this;

            return playerHoldingAnother
                ? $"[E] Zamień na: {DisplayName}"
                : $"[E] Podnieś: {DisplayName}";
        }
    }

    private void Awake()
    {
        CaptureHomeTransform();
        CacheCollidersAndLayers();
        RefreshWorldLabel();
    }

    public void CaptureHomeTransform()
    {
        if (_homeCaptured)
            return;

        _homeParent = transform.parent;
        _homeLocalPosition = transform.localPosition;
        _homeLocalRotation = transform.localRotation;
        _homeLocalScale = transform.localScale;
        _homeCaptured = true;
    }

    public void InitializeAsCrafted(string displayName, IEnumerable<AnimalPartData> parts, EBaitFilling filling = EBaitFilling.None, TextMeshPro label = null)
    {
        _isCraftedRuntime = true;
        _runtimeDisplayName = string.IsNullOrWhiteSpace(displayName) ? "Własna przynęta" : displayName;
        _runtimeFilling = filling;
        _runtimeParts.Clear();
        if (parts != null)
        {
            foreach (var p in parts)
            {
                if (p != null)
                    _runtimeParts.Add(p);
            }
        }

        if (label != null)
            worldLabel = label;

        heldLocalPositionOffset = new Vector3(0.06f, -0.16f, 0f);
        heldLocalEulerAngles = new Vector3(0f, 145f, 0f);
        heldLocalScaleMultiplier = 0.95f;

        _originalLayers.Clear();
        _colliders = null;
        CacheCollidersAndLayers();
        RefreshWorldLabel();
    }

    public void AssignToShowcaseSlot(BaitShowcase showcase, int slotIndex, Transform slotTransform)
    {
        _currentShowcase = showcase;
        _currentShowcaseSlot = slotIndex;
        _isHeld = false;
        _isRespawning = false;

        RestoreOriginalLayers();
        _homeParent = slotTransform;
        _homeLocalPosition = Vector3.zero;
        _homeLocalRotation = Quaternion.identity;
        _homeLocalScale = Vector3.one;
        _homeCaptured = true;

        transform.SetParent(slotTransform, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        gameObject.SetActive(true);
        SetCollidersEnabled(true);

        if (worldLabel != null)
        {
            worldLabel.gameObject.SetActive(true);
            RefreshWorldLabel();
        }
    }

    public void ClearShowcaseAssignment()
    {
        _currentShowcase = null;
        _currentShowcaseSlot = -1;
    }

    public Dictionary<EAnimalSpecies, int> GetSpeciesPoints()
    {
        if (_isCraftedRuntime)
        {
            var totals = new Dictionary<EAnimalSpecies, int>();
            for (int i = 0; i < _runtimeParts.Count; i++)
            {
                var part = _runtimeParts[i];
                if (part == null || part.SpeciesPoints == null)
                    continue;

                foreach (var row in part.SpeciesPoints)
                {
                    if (totals.ContainsKey(row.key))
                        totals[row.key] += row.value;
                    else
                        totals[row.key] = row.value;
                }
            }
            return totals;
        }

        return baitData != null
            ? baitData.GetSpeciesPoints()
            : new Dictionary<EAnimalSpecies, int>();
    }

    public Dictionary<EPartCategory, int> GetPartCategoryCounts()
    {
        if (_isCraftedRuntime)
        {
            var counts = new Dictionary<EPartCategory, int>();
            for (int i = 0; i < _runtimeParts.Count; i++)
            {
                var part = _runtimeParts[i];
                if (part == null) continue;

                if (counts.ContainsKey(part.Category))
                    counts[part.Category]++;
                else
                    counts[part.Category] = 1;
            }
            return counts;
        }

        return baitData != null
            ? baitData.GetPartCategoryCounts()
            : new Dictionary<EPartCategory, int>();
    }

    public void BeginInteraction(InteractionContext context)
    {
        if (!CanInteract)
            return;

        BaitHoldController holdController = null;
        if (context.Player != null)
        {
            holdController = context.Player.GetComponent<BaitHoldController>();
        }

        if (holdController == null)
        {
            holdController = BaitHoldController.Instance;
        }

        if (holdController == null)
        {
            Debug.LogWarning($"[TestBaitInteractable] No BaitHoldController found to pick up '{DisplayName}'.");
            return;
        }

        holdController.PickUpBait(this);
    }

    public void InteractionUpdate(InteractionContext context)
    {
    }

    public void EndInteraction()
    {
    }

    public void OnPickedUp(Transform holdAnchor, int heldLayer)
    {
        CaptureHomeTransform();
        CacheCollidersAndLayers();

        _isHeld = true;
        _isRespawning = false;

        SetCollidersEnabled(false);
        if (worldLabel != null)
            worldLabel.gameObject.SetActive(false);

        gameObject.SetActive(true);
        transform.SetParent(holdAnchor, false);
        transform.localPosition = heldLocalPositionOffset;
        transform.localRotation = Quaternion.Euler(heldLocalEulerAngles);
        transform.localScale = _homeLocalScale * heldLocalScaleMultiplier;

        if (heldLayer >= 0)
        {
            SetLayerRecursively(transform, heldLayer);
        }
    }

    public void PrepareForDelayedRespawn()
    {
        CaptureHomeTransform();
        CacheCollidersAndLayers();

        _isHeld = false;
        _isRespawning = true;

        RestoreOriginalLayers();
        SetCollidersEnabled(false);

        transform.SetParent(_homeParent, false);
        transform.localPosition = _homeLocalPosition;
        transform.localRotation = _homeLocalRotation;
        transform.localScale = _homeLocalScale;

        gameObject.SetActive(false);
    }

    public void ReturnToHomeImmediate()
    {
        CaptureHomeTransform();
        CacheCollidersAndLayers();

        _isHeld = false;
        _isRespawning = false;

        RestoreOriginalLayers();

        transform.SetParent(_homeParent, false);
        transform.localPosition = _homeLocalPosition;
        transform.localRotation = _homeLocalRotation;
        transform.localScale = _homeLocalScale;

        gameObject.SetActive(true);
        SetCollidersEnabled(true);

        if (worldLabel != null)
        {
            worldLabel.gameObject.SetActive(true);
            RefreshWorldLabel();
        }
    }

    private void RefreshWorldLabel()
    {
        if (worldLabel != null)
        {
            worldLabel.text = DisplayName;
        }
    }

    private void CacheCollidersAndLayers()
    {
        if (_colliders == null)
        {
            _colliders = GetComponentsInChildren<Collider>(true);
        }

        if (_originalLayers.Count == 0)
        {
            CacheLayersRecursively(transform);
        }
    }

    private void CacheLayersRecursively(Transform current)
    {
        _originalLayers[current] = current.gameObject.layer;
        for (int i = 0; i < current.childCount; i++)
        {
            CacheLayersRecursively(current.GetChild(i));
        }
    }

    private void RestoreOriginalLayers()
    {
        foreach (var kvp in _originalLayers)
        {
            if (kvp.Key != null)
            {
                kvp.Key.gameObject.layer = kvp.Value;
            }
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

    private void SetCollidersEnabled(bool enabledState)
    {
        if (_colliders == null)
            return;

        for (int i = 0; i < _colliders.Length; i++)
        {
            if (_colliders[i] != null)
            {
                _colliders[i].enabled = enabledState;
            }
        }
    }
}
