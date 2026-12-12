using System.Collections.Generic;
using UnityEngine;

public class RemoveObjectState : IState, IMakerState
{
    private readonly Dictionary<AnimalPart, HashSet<AnimalPart>> _parts;
    private readonly Camera _main;
    private readonly LayerMask _partLayer;

    public RemoveObjectState(
        Dictionary<AnimalPart, HashSet<AnimalPart>> parts, LayerMask partsLayer)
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
        var ray = _main.ScreenPointToRay(Input.mousePosition);

        var hit = Physics.Raycast(ray, out var hitInfo, 100, _partLayer);

        if (!hit)
        {
            return;
        }

        var part = hitInfo.transform.GetComponentInParent<AnimalPart>();

        if (!part || !part.CanBeDestroyed)
        {
            return;
        }

        RemovePart(part);
    }

    public void EndAction() { }

    private void RemovePart(AnimalPart part)
    {
        if (_parts.TryGetValue(part, out var set))
        {
            RemoveChildrenParts(set);

            _parts.Remove(part);
        }

        Object.Destroy(part.gameObject);
    }

    private void RemoveChildrenParts(HashSet<AnimalPart> children)
    {
        foreach (var part in children)
        {
            if(part)
                RemovePart(part);
        }
    }
}
