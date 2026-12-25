using System.Collections.Generic;
using UnityEngine;

public class AnimalInfoControllerDawid : MonoBehaviour
{
    public enum SpeciesInfoMode
    {
        Total = 0,
        Percentage = 1
    }

    [SerializeField] private AnimalInfoUIDawid uiController;
    [SerializeField] private SpeciesInfoMode infoMode;
    [SerializeField] private TextButton changeInfoModeButton;

    private readonly Dictionary<EAnimalSpecies, int> _speciesInfo = new();
    private EBaitFilling _currentFilling = EBaitFilling.None;

    private void Start()
    {
        if (changeInfoModeButton != null)
            changeInfoModeButton.onClick.AddListener(SwitchInfoMode);
        UpdateButtonText();
        RefreshDisplay();
    }

    public void SetFilling(EBaitFilling filling)
    {
        _currentFilling = filling;
        RefreshDisplay();
    }

    public void AddInfo(Dictionary<EAnimalSpecies, int> info)
    {
        foreach (var (species, power) in info)
        {
            AddSpeciesPower(species, power);
        }

        RefreshDisplay();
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

        foreach (var s in toRemove)
        {
            _speciesInfo.Remove(s);
        }

        RefreshDisplay();
    }

    public void ResetInfo()
    {
        _speciesInfo.Clear();
        _currentFilling = EBaitFilling.None;
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        if (uiController != null)
            uiController.RefreshInfoText(_speciesInfo, infoMode, _currentFilling);
    }

    private void AddSpeciesPower(EAnimalSpecies species, int power)
    {
        if (_speciesInfo.ContainsKey(species))
            _speciesInfo[species] += power;
        else
            _speciesInfo.Add(species, power);
    }

    public void SwitchInfoMode()
    {
        infoMode = infoMode == SpeciesInfoMode.Total ? SpeciesInfoMode.Percentage : SpeciesInfoMode.Total;
        RefreshDisplay();
        UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        if (changeInfoModeButton != null)
            changeInfoModeButton.Text = infoMode == SpeciesInfoMode.Total ? "Switch to percentage" : "Switch to total";
    }
}
