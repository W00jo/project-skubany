using System;
using System.Collections.Generic;
using UnityEngine;

public class CategoryData
{
    public string name;

    public CategoryObject[] objects;

    public static CategoryData CreateData<T>(string categoryName, IEnumerable<T> objects, Func<T, string> getName, Action<T, bool> onValueChanged)
    {
        var data = new CategoryData();

        data.name = categoryName;
        var list = new List<CategoryObject>();

        foreach (var obj in objects)
        {
            var thisObj = obj;

            var categoryObject = new CategoryObject();

            var value = new Val<bool>(false);
            value.OnValueChanged += val => onValueChanged?.Invoke(thisObj, val);

            categoryObject.name = getName(obj);
            categoryObject.value = value;

            list.Add(categoryObject);
        }

        data.objects = list.ToArray();

        return data;
    }
}

public static class CategoryDataUtilities
{
    public static CategoryData CreateDataFromEnum<T>(string categoryName, HashSet<T> filter, Action<HashSet<T>> onChangedAction)
        where T : Enum
    {
        var value = Enum.GetValues(typeof(T));

        var enumList = new List<T>();

        foreach (var v in value)
            enumList.Add((T)v);

        return CategoryData.CreateData(categoryName, enumList,
            obj => obj.ToString(),
            (obj, val) => ToggleFilter(obj, val, filter, onChangedAction));
    }

    public static void ToggleFilter<T>(T filterObj, bool active, HashSet<T> filterSet, Action<HashSet<T>> onChangedAction)
    {
        if (active)
        {
            filterSet.Add(filterObj);
        }
        else
        {
            filterSet.Remove(filterObj);
        }

        onChangedAction?.Invoke(filterSet);
    }
}
