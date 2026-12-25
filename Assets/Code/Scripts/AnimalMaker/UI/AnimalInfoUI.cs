using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class AnimalInfoUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI infoText;

    public void RefreshInfoText(Dictionary<EAnimalSpecies, int> info, AnimalInfoController.SpeciesInfoMode infoMode, EBaitFilling filling = EBaitFilling.None)
    {
        string header = filling != EBaitFilling.None
            ? $"<b>Baza:</b> {BaitFillingCatalog.GetPolishName(filling)}\n"
            : string.Empty;

        switch(infoMode)
        {
            case AnimalInfoController.SpeciesInfoMode.Total:
                MakeInfoTextTotal(info, header);
                break;
            case AnimalInfoController.SpeciesInfoMode.Percentage:
                MakeInfoTextPercentage(info, header);
                break;
        }
    }

    private void MakeInfoTextTotal(Dictionary<EAnimalSpecies, int> info, string header)
    {
        infoText.text = header;

        foreach (var (s, p) in info)
        {
            infoText.text += $"{s}: {p}\n";
        }
    }

    private void MakeInfoTextPercentage(Dictionary<EAnimalSpecies, int> info, string header)
    {
        var sum = info.Values.Sum();

        infoText.text = header;

        if (sum <= 0)
            return;

        foreach (var (s, p) in info)
        {
            infoText.text += $"{s}: {(100f*p/sum).ToString("F2")}%\n";
        }
    }
}
