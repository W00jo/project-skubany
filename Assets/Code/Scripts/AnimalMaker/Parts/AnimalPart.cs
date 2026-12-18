using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AnimalPart : MonoBehaviour
{
    [field: SerializeField] public bool CanBeDestroyed { get; private set; }
    [field: SerializeField] public bool CanBeMoved { get; private set; }
    [field: SerializeField] public Transform MeshParent { get; private set; }
    [field: SerializeField] public List<MeshRenderer> MeshRenderers { get; private set; } = new();
    [field: SerializeField] public List<MeshFilter> MeshFilters { get; private set; } = new();
    [field: SerializeField] public Collider[] Colliders { get; private set; }

    public ScriptableObject DataReference { get; set; }

    public void ToggleColliders(bool active)
    {
        foreach(var c in Colliders)
        {
            c.isTrigger = !active;
        }
    }

    public void ToggleMeshRenderers(bool enabled)
    {
        foreach(var renderer in MeshRenderers)
        {
            renderer.enabled = enabled;
        }
    }
}
