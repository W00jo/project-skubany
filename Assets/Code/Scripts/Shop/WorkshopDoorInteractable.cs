using UnityEngine;

public class WorkshopDoorInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
{
    [SerializeField] private string promptText = "[E] Wejdź do Warsztatu (Tworzenie przynęt)";

    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Default;

    public bool CanInteract => !BestiaryUI.IsAnyOpen &&
                               ShopModeManager.Instance != null &&
                               ShopModeManager.Instance.CurrentMode == ShopGameplayMode.FreeRoam;

    public string PromptText => promptText;

    public void BeginInteraction(InteractionContext context)
    {
        if (!CanInteract)
            return;

        ShopModeManager.Instance.EnterWorkshop();
    }

    public void InteractionUpdate(InteractionContext context) { }
    public void EndInteraction() { }
}
