using System.Collections.Generic;
using UnityEngine;

public class AnimalInfoController : MonoBehaviour
{
    [SerializeField] private AnimalInfoUI uiController;
    
    private readonly Dictionary<EAnimalSpecies, int> _speciesInfo = new();

    public void AddInfo(Dictionary<EAnimalSpecies, int> info)
    {
        foreach(var(spiecies, power) in info)
        {
            AddSpeciesPower(spiecies, power);
        }

        uiController.RefreshInfoText(_speciesInfo);
    }

    public void RemoveInfo(Dictionary<EAnimalSpecies, int> info)
    {
        var toRemove = new List<EAnimalSpecies>();
        
        foreach (var (species, power) in info)
        {
            AddSpeciesPower(species, -power);

            if (_speciesInfo[species] == 0)
                toRemove.Add(species);
        }

        foreach(var s in toRemove)
        {
            _speciesInfo.Remove(s);
        }

        uiController.RefreshInfoText(_speciesInfo);
    }

    private void AddSpeciesPower(EAnimalSpecies species, int power)
    {
        if(_speciesInfo.ContainsKey(species))
        {
            _speciesInfo[species] += power;
        }
        else
        {
            _speciesInfo.Add(species, power);
        }
    }
}
