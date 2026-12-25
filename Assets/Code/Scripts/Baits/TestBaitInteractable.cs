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

    public BaitData BaitData => baitData;
    public string DisplayName => baitData != null ? baitData.DisplayName : name;
    public bool IsHeld => _isHeld;
    public bool IsRespawning => _isRespawning;

    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Pickable;

    public bool CanInteract => !_isHeld && !_isRespawning && !BestiaryUI.IsAnyOpen;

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

    public Dictionary<EAnimalSpecies, int> GetSpeciesPoints()
    {
        return baitData != null
            ? baitData.GetSpeciesPoints()
            : new Dictionary<EAnimalSpecies, int>();
    }

    public Dictionary<EPartCategory, int> GetPartCategoryCounts()
    {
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
