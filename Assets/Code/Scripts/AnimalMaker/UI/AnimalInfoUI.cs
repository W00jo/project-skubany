using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimalInfoUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI infoText;

    public void RefreshInfoText(Dictionary<EAnimalSpecies, int> info)
    {
        infoText.text = string.Empty;

        foreach(var(s, p) in info)
        {
            infoText.text += $"{s}: {p}\n";
        }
    }
}
