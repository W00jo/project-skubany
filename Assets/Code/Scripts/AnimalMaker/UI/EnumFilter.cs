using System;
using System.Collections.Generic;

public class EnumFilter<T>
    where T: Enum
{
    public CategoryData data;
    public Action<HashSet<T>> OnFilterChanged;
    public HashSet<T> filterSet;
}

public static class EnumFilterUtilities
{
    public static EnumFilter<T> CreateEnumFilter<T>(string name)
        where T : Enum
    {
        var filter = new EnumFilter<T>
        {
            filterSet = new()
        };

        filter.data = CategoryDataUtilities.CreateDataFromEnum(name, filter.filterSet, set => filter.OnFilterChanged?.Invoke(set));

        return filter;
    }
}