using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PartPreview : AnimalPart
{
    [System.Serializable]
    private class MeshReference
    {
        public GameObject gameObject;
        public MeshFilter filter;
        public MeshRenderer renderer;
    }

    [SerializeField] private Material previewMaterial;
    
    private readonly List<MeshReference> _meshReferences = new();

    public void Copy(MeshFilter[] filters, MeshRenderer[] renderers)
    {
        if (filters.Length != renderers.Length)
        {
            Debug.LogError("Mesh copy error: filters array not the same length as the renderers array");
            return;
        }

        foreach(var r in _meshReferences)
        {
            r.gameObject.SetActive(false);
        }

        for(var i = 0; i < filters.Length; i++)
        {
            CopyMeshObject(filters[i], renderers[i]);
        }
    }

    public void Copy(AnimalPart otherPart)
    {
        foreach (var r in _meshReferences)
        {
            r.gameObject.SetActive(false);
        }

        MeshParent.SetLocalPositionAndRotation(otherPart.MeshParent.localPosition, otherPart.MeshParent.localRotation);
        MeshParent.localScale = otherPart.MeshParent.localScale;

        for (var i = 0; i < otherPart.MeshFilters.Count; i++)
        {
            CopyMeshObject(otherPart.MeshFilters[i]);
        }
    }

    private void CopyMeshObject(MeshFilter filter, MeshRenderer renderer)
    {
        var reference = GetUnusedReference();

        reference.filter.sharedMesh = filter.sharedMesh;
        reference.renderer.materials = renderer.materials;
        reference.gameObject.SetActive(true);
    }

    private void CopyMeshObject(MeshFilter filter)
    {
        var reference = GetUnusedReference();

        reference.filter.sharedMesh = filter.sharedMesh;
        reference.renderer.material = previewMaterial;

        reference.gameObject.transform.SetLocalPositionAndRotation(filter.transform.localPosition, filter.transform.localRotation);
        reference.gameObject.transform.localScale = filter.transform.localScale;

        reference.gameObject.SetActive(true);
    }

    private MeshReference GetUnusedReference()
    {
        var reference = _meshReferences.FirstOrDefault(r => !r.gameObject.activeSelf);

        if (reference != null)
            return reference;

        return CreateNewReference();
    }

    private MeshReference CreateNewReference()
    {
        var meshObject = new GameObject($"Mesh {_meshReferences.Count}");
        meshObject.transform.SetParent(MeshParent);

        var reference = new MeshReference()
        {
            gameObject = meshObject,
            filter = meshObject.AddComponent<MeshFilter>(),
            renderer = meshObject.AddComponent<MeshRenderer>()
        };

        _meshReferences.Add(reference);

        MeshRenderers.Add(reference.renderer);
        MeshFilters.Add(reference.filter);

        return reference;
    }
}
