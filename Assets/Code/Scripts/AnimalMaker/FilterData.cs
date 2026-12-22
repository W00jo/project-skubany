using System;
using UnityEngine;

public class FilterData
{
    public readonly EnumFilter<EAnimalSpecies> speciesFilter;
    public readonly EnumFilter<EPartCategory> partCategoriesFilter;

    public event Action OnDataChanged;

    public FilterData(EnumFilter<EAnimalSpecies> speciesFilter, EnumFilter<EPartCategory> partCategoriesFilter)
    {
        this.speciesFilter = speciesFilter;
        this.partCategoriesFilter = partCategoriesFilter;

        this.speciesFilter.OnFilterChanged += _ => OnDataChanged?.Invoke();
        this.partCategoriesFilter.OnFilterChanged += _ => OnDataChanged?.Invoke();

    }
}
