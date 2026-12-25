using UnityEngine;

public class PickableOutlineController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InteractionController interactionController;
    [SerializeField] private Material outlineMaskMaterial;
    [SerializeField] private Material outlineShellMaterial;

    private IInteractable _focusedInteractable;
    private OutlineHighlight _activeHighlight;

    private void Awake()
    {
        if (interactionController == null)
            interactionController = GetComponent<InteractionController>();

        EnsureFallbackMaterials();
    }

    private void OnEnable()
    {
        if (interactionController == null)
            interactionController = GetComponent<InteractionController>();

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

        ClearHighlight();
    }

    private void Update()
    {
        if (_focusedInteractable != null)
        {
            RefreshHighlight();
        }
    }

    public void SetExternalHover(IInteractable interactable)
    {
        _focusedInteractable = interactable;
        RefreshHighlight();
    }

    public void ClearExternalHover()
    {
        _focusedInteractable = null;
        ClearHighlight();
    }

    private void HandleInteractableFound(IInteractable interactable)
    {
        _focusedInteractable = interactable;
        RefreshHighlight();
    }

    private void HandleInteractableLost()
    {
        _focusedInteractable = null;
        ClearHighlight();
    }

    private void RefreshHighlight()
    {
        if (!ShouldHighlight(_focusedInteractable))
        {
            ClearHighlight();
            return;
        }

        if (_focusedInteractable is not Component component || component == null)
        {
            ClearHighlight();
            return;
        }

        var highlight = component.GetComponent<OutlineHighlight>();
        if (highlight == null)
        {
            highlight = component.gameObject.AddComponent<OutlineHighlight>();
        }

        if (_activeHighlight != highlight)
        {
            ClearHighlight();
            _activeHighlight = highlight;
        }

        EnsureFallbackMaterials();
        _activeHighlight.SetHighlighted(true, outlineMaskMaterial, outlineShellMaterial);
    }

    private static bool ShouldHighlight(IInteractable interactable)
    {
        if (interactable == null)
            return false;

        if (BestiaryUI.IsAnyOpen)
            return false;

        bool wantsOutline = interactable.Tag == InteractionTag.Pickable ||
                            (interactable is IOutlineHighlightable custom && custom.WantsOutline);
        if (!wantsOutline)
            return false;

        if (interactable is IInteractablePrompt prompt && !prompt.CanInteract)
            return false;

        return true;
    }

    private void ClearHighlight()
    {
        if (_activeHighlight != null)
        {
            _activeHighlight.SetHighlighted(false, outlineMaskMaterial, outlineShellMaterial);
            _activeHighlight = null;
        }
    }

    private void EnsureFallbackMaterials()
    {
        if (outlineMaskMaterial == null)
        {
            Shader maskShader = Shader.Find("ProjectSkubany/URP/OutlineMask");
            if (maskShader != null)
                outlineMaskMaterial = new Material(maskShader);
        }

        if (outlineShellMaterial == null)
        {
            Shader shellShader = Shader.Find("ProjectSkubany/URP/OutlineShell");
            if (shellShader != null)
                outlineShellMaterial = new Material(shellShader);
        }
    }
}
