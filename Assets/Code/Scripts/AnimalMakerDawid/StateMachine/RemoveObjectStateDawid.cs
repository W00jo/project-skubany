using System;
using System.Collections.Generic;
using UnityEngine;

public class RemoveObjectStateDawid : IState, IMakerState
{
    private readonly PartsHierarchyDawid _parts;
    private readonly Camera _main;
    private readonly LayerMask _partLayer;

    public Action<AnimalPart> OnPartDestroyed;

    public RemoveObjectStateDawid(PartsHierarchyDawid parts, LayerMask partsLayer)
    {
        _parts = parts;
        _main = Camera.main;
        _partLayer = partsLayer;
    }

    public void Start() { }

    public void Update() { }

    public void End() { }

    public void StartAction()
    {
        var cam = Camera.main != null ? Camera.main : _main;
        if (cam == null)
            return;

        var ray = cam.ScreenPointToRay(Input.mousePosition);
        var hit = Physics.Raycast(ray, out var hitInfo, 100f, _partLayer);

        if (!hit)
            return;

        var part = hitInfo.transform.GetComponentInParent<AnimalPart>();
        if (!part || !part.CanBeDestroyed)
            return;

        RemovePart(part);
    }

    public void EndAction() { }

    private void RemovePart(AnimalPart part)
    {
        var children = _parts.GetChildren(part);
        OnPartDestroyed?.Invoke(part);
        _parts.Remove(part);
        UnityEngine.Object.Destroy(part.gameObject);
        RemoveChildrenParts(children);
    }

    private void RemoveChildrenParts(IEnumerable<AnimalPart> children)
    {
        if (children == null)
            return;

        foreach (var part in children)
        {
            if (part)
                RemovePart(part);
        }
    }
}
