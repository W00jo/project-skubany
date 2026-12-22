using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using YNQ;

public class PartsBankUI : MonoBehaviour
{
    private class PartDataReferece
    {
        public AnimalPartData data;
        public Val<int> amount;

        public PartDataReferece(AnimalPartData data, Val<int> amount)
        {
            this.data = data;
            this.amount = amount;
        }
    }
    
    [SerializeField] private PartButton partDataButtonPrefab;
    [SerializeField] private RectTransform buttonsList;

    private readonly List<PartDataReferece> _references = new ();
    private readonly Dictionary<AnimalPartData, PartButton> _usedButtons = new();
    private FilterData _filterData;

    private Dictionary<AnimalPartData, Val<int>> _partsAvailable;
    private Dictionary<AnimalPartData, Val<int>> _filteredParts;
    private ObjectPool<PartButton> _buttonsPool;
    private PartButton _selectedButton;

    public event Action<AnimalPartData> OnPartSelected;

    private void Awake()
    {
        _buttonsPool = new ObjectPool<PartButton>(partDataButtonPrefab, 0, 100, buttonsList, new PoolSettings() {hideFlags = HideFlags.None });
    }

    public void Initialize(Dictionary<AnimalPartData, Val<int>> partsAvailable, FilterData filterData)
    {
        _partsAvailable = partsAvailable;
        _filterData = filterData;

        _filterData.OnDataChanged += RefreshView;

        RefreshView();
    }

    public void RefreshView()
    {
        UpdateFilters();
        PrepareReferencesData();

        _usedButtons.Clear();
        
        foreach(var b in _buttonsPool.PooledObjects)
        {
            b.gameObject.SetActive(false);
        }

        var index = 0;
        foreach(var refrence in _references)
        {
            var button = _buttonsPool.GetFreeObject();
            var data = refrence.data;

            button.Text = data.Name;
            button.SetAmount(refrence.amount.Value);

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => OnButtonSelected(button, data));

            refrence.amount.OnValueChanged += button.SetAmount;

            button.gameObject.SetActive(true);

            _usedButtons.Add(refrence.data, button);

            index++;
        }
    }

    public void ForceButtonDeselect()
    {
        if(_selectedButton) _selectedButton.RemoveSelection();
        _selectedButton = null;
    }


    private void PrepareReferencesData()
    {
        _references.Clear();
        
        foreach(var (data, amount) in _filteredParts)
        {
            _references.Add(new PartDataReferece(data, amount));
        }

        _references.Sort((a, b) => a.data.Name.CompareTo(b.data.Name));
    }

    private void OnButtonSelected(PartButton partButton, AnimalPartData partData)
    {
        if(_selectedButton) _selectedButton.RemoveSelection();
        _selectedButton = partButton;
        _selectedButton.SetAsSelected();

        OnPartSelected?.Invoke(partData);
    }

    public void UpdateFilters()
    {
        var filters = CreateFilters();

        _filteredParts = _partsAvailable
            .Where(kvp => filters.All(filter => filter(kvp.Key)))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }

    private List<Func<AnimalPartData, bool>> CreateFilters()
    {
        var filters = new List<Func<AnimalPartData, bool>>();

        if (_filterData.speciesFilter.filterSet.Count > 0)
        {
            filters.Add(data => data.SpeciesPoints.Keys.Any(_filterData.speciesFilter.filterSet.Contains));
        }

        if (_filterData.partCategoriesFilter.filterSet.Count > 0)
        {
            filters.Add(data => _filterData.partCategoriesFilter.filterSet.Contains(data.Category));
        }

        return filters;
    }
}
