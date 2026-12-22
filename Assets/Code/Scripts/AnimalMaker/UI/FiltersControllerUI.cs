using UnityEngine;

public class FiltersControllerUI : MonoBehaviour
{
    [SerializeField] private FilterCategoryController categoryPrefab;
    [SerializeField] private GameObject filtersObject;
    [SerializeField] private RectTransform context;

    public void CreateCategory(CategoryData data)
    {
        var category = Instantiate(categoryPrefab, context);
        category.SetupCategory(data);
    }

    public void ToggleVisibility()
    {
        filtersObject.SetActive(!filtersObject.activeSelf);
    }
}
