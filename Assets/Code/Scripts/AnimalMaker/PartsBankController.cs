using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PartsBankController : MonoBehaviour
{
    [SerializeField] private PartsBankUI uiController;
    
    private readonly Dictionary<AnimalPartData, Val<int>> _partsAvailable = new ();

    public event Action<AnimalPartData> OnPartDataSelected;

    public void Initialize(FilterData filterData)
    {
        uiController.Initialize(_partsAvailable, filterData);

        uiController.OnPartSelected += OnPartSelected;
    }

    public void AddParts(params AnimalPartData[] dates)
    {
        foreach(var data in dates)
        {
            if (_partsAvailable.ContainsKey(data))
            {
                _partsAvailable[data].Value++;
            }
            else
            {
                _partsAvailable.Add(data, new Val<int>(1));
            }
        }

        uiController.RefreshView();
    }

    public void AddPart(AnimalPartData data, int amount)
    {
        if (_partsAvailable.ContainsKey(data))
        {
            _partsAvailable[data].Value+=amount;
        }
        else
        {
            _partsAvailable.Add(data, new Val<int>(amount));
        }

        uiController.RefreshView();
    }

    public void DecreaseAmount(AnimalPartData partData)
    {
        if(_partsAvailable.ContainsKey(partData))
        {
            _partsAvailable[partData].Value--;

            if (_partsAvailable[partData].Value == 0)
            {
                RemovePart(partData);
                uiController.RefreshView();
            }
        }
    }

    public void IncreaseAmount(AnimalPartData partData)
    {
        if (_partsAvailable.ContainsKey(partData))
        {
            _partsAvailable[partData].Value++;
        }
    }

    private void OnPartSelected(AnimalPartData partData)
    {
        OnPartDataSelected?.Invoke(partData);
    }

    private void RemovePart(AnimalPartData partData)
    {
        _partsAvailable.Remove(partData);
        uiController.ForceButtonDeselect();

        OnPartDataSelected?.Invoke(null);
    }

    public AnimalPartData FindData(AnimalPart part) => _partsAvailable.Keys.FirstOrDefault(data => data == part.DataReference);
}
