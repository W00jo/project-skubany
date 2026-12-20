using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Part Placement Rules", menuName = "Scriptable Objects /Part Placement Rules")]
public class PlacementRules : ScriptableObject
{
    [SerializeField] private SDictionary<EPartCategory, List<EPartCategory>> _rules;

    public bool ValidParentVategory(EPartCategory category, AnimalPart parent)
    {
        if (_rules.TryGetValue(category, out var list))
        {
            return list == null || list.Contains(parent.DataReference.Category);
        }

        return true;
    }
}
