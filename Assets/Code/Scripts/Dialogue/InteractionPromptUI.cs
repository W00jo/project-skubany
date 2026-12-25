using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private InteractionController interactionController;
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private TextMeshProUGUI promptText;

    private IInteractable _focusedInteractable;

    private void Awake()
    {
        SetPromptVisible(false);
    }

    private void OnEnable()
    {
        if (interactionController == null)
        {
            interactionController = GetComponentInParent<InteractionController>();
        }

        if (interactionController != null)
        {
            interactionController.onInteractableFound.AddListener(HandleInteractableFound);
            interactionController.onInteractableLost.AddListener(HandleInteractableLost);
        }
    }

    private void OnDisable()
    {
        if (interactionController != null)
        {
            interactionController.onInteractableFound.RemoveListener(HandleInteractableFound);
            interactionController.onInteractableLost.RemoveListener(HandleInteractableLost);
        }
    }

    private void Update()
    {
        RefreshPrompt();
    }

    private void HandleInteractableFound(IInteractable interactable)
    {
        _focusedInteractable = interactable;
        RefreshPrompt();
    }

    private void HandleInteractableLost()
    {
        _focusedInteractable = null;
        SetPromptVisible(false);
    }

    private void RefreshPrompt()
    {
        if (_focusedInteractable is IInteractablePrompt promptProvider)
        {
            if (promptProvider.CanInteract)
            {
                if (promptText != null)
                {
                    promptText.text = promptProvider.PromptText;
                }

                SetPromptVisible(true);
                return;
            }
        }

        SetPromptVisible(false);
    }

    private void SetPromptVisible(bool visible)
    {
        if (promptRoot != null && promptRoot.activeSelf != visible)
        {
            promptRoot.SetActive(visible);
        }
    }
}
