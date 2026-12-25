using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    [SerializeField] private CrosshairData data;
    [SerializeField] private Image crosshair;
    [SerializeField] private InteractionController interactionController;

    private void Start()
    {
        if (crosshair != null && data != null)
            crosshair.sprite = data.DefaultSprite;

        if (interactionController != null)
        {
            interactionController.onInteractableFound.AddListener(OnInteractableFound);
            interactionController.onInteractableLost.AddListener(OnInteractableLost);
        }
    }

    private void OnDestroy()
    {
        if (interactionController != null)
        {
            interactionController.onInteractableFound.RemoveListener(OnInteractableFound);
            interactionController.onInteractableLost.RemoveListener(OnInteractableLost);
        }
    }

    private void OnInteractableFound(IInteractable interactable)
    {
        ChangeCrosshair(interactable.Tag);
    }

    private void OnInteractableLost()
    {
        if (crosshair != null && data != null)
            crosshair.sprite = data.DefaultSprite;
    }

    public void ChangeCrosshair(InteractionTag interactionTag)
    {
        if (crosshair != null && data != null)
            crosshair.sprite = data.GetSprite(interactionTag);
    }
}
