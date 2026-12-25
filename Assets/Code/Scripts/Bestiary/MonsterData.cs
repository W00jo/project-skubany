using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[Serializable]
public struct SpeciesPointRequirement
{
    public EAnimalSpecies species;
    [Min(0)] public int minPoints;
    [Min(0)] public int maxPoints;
    [Tooltip("Dystans punktowy poza zakresem [minPoints, maxPoints], przy którym dopasowanie spada do 0. Jeśli <= 0, wyliczany automatycznie.")]
    [Min(0f)] public float tolerance;
    [Min(0.01f)] public float weight;

    public float EffectiveWeight => weight > 0f ? weight : 1f;
}

[Serializable]
public struct PartCategoryRequirement
{
    public EPartCategory category;
    [Tooltip("True = wymagana kategoria części (min. minCount); False = kategoria niepożądana (musi wynosić 0).")]
    public bool mustHave;
    [Min(1)] public int minCount;
    [Min(0.01f)] public float weight;

    public int EffectiveMinCount => Mathf.Max(1, minCount);
    public float EffectiveWeight => weight > 0f ? weight : 1f;
}

[CreateAssetMenu(fileName = "MonsterData", menuName = "Scriptable Objects/Bestiary & Quests/Monster Data")]
public class MonsterData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string id = "potwor_1";
    [SerializeField] private string monsterName = "POTWÓR 1";
    [TextArea(3, 6)]
    [SerializeField] private string description = "";

    [Header("Bestiary & Quest Rules")]
    [Range(0f, 100f)]
    [SerializeField] private float successThresholdPercent = 70f;
    [SerializeField] private bool isUnlockedByDefault = true;

    [Header("Desired Bait Stats (AnimalMaker Types)")]
    [SerializeField] private List<SpeciesPointRequirement> speciesRequirements = new();
    [SerializeField] private List<PartCategoryRequirement> categoryRequirements = new();

    public string Id => string.IsNullOrWhiteSpace(id) ? name : id;
    public string MonsterName => string.IsNullOrWhiteSpace(monsterName) ? name : monsterName;
    public string Description => description;
    public float SuccessThresholdPercent => successThresholdPercent;
    public bool IsUnlockedByDefault => isUnlockedByDefault;
    public IReadOnlyList<SpeciesPointRequirement> SpeciesRequirements => speciesRequirements;
    public IReadOnlyList<PartCategoryRequirement> CategoryRequirements => categoryRequirements;

    public string BuildRequirementsDisplayText()
    {
        var sb = new StringBuilder();

        sb.AppendLine("<b>Pożądane punkty gatunków (EAnimalSpecies):</b>");
        if (speciesRequirements == null || speciesRequirements.Count == 0)
        {
            sb.AppendLine("  - Brak specjalnych wymagań gatunkowych");
        }
        else
        {
            foreach (var req in speciesRequirements)
            {
                string rangeText = req.minPoints == req.maxPoints
                    ? $"{req.minPoints} pkt"
                    : $"{req.minPoints}–{req.maxPoints} pkt";

                sb.AppendLine($"  - <b>{GetPolishSpeciesLabel(req.species)}</b>: {rangeText}  <color=#9CA6B5>(waga {req.EffectiveWeight:0.#})</color>");
            }
        }

        sb.AppendLine();
        sb.AppendLine("<b>Wymagania kategorii części (EPartCategory):</b>");
        if (categoryRequirements == null || categoryRequirements.Count == 0)
        {
            sb.AppendLine("  - Brak specjalnych wymagań co do części");
        }
        else
        {
            foreach (var req in categoryRequirements)
            {
                string catLabel = GetPolishCategoryLabel(req.category);
                if (req.mustHave)
                {
                    string countText = req.EffectiveMinCount > 1
                        ? $"wymagane min. {req.EffectiveMinCount} szt."
                        : "wymagane";
                    sb.AppendLine($"  - <b>{catLabel}</b>: <color=#8EE09C>{countText}</color>  <color=#9CA6B5>(waga {req.EffectiveWeight:0.#})</color>");
                }
                else
                {
                    sb.AppendLine($"  - <b>{catLabel}</b>: <color=#F08A7E>niepożądane (0 szt.)</color>  <color=#9CA6B5>(waga {req.EffectiveWeight:0.#})</color>");
                }
            }
        }

        return sb.ToString().TrimEnd();
    }

    public static string GetPolishSpeciesLabel(EAnimalSpecies species)
    {
        return species switch
        {
            EAnimalSpecies.Sheep => "Owca (Sheep)",
            EAnimalSpecies.Duck => "Kaczka (Duck)",
            EAnimalSpecies.Goose => "Gęś (Goose)",
            EAnimalSpecies.Dog => "Pies (Dog)",
            EAnimalSpecies.Wolf => "Wilk (Wolf)",
            EAnimalSpecies.Horse => "Koń (Horse)",
            EAnimalSpecies.Cow => "Krowa (Cow)",
            EAnimalSpecies.Bear => "Niedźwiedź (Bear)",
            EAnimalSpecies.Tiger => "Tygrys (Tiger)",
            EAnimalSpecies.Robot => "Robot (Robot)",
            _ => species.ToString()
        };
    }

    public static string GetPolishCategoryLabel(EPartCategory category)
    {
        return category switch
        {
            EPartCategory.Body => "Tułów (Body)",
            EPartCategory.Head => "Głowa (Head)",
            EPartCategory.Leg => "Nogi (Leg)",
            EPartCategory.Tail => "Ogon (Tail)",
            EPartCategory.Wings => "Skrzydła (Wings)",
            _ => category.ToString()
        };
    }
}
