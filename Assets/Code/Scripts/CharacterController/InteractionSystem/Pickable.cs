using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class Pickable : MonoBehaviour, IInteractable
{
    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Pickable;

    protected virtual void Awake() { }

    public abstract void BeginInteraction(InteractionContext context);

    public void InteractionUpdate(InteractionContext context) { }

    public void EndInteraction()
    {
        gameObject.SetActive(false);
    }
}
