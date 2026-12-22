using TMPro;
using UnityEngine;

public class FilterCategoryController : MonoBehaviour
{
    [SerializeField] private FilterButton buttonPrefab;
    [SerializeField] private TextMeshProUGUI categoryName;
    [SerializeField] private RectTransform content;

    public void SetupCategory(CategoryData data)
    {
        categoryName.text = data.name;
        
        foreach(var obj in data.objects)
        {
            var button = Instantiate(buttonPrefab, content);

            button.Text = obj.name;
            button.OnSelectedSwitched += val => obj.value.Value = val;
        }
    }
}
