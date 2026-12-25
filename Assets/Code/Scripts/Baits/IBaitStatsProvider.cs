using System.Collections.Generic;

public interface IBaitStatsProvider
{
    string DisplayName { get; }
    Dictionary<EAnimalSpecies, int> GetSpeciesPoints();
    Dictionary<EPartCategory, int> GetPartCategoryCounts();
}
