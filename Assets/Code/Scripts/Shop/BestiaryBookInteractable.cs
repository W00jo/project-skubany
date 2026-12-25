using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BestiaryBookInteractable : MonoBehaviour, IInteractable, IInteractablePrompt, IOutlineHighlightable
{
    [SerializeField] private BestiaryUI bestiaryUI;
    [SerializeField] private string promptText = "[E] Otwórz Bestiariusz [B]";

    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Default;
    public bool WantsOutline => true;

    public bool CanInteract => !BestiaryUI.IsAnyOpen &&
                               (ShopModeManager.Instance == null ||
                                ShopModeManager.Instance.CurrentMode == ShopGameplayMode.FreeRoam ||
                                ShopModeManager.Instance.CurrentMode == ShopGameplayMode.CounterStation);

    public string PromptText => promptText;

    private void Awake()
    {
        if (bestiaryUI == null)
            bestiaryUI = FindFirstObjectByType<BestiaryUI>();
    }

    private void Update()
    {
        // Also allow clicking the 3D book on the counter when seated in CounterStation mode!
        if (BestiaryUI.IsAnyOpen)
            return;

        if (ShopModeManager.Instance == null || ShopModeManager.Instance.CurrentMode != ShopGameplayMode.CounterStation)
            return;

        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Camera cam = ShopModeManager.Instance.PlayerCamera != null ? ShopModeManager.Instance.PlayerCamera : Camera.main;
        if (cam == null)
            return;

        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            if (hit.collider != null && (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform)))
            {
                OpenBestiary();
            }
        }
    }

    public void BeginInteraction(InteractionContext context)
    {
        if (!CanInteract)
            return;

        OpenBestiary();
    }

    public void InteractionUpdate(InteractionContext context) { }
    public void EndInteraction() { }

    private void OpenBestiary()
    {
        if (bestiaryUI == null)
            bestiaryUI = FindFirstObjectByType<BestiaryUI>();

        if (bestiaryUI != null)
            bestiaryUI.Open();
    }
}
