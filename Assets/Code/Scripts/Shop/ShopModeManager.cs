using System;
using System.Collections;
using cherrydev;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum ShopGameplayMode
{
    FreeRoam = 0,
    CounterStation = 1,
    Workshop = 2
}

public class ShopModeManager : MonoBehaviour
{
    public static ShopModeManager Instance { get; private set; }

    [Header("Player References")]
    [SerializeField] private GameObject playerRoot;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MovementController movementController;
    [SerializeField] private PlayerInputController playerInputController;
    [SerializeField] private InteractionController interactionController;
    [SerializeField] private GameObject playerCrosshairObject;
    [SerializeField] private GameObject playerInteractionPromptObject;
    [SerializeField] private GameObject playerHudObject;

    [Header("Counter Station")]
    [SerializeField] private Transform counterCameraAnchor;
    [SerializeField] private float cameraTransitionDuration = 0.35f;
    [SerializeField] private float counterShowcaseYawOffset = 77f;
    [SerializeField] private float counterSnapSpeed = 26f;
    [Range(0.04f, 0.25f)]
    [SerializeField] private float edgeTriggerFraction = 0.10f;
    [Range(0.6f, 0.95f)]
    [SerializeField] private float topUiSafeZoneFraction = 0.86f;
    [SerializeField] private GameObject counterStationUiRoot;
    [SerializeField] private GameObject rightEdgeHintObject;
    [SerializeField] private GameObject leftEdgeHintObject;
    [SerializeField] private Button leaveStationButton;
    [SerializeField] private Button stationBestiaryButton;
    [SerializeField] private Button stationTalkButton;
    [SerializeField] private TextMeshProUGUI stationStatusText;
    [SerializeField] private SplitDialogueAnswerBar splitAnswerBar;

    [Header("Workshop Station")]
    [SerializeField] private WorkshopStationController workshopController;

    [Header("Bestiary & Clients")]
    [SerializeField] private BestiaryUI bestiaryUI;
    [SerializeField] private ClientQueueManager clientQueueManager;

    private ShopGameplayMode _currentMode = ShopGameplayMode.FreeRoam;
    private Vector3 _savedCameraLocalPos;
    private Quaternion _savedCameraLocalRot;
    private bool _hasSavedCameraPose;
    private Coroutine _cameraLerpRoutine;
    private bool _suppressExitKeyThisFrame;
    private Rigidbody _playerRigidbody;
    private bool _initialRbKinematic;
    private bool _initialRbUseGravity;
    private enum CounterViewSide
    {
        Client = 0,
        Showcase = 1
    }

    private PickableOutlineController _outlineController;
    private CounterViewSide _counterViewSide = CounterViewSide.Client;
    private float _counterYawOffset;
    private bool _counterCameraTransitionDone;
    private bool _isHoveringBestiaryBook;
    private string _counterHoverHint;
    private int _interactableLayerMask;

