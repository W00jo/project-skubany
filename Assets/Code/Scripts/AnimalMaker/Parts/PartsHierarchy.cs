using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PartsHierarchy
{
    private class PartData
    {
        public readonly AnimalPart parent;
        public readonly HashSet<AnimalPart> children;

        public PartData(AnimalPart parent, HashSet<AnimalPart> children)
        {
            this.parent = parent;
            this.children = children;
        }

        public PartData(AnimalPart parent)
        {
            this.parent = parent;
            this.children = new HashSet<AnimalPart>();
        }
    }

    private readonly Dictionary<AnimalPart, PartData> _parts = new();

    public AnimalPart Root => _parts.FirstOrDefault(kvp => kvp.Value.parent == null).Key;

    public void Clear() => _parts.Clear();

    public void Add(AnimalPart part, AnimalPart parent, IEnumerable<AnimalPart> children)
    {
        _parts.TryAdd(part, new PartData(parent, new HashSet<AnimalPart>(children)));
        if(parent && _parts.TryGetValue(parent, out var data))
        {
            data.children.Add(part);
        }
    }

    public void Add(AnimalPart part, AnimalPart parent) => Add(part, parent, Enumerable.Empty<AnimalPart>());

    public void Remove(AnimalPart part)
    {
        if (!_parts.TryGetValue(part, out var data))
            return;

        var parent = data.parent;

        _parts.Remove(part);

        if (_parts.ContainsKey(parent))
            _parts[parent].children.Remove(part);
    }

    public IEnumerable<AnimalPart> GetChildren(AnimalPart parent)
    {
        if (_parts.TryGetValue(parent, out var data))
        {
            return data.children;
        }

        return null;
    }

    public int GetChildrenCount(AnimalPart parent)
    {
        if(_parts.TryGetValue(parent, out var data))
        {
            return data.children.Count;
        }

        return 0;
    }

    public AnimalPart GetParent(AnimalPart part)
    {
        if (_parts.TryGetValue(part, out var data))
        {
            return data.parent;
        }
        return null;
    }
}
