using System;
using UnityEngine;

public partial class FiltersController : MonoBehaviour
{
    [SerializeField] private FiltersControllerUI uiController;

    private FilterData _filterData;

    public FilterData FilterData => _filterData;

    public void Initialize()
    {
        _filterData = new FilterData(
            EnumFilterUtilities.CreateEnumFilter<EAnimalSpecies>("Animal Species"), 
            EnumFilterUtilities.CreateEnumFilter<EPartCategory>("Parts"));
        
        uiController.CreateCategory(_filterData.speciesFilter.data);
        uiController.CreateCategory(_filterData.partCategoriesFilter.data);
    }
}
