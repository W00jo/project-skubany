using System;
using cherrydev;
using UnityEngine;

[RequireComponent(typeof(DialogBehaviour))]
public class DialogueInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
{
    [Header("Dialogue Setup")]
    [SerializeField] private DialogBehaviour dialogBehaviour;
    [SerializeField] private DialogNodeGraph dialogGraph;
    [SerializeField] private WorldSpaceDialogueBubble dialogueBubble;

    [Header("NPC & Interaction")]
    [SerializeField] private string npcDisplayName = "Patyczak";
    [SerializeField] private string interactPrompt = "[E] Porozmawiaj";
    [SerializeField] private float maxDialogueDistance = 5.0f;
    [SerializeField] private Transform visualToTurn;
    [SerializeField] private bool lookAtPlayerDuringDialogue = true;
    [SerializeField] private float turnSpeed = 6f;

    private Transform _activePlayer;
    private bool _interactionEnabled = true;

    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Dialogue;

    public bool InteractionEnabled => _interactionEnabled;
    public bool CanInteract => _interactionEnabled &&
                               !BestiaryUI.IsAnyOpen &&
                               dialogBehaviour != null &&
                               dialogGraph != null &&
                               !dialogBehaviour.IsDialogStarted;

    public string PromptText => string.IsNullOrWhiteSpace(npcDisplayName)
        ? interactPrompt
        : $"{interactPrompt} — {npcDisplayName}";

    public DialogBehaviour DialogBehaviour => dialogBehaviour;
    public DialogNodeGraph DialogGraph => dialogGraph;

    public event Action<Transform> OnDialogueStarting;

    public void SetInteractionEnabled(bool enabledState)
    {
        _interactionEnabled = enabledState;
    }

    public void SetDialogueContext(DialogNodeGraph graph, string displayName)
    {
        if (graph != null)
        {
            dialogGraph = graph;
        }

        if (!string.IsNullOrWhiteSpace(displayName))
        {
            npcDisplayName = displayName;
        }
    }

    private void Awake()
    {
        if (dialogBehaviour == null)
        {
            dialogBehaviour = GetComponent<DialogBehaviour>();
        }

        if (dialogueBubble == null)
        {
            dialogueBubble = GetComponentInChildren<WorldSpaceDialogueBubble>(true);
        }
    }

    private void OnEnable()
    {
        if (dialogBehaviour != null)
        {
            dialogBehaviour.OnDialogFinished += HandleDialogFinished;
        }
    }

    private void OnDisable()
    {
        if (dialogBehaviour != null)
        {
            dialogBehaviour.OnDialogFinished -= HandleDialogFinished;
        }
    }

    private void Update()
    {
        if (dialogBehaviour == null || !dialogBehaviour.IsDialogStarted || _activePlayer == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, _activePlayer.position);
        if (distance > maxDialogueDistance)
        {
            Debug.Log($"[DialogueInteractable] Player left range ({distance:F2}m > {maxDialogueDistance:F2}m). Cancelling dialogue with {npcDisplayName}.");
            dialogBehaviour.CancelDialog();
            return;
        }

        if (lookAtPlayerDuringDialogue && visualToTurn != null)
        {
            Vector3 direction = _activePlayer.position - visualToTurn.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(direction.normalized, Vector3.up);
                visualToTurn.rotation = Quaternion.Slerp(visualToTurn.rotation, targetRot, Time.deltaTime * turnSpeed);
            }
        }
    }

    public void BeginInteraction(InteractionContext context)
    {
        if (ShopModeManager.Instance != null && ShopModeManager.Instance.CurrentMode == ShopGameplayMode.FreeRoam)
        {
            ShopModeManager.Instance.EnterCounterStation();
            return;
        }

        StartDialogueForPlayer(context.Player);
    }

    public void StartDialogueForPlayer(Transform playerTransform)
    {
        if (!_interactionEnabled || BestiaryUI.IsAnyOpen)
        {
            return;
        }

        if (dialogBehaviour == null || dialogGraph == null)
        {
            Debug.LogWarning($"[DialogueInteractable] Missing DialogBehaviour or DialogNodeGraph on '{name}'.");
            return;
        }

        if (dialogBehaviour.IsDialogStarted)
        {
            return;
        }

        if (playerTransform != null)
        {
            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance > maxDialogueDistance)
            {
                return;
            }
        }

        _activePlayer = playerTransform;
        if (dialogueBubble != null)
        {
            dialogueBubble.BindDialogBehaviour(dialogBehaviour);
        }

        OnDialogueStarting?.Invoke(playerTransform);
        dialogBehaviour.StartDialog(dialogGraph);
    }

    public void InteractionUpdate(InteractionContext context)
    {
    }

    public void EndInteraction()
    {
    }

    private void HandleDialogFinished()
    {
        _activePlayer = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.95f, 0.78f, 0.35f, 0.7f);
        Gizmos.DrawWireSphere(transform.position, maxDialogueDistance);
    }
}
