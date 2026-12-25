using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class AnimalInfoUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI infoText;

    public void RefreshInfoText(Dictionary<EAnimalSpecies, int> info, AnimalInfoController.SpeciesInfoMode infoMode)
    {
        switch(infoMode)
        {
            case AnimalInfoController.SpeciesInfoMode.Total:
                MakeInfoTextTotal(info);
                break;
            case AnimalInfoController.SpeciesInfoMode.Percentage:
                MakeInfoTextPercentage(info);
                break;
        }
    }

    private void MakeInfoTextTotal(Dictionary<EAnimalSpecies, int> info)
    {
        infoText.text = string.Empty;

        foreach (var (s, p) in info)
        {
            infoText.text += $"{s}: {p}\n";
        }
    }

    private void MakeInfoTextPercentage(Dictionary<EAnimalSpecies, int> info)
    {
        var sum = info.Values.Sum();

        infoText.text = string.Empty;

        foreach (var (s, p) in info)
        {
            infoText.text += $"{s}: {(100f*p/sum).ToString("F2")}%\n";
        }
    }
}