    public ShopGameplayMode CurrentMode => _currentMode;
    public Camera PlayerCamera => playerCamera;
    public event Action<ShopGameplayMode> OnModeChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[ShopModeManager] Duplicate instance detected; replacing singleton.");
        }

        Instance = this;

        if (playerRoot != null)
        {
            _playerRigidbody = playerRoot.GetComponent<Rigidbody>();
            if (_playerRigidbody != null)
            {
                _initialRbKinematic = _playerRigidbody.isKinematic;
                _initialRbUseGravity = _playerRigidbody.useGravity;
            }

            _outlineController = playerRoot.GetComponent<PickableOutlineController>();
        }

        int layerIdx = LayerMask.NameToLayer("Interactable");
        _interactableLayerMask = layerIdx >= 0 ? (1 << layerIdx) : (1 << 6);

        if (leaveStationButton != null)
            leaveStationButton.onClick.AddListener(EnterFreeRoam);

        if (stationBestiaryButton != null)
            stationBestiaryButton.onClick.AddListener(ToggleBestiary);

        if (stationTalkButton != null)
            stationTalkButton.onClick.AddListener(TryStartActiveClientDialogue);
    }

    private void Start()
    {
        if (clientQueueManager == null)
            clientQueueManager = ClientQueueManager.Instance;

        if (clientQueueManager != null)
        {
            clientQueueManager.OnClientArrived += HandleClientArrived;
            clientQueueManager.OnClientDeparted += HandleClientDeparted;
        }

        if (bestiaryUI == null)
            bestiaryUI = FindFirstObjectByType<BestiaryUI>();

        if (workshopController != null)
        {
            workshopController.EnsureInactiveAtStart();
        }

        ApplyFreeRoamImmediate();
    }

    private void OnDestroy()
    {
        if (leaveStationButton != null)
            leaveStationButton.onClick.RemoveListener(EnterFreeRoam);

        if (stationBestiaryButton != null)
            stationBestiaryButton.onClick.RemoveListener(ToggleBestiary);

        if (stationTalkButton != null)
            stationTalkButton.onClick.RemoveListener(TryStartActiveClientDialogue);

        if (clientQueueManager != null)
        {
            clientQueueManager.OnClientArrived -= HandleClientArrived;
            clientQueueManager.OnClientDeparted -= HandleClientDeparted;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (_suppressExitKeyThisFrame)
        {
            _suppressExitKeyThisFrame = false;
            return;
        }

        if (_currentMode == ShopGameplayMode.CounterStation)
        {
            if (!BestiaryUI.IsAnyOpen)
            {
                HandleCounterStationWorldClickAndHover();
                HandleCounterStationCameraPan();

                var kb = Keyboard.current;
                if (kb != null && (kb.qKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
                {
                    EnterFreeRoam();
                    return;
                }
            }
            else if (_outlineController != null)
            {
                _outlineController.ClearExternalHover();
                _counterHoverHint = null;
                _isHoveringBestiaryBook = false;
            }

            UpdateCounterStationStatus();
        }
    }

    public void SnapCounterViewToClient()
    {
        SetCounterViewSide(CounterViewSide.Client);
    }

    public void SnapCounterViewToShowcase()
    {
        SetCounterViewSide(CounterViewSide.Showcase);
    }

    private void SetCounterViewSide(CounterViewSide side)
    {
        if (_counterViewSide == side)
            return;

        _counterViewSide = side;
        RefreshCounterViewSideUi();
    }

    private void RefreshCounterViewSideUi()
    {
        bool lookingAtShowcase = _counterViewSide == CounterViewSide.Showcase;

        if (splitAnswerBar != null)
            splitAnswerBar.SetTemporarilyHidden(lookingAtShowcase);

        if (rightEdgeHintObject != null)
            rightEdgeHintObject.SetActive(!lookingAtShowcase);

        if (leftEdgeHintObject != null)
            leftEdgeHintObject.SetActive(lookingAtShowcase);
    }

    private void HandleCounterStationCameraPan()
    {
        if (!_counterCameraTransitionDone || playerCamera == null || counterCameraAnchor == null)
            return;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
                SetCounterViewSide(CounterViewSide.Showcase);
            else if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
                SetCounterViewSide(CounterViewSide.Client);
        }

        // Automatic left/right screen-edge snap (excluding top control bar & UI buttons)
        var mouse = Mouse.current;
        if (mouse != null && Screen.width > 0 && Screen.height > 0)
        {
            Vector2 pos = mouse.position.ReadValue();
            bool insideViewport = pos.x >= 0f && pos.x <= Screen.width && pos.y >= 0f && pos.y <= Screen.height;
            bool belowTopBar = pos.y < Screen.height * topUiSafeZoneFraction;
            bool overInteractiveUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            if (insideViewport && belowTopBar && !overInteractiveUi && !_isHoveringBestiaryBook)
            {
                if (_counterViewSide == CounterViewSide.Client && pos.x >= Screen.width * (1f - edgeTriggerFraction))
                {
                    SetCounterViewSide(CounterViewSide.Showcase);
                }
                else if (_counterViewSide == CounterViewSide.Showcase && pos.x <= Screen.width * edgeTriggerFraction)
                {
                    SetCounterViewSide(CounterViewSide.Client);
                }
            }
        }

        float targetYaw = _counterViewSide == CounterViewSide.Showcase ? counterShowcaseYawOffset : 0f;
        if (Mathf.Abs(_counterYawOffset - targetYaw) <= 0.15f)
        {
            _counterYawOffset = targetYaw;
        }
        else
        {
            float t = 1f - Mathf.Exp(-counterSnapSpeed * Time.deltaTime);
            _counterYawOffset = Mathf.Lerp(_counterYawOffset, targetYaw, t);
        }

        Vector3 baseEuler = counterCameraAnchor.rotation.eulerAngles;
        playerCamera.transform.rotation = Quaternion.Euler(baseEuler.x, baseEuler.y + _counterYawOffset, 0f);
    }

    private void HandleCounterStationWorldClickAndHover()
    {
        _counterHoverHint = null;
        _isHoveringBestiaryBook = false;

        if (playerCamera == null)
            return;

        var mouse = Mouse.current;
        if (mouse == null)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (_outlineController != null)
                _outlineController.ClearExternalHover();
            return;
        }

        Ray ray = playerCamera.ScreenPointToRay(mouse.position.ReadValue());
        IInteractable hovered = null;

        if (Physics.Raycast(ray, out RaycastHit hit, 10f, _interactableLayerMask))
        {
            if (hit.collider != null)
            {
                hovered = hit.collider.GetComponent<IInteractable>() ??
                          hit.collider.GetComponentInParent<IInteractable>();
            }
        }

        if (hovered is TestBaitInteractable bait && bait.CanInteract)
        {
            if (_outlineController != null) _outlineController.SetExternalHover(bait);
            _counterHoverHint = $"[LPM] Podnieś z witryny: {bait.DisplayName}";

            if (mouse.leftButton.wasPressedThisFrame && BaitHoldController.Instance != null)
            {
                BaitHoldController.Instance.PickUpBait(bait);
            }
        }
        else if (hovered is BaitShowcase showcase && showcase.CanInteract && showcase.HasFreeSlot)
        {
            if (_outlineController != null) _outlineController.ClearExternalHover();
            _counterHoverHint = "[LPM] Odłóż przynętę do witryny";

            if (mouse.leftButton.wasPressedThisFrame && BaitHoldController.Instance != null)
            {
                BaitHoldController.Instance.TryPlaceHeldBaitInShowcase(showcase);
            }
        }
        else if (hovered is BestiaryBookInteractable book)
        {
            _isHoveringBestiaryBook = true;
            if (_outlineController != null) _outlineController.SetExternalHover(book);
            _counterHoverHint = "[LPM] Otwórz Bestiariusz [B]";

            if (mouse.leftButton.wasPressedThisFrame)
            {
                ToggleBestiary();
            }
        }
        else
        {
            if (_outlineController != null) _outlineController.ClearExternalHover();
        }
    }

    public void NotifyBestiaryClosedByEscape()
    {
        _suppressExitKeyThisFrame = true;
    }

    public void EnterFreeRoam()
    {
        if (_currentMode == ShopGameplayMode.FreeRoam)
            return;

        if (_currentMode == ShopGameplayMode.CounterStation)
        {
            CancelNonCompletingDialogue();
            if (_outlineController != null) _outlineController.ClearExternalHover();
            _counterHoverHint = null;
        }

        _counterViewSide = CounterViewSide.Client;
        _counterCameraTransitionDone = false;
        _counterYawOffset = 0f;
        if (splitAnswerBar != null) splitAnswerBar.SetTemporarilyHidden(false);

        if (_currentMode == ShopGameplayMode.Workshop && workshopController != null)
        {
            workshopController.DeactivateWorkshopVisualsAndInput();
        }

        _currentMode = ShopGameplayMode.FreeRoam;

        if (counterStationUiRoot != null)
            counterStationUiRoot.SetActive(false);

        if (splitAnswerBar != null)
            splitAnswerBar.Unbind();

        if (playerCamera != null)
        {
            playerCamera.tag = "MainCamera";
            playerCamera.enabled = true;

            if (_hasSavedCameraPose)
            {
                if (_cameraLerpRoutine != null) StopCoroutine(_cameraLerpRoutine);
                _cameraLerpRoutine = StartCoroutine(RestorePlayerCameraRoutine());
            }
            else if (cinemachineBrain != null)
            {
                cinemachineBrain.enabled = true;
            }
        }

        SetPlayerControllersActive(true);
        ApplyCursorAndCameraForCurrentMode();
        OnModeChanged?.Invoke(_currentMode);
        Debug.Log("[ShopModeManager] Switched to FreeRoam.");
    }

    public void EnterCounterStation()
    {
        if (_currentMode == ShopGameplayMode.CounterStation || BestiaryUI.IsAnyOpen)
            return;

        if (_currentMode == ShopGameplayMode.Workshop && workshopController != null)
        {
            workshopController.DeactivateWorkshopVisualsAndInput();
        }

        _currentMode = ShopGameplayMode.CounterStation;
        _counterViewSide = CounterViewSide.Client;
        _counterYawOffset = 0f;
        _counterCameraTransitionDone = false;
        _counterHoverHint = null;
        RefreshCounterViewSideUi();

        if (playerCamera != null)
        {
            playerCamera.tag = "MainCamera";
            playerCamera.enabled = true;

            if (!_hasSavedCameraPose)
            {
                _savedCameraLocalPos = playerCamera.transform.localPosition;
                _savedCameraLocalRot = playerCamera.transform.localRotation;
                _hasSavedCameraPose = true;
            }

            if (cinemachineBrain != null)
                cinemachineBrain.enabled = false;

            if (counterCameraAnchor != null)
            {
                if (_cameraLerpRoutine != null) StopCoroutine(_cameraLerpRoutine);
                _cameraLerpRoutine = StartCoroutine(MoveCameraToAnchorRoutine(counterCameraAnchor));
            }
        }

        SetPlayerControllersActive(false);

        if (counterStationUiRoot != null)
            counterStationUiRoot.SetActive(true);

        ApplyCursorAndCameraForCurrentMode();
        UpdateCounterStationStatus();
        TryStartActiveClientDialogue();

        OnModeChanged?.Invoke(_currentMode);
        Debug.Log("[ShopModeManager] Entered CounterStation.");
    }

    public void EnterWorkshop()
    {
        if (_currentMode == ShopGameplayMode.Workshop || BestiaryUI.IsAnyOpen)
            return;

        if (workshopController == null)
        {
            Debug.LogWarning("[ShopModeManager] WorkshopStationController is not assigned.");
            return;
        }

        if (_currentMode == ShopGameplayMode.CounterStation)
        {
            CancelNonCompletingDialogue();
            if (_outlineController != null) _outlineController.ClearExternalHover();
            _counterHoverHint = null;
        }

        _counterViewSide = CounterViewSide.Client;
        _counterCameraTransitionDone = false;
        _counterYawOffset = 0f;
        if (splitAnswerBar != null) splitAnswerBar.SetTemporarilyHidden(false);

        _currentMode = ShopGameplayMode.Workshop;

        if (_cameraLerpRoutine != null)
        {
            StopCoroutine(_cameraLerpRoutine);
            _cameraLerpRoutine = null;
        }

        if (counterStationUiRoot != null)
            counterStationUiRoot.SetActive(false);

        if (splitAnswerBar != null)
            splitAnswerBar.Unbind();

        SetPlayerControllersActive(false);

        if (cinemachineBrain != null)
            cinemachineBrain.enabled = false;

        if (playerCamera != null)
        {
            playerCamera.tag = "Untagged";
            playerCamera.enabled = false;
        }

        workshopController.ActivateWorkshop();
        ApplyCursorAndCameraForCurrentMode();

        OnModeChanged?.Invoke(_currentMode);
        Debug.Log("[ShopModeManager] Entered Workshop.");
    }

    public void ApplyCursorAndCameraForCurrentMode()
    {
        bool bestiaryOpen = BestiaryUI.IsAnyOpen;

        if (_currentMode == ShopGameplayMode.FreeRoam)
        {
            if (cameraController != null)
                cameraController.RotationLocked = bestiaryOpen;

            Cursor.lockState = bestiaryOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = bestiaryOpen;

            if (playerCrosshairObject != null)
                playerCrosshairObject.SetActive(!bestiaryOpen);

            if (playerHudObject != null)
                playerHudObject.SetActive(true);
        }
        else if (_currentMode == ShopGameplayMode.CounterStation)
        {
            if (cameraController != null)
                cameraController.RotationLocked = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (playerCrosshairObject != null)
                playerCrosshairObject.SetActive(false);

            if (playerInteractionPromptObject != null)
                playerInteractionPromptObject.SetActive(false);

            if (playerHudObject != null)
                playerHudObject.SetActive(false);
        }
        else // Workshop
        {
            if (cameraController != null)
                cameraController.RotationLocked = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (playerCrosshairObject != null)
                playerCrosshairObject.SetActive(false);

            if (playerInteractionPromptObject != null)
                playerInteractionPromptObject.SetActive(false);

            if (playerHudObject != null)
                playerHudObject.SetActive(false);
        }
    }

    public void TryStartActiveClientDialogue()
    {
        if (_currentMode != ShopGameplayMode.CounterStation || BestiaryUI.IsAnyOpen)
            return;

        if (clientQueueManager == null)
            clientQueueManager = ClientQueueManager.Instance;

        var npc = clientQueueManager != null ? clientQueueManager.ActiveNpc : null;
        if (npc == null || npc.State != QuestNpcController.NpcState.WaitingForPlayer)
            return;

        if (splitAnswerBar != null && npc.DialogBehaviour != null)
        {
            splitAnswerBar.Bind(npc.DialogBehaviour);
        }

        if (npc.DialogueInteractable != null && !npc.DialogBehaviour.IsDialogStarted)
        {
            Transform playerT = playerRoot != null ? playerRoot.transform : transform;
            npc.DialogueInteractable.StartDialogueForPlayer(playerT);
        }
    }

    private void ToggleBestiary()
    {
        if (bestiaryUI == null)
            bestiaryUI = FindFirstObjectByType<BestiaryUI>();

        if (bestiaryUI != null)
            bestiaryUI.Toggle();
    }

    private void HandleClientArrived(QuestNpcController npc)
    {
        if (_currentMode == ShopGameplayMode.CounterStation)
        {
            UpdateCounterStationStatus();
            TryStartActiveClientDialogue();
        }
    }

    private void HandleClientDeparted(QuestData quest, QuestOutcome outcome)
    {
        if (splitAnswerBar != null)
            splitAnswerBar.Unbind();

        UpdateCounterStationStatus();
    }

    private void UpdateCounterStationStatus()
    {
        var npc = clientQueueManager != null ? clientQueueManager.ActiveNpc : null;
        bool waiting = npc != null && npc.State == QuestNpcController.NpcState.WaitingForPlayer;
        bool talking = waiting && npc.DialogBehaviour != null && npc.DialogBehaviour.IsDialogStarted;

        if (stationTalkButton != null)
            stationTalkButton.gameObject.SetActive(waiting && !talking);

        if (stationStatusText != null)
        {
            if (!string.IsNullOrEmpty(_counterHoverHint))
            {
                stationStatusText.text = $"<color=#F2C97D><b>{_counterHoverHint}</b></color>";
                return;
            }

            string heldPart = BaitHoldController.Instance != null && BaitHoldController.Instance.HasHeldBait
                ? $"  |  W ręce: <color=#F2C97D><b>{BaitHoldController.Instance.HeldBait.DisplayName}</b></color>"
                : (_counterViewSide == CounterViewSide.Showcase
                    ? "  |  <color=#F2C97D>Witryna</color> (lewa krawędź / A -> Klient)"
                    : "  |  Prawa krawędź / D -> Witryna");

            if (talking)
                stationStatusText.text = $"Rozmowa: <b>{npc.QuestData?.ClientDisplayName}</b>{heldPart}";
            else if (waiting)
                stationStatusText.text = $"Klient: <b>{npc.QuestData?.ClientDisplayName}</b>{heldPart}";
            else if (npc != null && npc.State == QuestNpcController.NpcState.Entering)
                stationStatusText.text = $"Klient podchodzi do lady...{heldPart}";
            else
                stationStatusText.text = $"Oczekiwanie na klienta...{heldPart}";
        }
    }

    private void CancelNonCompletingDialogue()
    {
        var npc = clientQueueManager != null ? clientQueueManager.ActiveNpc : null;
        if (npc != null && npc.DialogBehaviour != null && npc.DialogBehaviour.IsDialogStarted)
        {
            npc.DialogBehaviour.CancelDialog();
        }
    }

    private void ApplyFreeRoamImmediate()
    {
        _currentMode = ShopGameplayMode.FreeRoam;

        if (counterStationUiRoot != null)
            counterStationUiRoot.SetActive(false);

        if (splitAnswerBar != null)
            splitAnswerBar.Unbind();

        if (playerCamera != null)
        {
            playerCamera.tag = "MainCamera";
            playerCamera.enabled = true;
        }

        if (cinemachineBrain != null)
            cinemachineBrain.enabled = true;

        SetPlayerControllersActive(true);
        ApplyCursorAndCameraForCurrentMode();
    }

    private void SetPlayerControllersActive(bool active)
    {
        if (movementController != null)
        {
            if (!active)
            {
                movementController.SetInput(Vector2.zero);
                movementController.VerticalVelocity = 0f;
            }
            movementController.enabled = active;
        }

        if (_playerRigidbody != null)
        {
            if (!active)
            {
                if (!_playerRigidbody.isKinematic)
                {
                    _playerRigidbody.linearVelocity = Vector3.zero;
                    _playerRigidbody.angularVelocity = Vector3.zero;
                }
                _playerRigidbody.useGravity = false;
                _playerRigidbody.isKinematic = true;
            }
            else
            {
                _playerRigidbody.isKinematic = _initialRbKinematic;
                _playerRigidbody.useGravity = _initialRbUseGravity;
            }
        }

        if (cameraController != null)
            cameraController.enabled = active;

        if (playerInputController != null)
            playerInputController.enabled = active;

        if (interactionController != null)
            interactionController.enabled = active;
    }

    private IEnumerator MoveCameraToAnchorRoutine(Transform anchor)
    {
        Vector3 startPos = playerCamera.transform.position;
        Quaternion startRot = playerCamera.transform.rotation;
        float elapsed = 0f;
        float duration = Mathf.Max(0.05f, cameraTransitionDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            playerCamera.transform.SetPositionAndRotation(
                Vector3.Lerp(startPos, anchor.position, t),
                Quaternion.Slerp(startRot, anchor.rotation, t));
            yield return null;
        }

        playerCamera.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
        _counterCameraTransitionDone = true;
        _cameraLerpRoutine = null;
    }

    private IEnumerator RestorePlayerCameraRoutine()
    {
        Vector3 startPos = playerCamera.transform.localPosition;
        Quaternion startRot = playerCamera.transform.localRotation;
        float elapsed = 0f;
        float duration = Mathf.Max(0.05f, cameraTransitionDuration * 0.7f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            playerCamera.transform.localPosition = Vector3.Lerp(startPos, _savedCameraLocalPos, t);
            playerCamera.transform.localRotation = Quaternion.Slerp(startRot, _savedCameraLocalRot, t);
            yield return null;
        }

        playerCamera.transform.localPosition = _savedCameraLocalPos;
        playerCamera.transform.localRotation = _savedCameraLocalRot;
        _hasSavedCameraPose = false;

        if (cinemachineBrain != null)
            cinemachineBrain.enabled = true;

        _cameraLerpRoutine = null;
    }
}
