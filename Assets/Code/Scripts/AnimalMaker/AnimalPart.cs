using UnityEngine;

public class AnimalPart : MonoBehaviour
{
    [field: SerializeField] public bool CanBeDestroyed { get; private set; }
    [field: SerializeField] public bool CanBeMoved { get; private set; }
    [field: SerializeField] public MeshRenderer MeshRenderer { get; private set; }
    [field: SerializeField] public MeshFilter MeshFilter { get; private set; }
    [field: SerializeField] public Collider[] Colliders { get; private set; }

    public void ToggleColliders(bool active)
    {
        foreach(var c in Colliders)
        {
            c.isTrigger = !active;
        }
    }

}
