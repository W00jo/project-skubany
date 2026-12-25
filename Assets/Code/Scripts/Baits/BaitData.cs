using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

[CreateAssetMenu(fileName = "BaitData", menuName = "Scriptable Objects/Bestiary & Quests/Bait Data")]
public class BaitData : ScriptableObject, IBaitStatsProvider
{
    [SerializeField] private string baitId = "bait_custom";
    [SerializeField] private string displayName = "Przynęta testowa";
    [TextArea(2, 4)]
    [SerializeField] private string shortDescription;

    [Header("Composed from AnimalMaker Parts")]
    [SerializeField] private List<AnimalPartData> parts = new();

    [Header("Bait Base Filling")]
    [SerializeField] private EBaitFilling filling = EBaitFilling.None;

    [Header("Optional Extra Species Points")]
    [SerializeField] private SDictionary<EAnimalSpecies, int> bonusSpeciesPoints = new();

    [Header("Greybox Visual")]
    [SerializeField] private Color accentColor = new(0.85f, 0.65f, 0.3f, 1f);

    public string BaitId => baitId;
    public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
    public string ShortDescription => shortDescription;
    public IReadOnlyList<AnimalPartData> Parts => parts;
    public EBaitFilling Filling => filling;
    public Color AccentColor => accentColor;

    public Dictionary<EAnimalSpecies, int> GetSpeciesPoints()
    {
        var totals = new Dictionary<EAnimalSpecies, int>();

        if (parts != null)
        {
            foreach (var part in parts)
            {
                if (part == null || part.SpeciesPoints == null)
                    continue;

                foreach (var row in part.SpeciesPoints)
                {
                    if (totals.ContainsKey(row.key))
                        totals[row.key] += row.value;
                    else
                        totals[row.key] = row.value;
                }
            }
        }

        if (bonusSpeciesPoints != null)
        {
            foreach (var row in bonusSpeciesPoints)
            {
                if (totals.ContainsKey(row.key))
                    totals[row.key] += row.value;
                else
                    totals[row.key] = row.value;
            }
        }

        return totals;
    }

    public Dictionary<EPartCategory, int> GetPartCategoryCounts()
    {
        var counts = new Dictionary<EPartCategory, int>();

        if (parts == null)
            return counts;

        foreach (var part in parts)
        {
            if (part == null)
                continue;

            if (counts.ContainsKey(part.Category))
                counts[part.Category]++;
            else
                counts[part.Category] = 1;
        }

        return counts;
    }

    public string BuildStatsSummary()
    {
        var species = GetSpeciesPoints();
        var categories = GetPartCategoryCounts();
        var sb = new StringBuilder();

        if (species.Count > 0)
        {
            sb.Append("Gatunki: ");
            sb.Append(string.Join(", ", species
                .OrderByDescending(kvp => kvp.Value)
                .Select(kvp => $"{kvp.Key} ({kvp.Value})")));
        }

        if (categories.Count > 0)
        {
            if (sb.Length > 0)
                sb.Append(" | ");

            sb.Append("Części: ");
            sb.Append(string.Join(", ", categories
                .OrderBy(kvp => (int)kvp.Key)
                .Select(kvp => kvp.Value > 1 ? $"{kvp.Key} x{kvp.Value}" : kvp.Key.ToString())));
        }

        if (filling != EBaitFilling.None)
        {
            if (sb.Length > 0)
                sb.Append(" | ");

            sb.Append($"Baza: {BaitFillingCatalog.GetPolishName(filling)}");
        }

        return sb.ToString();
    }
}
