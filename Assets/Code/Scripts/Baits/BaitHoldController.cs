using System;
using System.Collections;
using cherrydev;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BaitHoldController : MonoBehaviour
{
    public static BaitHoldController Instance { get; private set; }

    [Header("Hand Hold Setup")]
    [SerializeField] private Transform holdAnchor;
    [SerializeField] private Vector3 autoAnchorLocalPosition = new(0.36f, -0.26f, 0.72f);
    [SerializeField] private Key dropKey = Key.G;
    [SerializeField] private float defaultRespawnDelay = 1.5f;

    [Header("Optional HUD")]
    [SerializeField] private TextMeshProUGUI heldBaitHudText;

    private TestBaitInteractable _heldBait;
    private int _viewmodelLayer = -1;

    public TestBaitInteractable HeldBait => _heldBait;
    public bool HasHeldBait => _heldBait != null;

    public event Action<TestBaitInteractable> OnHeldBaitChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[BaitHoldController] Duplicate instance detected; replacing active singleton reference.");
        }

        Instance = this;
        _viewmodelLayer = LayerMask.NameToLayer("Viewmodel");
        EnsureHoldAnchor();
        RefreshHud();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (BestiaryUI.IsAnyOpen || DialogBehaviour.ActiveDialogCount > 0)
            return;

        if (_heldBait == null)
            return;

        var keyboard = Keyboard.current;
        if (keyboard != null && dropKey != Key.None && keyboard[dropKey].wasPressedThisFrame)
        {
            ReturnHeldBaitToHome();
        }
    }

    public void PickUpBait(TestBaitInteractable bait)
    {
        if (bait == null || bait == _heldBait)
            return;

        if (_heldBait != null)
        {
            var previous = _heldBait;
            _heldBait = null;
            previous.ReturnToHomeImmediate();
            Debug.Log($"[BaitHoldController] Returned previous bait '{previous.DisplayName}' to home spot.");
        }

        _heldBait = bait;
        _heldBait.OnPickedUp(EnsureHoldAnchor(), _viewmodelLayer);
        Debug.Log($"[BaitHoldController] Picked up bait '{_heldBait.DisplayName}'.");

        RefreshHud();
        OnHeldBaitChanged?.Invoke(_heldBait);
    }

    public void ReturnHeldBaitToHome()
    {
        if (_heldBait == null)
            return;

        var returned = _heldBait;
        _heldBait = null;
        returned.ReturnToHomeImmediate();
        Debug.Log($"[BaitHoldController] Dropped bait '{returned.DisplayName}' back to its start spot.");

        RefreshHud();
        OnHeldBaitChanged?.Invoke(null);
    }

    public TestBaitInteractable ConsumeHeldBaitForDelivery(float respawnDelay = -1f)
    {
        if (_heldBait == null)
            return null;

        var delivered = _heldBait;
        _heldBait = null;

        delivered.PrepareForDelayedRespawn();

        float delay = respawnDelay >= 0f ? respawnDelay : defaultRespawnDelay;
        StartCoroutine(RespawnBaitRoutine(delivered, delay));

        RefreshHud();
        OnHeldBaitChanged?.Invoke(null);
        return delivered;
    }

    private IEnumerator RespawnBaitRoutine(TestBaitInteractable bait, float delay)
    {
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        if (bait != null && bait != _heldBait)
        {
            bait.ReturnToHomeImmediate();
            Debug.Log($"[BaitHoldController] Respawned bait '{bait.DisplayName}' at its start spot.");
        }
    }

    private Transform EnsureHoldAnchor()
    {
        if (holdAnchor != null)
            return holdAnchor;

        Transform cameraParent = null;
        var mainCam = GetComponentInChildren<Camera>(true);
        if (mainCam != null)
        {
            cameraParent = mainCam.transform;
        }
        else if (Camera.main != null)
        {
            cameraParent = Camera.main.transform;
        }
        else
        {
            cameraParent = transform;
        }

        var existing = cameraParent.Find("BaitHoldAnchor");
        if (existing != null)
        {
            holdAnchor = existing;
            return holdAnchor;
        }

        var anchorGo = new GameObject("BaitHoldAnchor");
        anchorGo.transform.SetParent(cameraParent, false);
        anchorGo.transform.localPosition = autoAnchorLocalPosition;
        anchorGo.transform.localRotation = Quaternion.identity;
        anchorGo.transform.localScale = Vector3.one;
        holdAnchor = anchorGo.transform;
        return holdAnchor;
    }

    public void SetHudText(TextMeshProUGUI hudText)
    {
        heldBaitHudText = hudText;
        RefreshHud();
    }

    private void RefreshHud()
    {
        if (heldBaitHudText == null)
            return;

        if (_heldBait != null)
        {
            heldBaitHudText.text = $"Trzymasz: <b>{_heldBait.DisplayName}</b>  |  [G] Odłóż  |  [B] Bestiariusz";
        }
        else
        {
            heldBaitHudText.text = "Ręce wolne  |  [E] Podnieś przynętę / Porozmawiaj  |  [B] Bestiariusz";
        }
    }
}
