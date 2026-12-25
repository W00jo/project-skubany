using UnityEngine;

public class CounterStationInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
{
    [SerializeField] private string idlePrompt = "[E] Podejdź do stacji lady";
    [SerializeField] private string clientWaitingPromptFormat = "[E] Obsłuż klienta — {0}";

    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Dialogue;

    public bool CanInteract => !BestiaryUI.IsAnyOpen &&
                               (ShopModeManager.Instance == null ||
                                ShopModeManager.Instance.CurrentMode == ShopGameplayMode.FreeRoam);

    public string PromptText
    {
        get
        {
            var npc = ClientQueueManager.Instance != null ? ClientQueueManager.Instance.ActiveNpc : null;
            if (npc != null && npc.State == QuestNpcController.NpcState.WaitingForPlayer && npc.QuestData != null)
            {
                return string.Format(clientWaitingPromptFormat, npc.QuestData.ClientDisplayName);
            }

            return idlePrompt;
        }
    }

    public void BeginInteraction(InteractionContext context)
    {
        if (!CanInteract)
            return;

        if (ShopModeManager.Instance != null)
        {
            ShopModeManager.Instance.EnterCounterStation();
        }
    }

    public void InteractionUpdate(InteractionContext context) { }
    public void EndInteraction() { }
}
