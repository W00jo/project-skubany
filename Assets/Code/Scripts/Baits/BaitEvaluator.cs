using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public struct RequirementEvaluationDetail
{
    public string label;
    public float normalizedScore;
    public float weight;
    public string discrepancy;
}

[Serializable]
public struct BaitEvaluationResult
{
    public float matchPercent;
    public int matchPercentRounded;
    public float thresholdPercent;
    public bool isSuccess;
    public bool hasFillingEvaluation;
    public EFillingEffectiveness fillingEffectiveness;
    public string feedback;
    public List<RequirementEvaluationDetail> details;
}

public static class BaitEvaluator
{
    public static BaitEvaluationResult Evaluate(
        MonsterData monster,
        IBaitStatsProvider bait,
        float? thresholdOverride = null)
    {
        float threshold = thresholdOverride ?? (monster != null ? monster.SuccessThresholdPercent : 70f);
        var details = new List<RequirementEvaluationDetail>();

        if (monster == null)
        {
            return new BaitEvaluationResult
            {
                matchPercent = 0f,
                matchPercentRounded = 0,
                thresholdPercent = threshold,
                isSuccess = false,
                feedback = "brak danych potwora",
                details = details
            };
        }

        if (bait == null)
        {
            return new BaitEvaluationResult
            {
                matchPercent = 0f,
                matchPercentRounded = 0,
                thresholdPercent = threshold,
                isSuccess = false,
                feedback = "nie trzymasz żadnej przynęty",
                details = details
            };
        }

        var speciesPoints = bait.GetSpeciesPoints() ?? new Dictionary<EAnimalSpecies, int>();
        var categoryCounts = bait.GetPartCategoryCounts() ?? new Dictionary<EPartCategory, int>();

        float weightedScoreSum = 0f;
        float totalWeight = 0f;
        var feedbackItems = new List<string>();

        if (monster.SpeciesRequirements != null)
        {
            foreach (var req in monster.SpeciesRequirements)
            {
                float weight = req.EffectiveWeight;
                int actual = speciesPoints.TryGetValue(req.species, out int pts) ? pts : 0;
                int min = Mathf.Min(req.minPoints, req.maxPoints);
                int max = Mathf.Max(req.minPoints, req.maxPoints);

                float score;
                string discrepancy = null;

                if (actual >= min && actual <= max)
                {
                    score = 1f;
                }
                else if (actual < min)
                {
                    float deficit = min - actual;
                    float scale = req.tolerance > 0f ? req.tolerance : Mathf.Max(1f, min);
                    score = Mathf.Clamp01(1f - deficit / scale);
                    discrepancy = $"za mało {MonsterData.GetPolishSpeciesLabel(req.species)} ({actual}/{min} pkt)";
                }
                else
                {
                    float excess = actual - max;
                    float scale = req.tolerance > 0f ? req.tolerance : Mathf.Max(1f, max);
                    score = Mathf.Clamp01(1f - excess / scale);
                    discrepancy = $"za dużo {MonsterData.GetPolishSpeciesLabel(req.species)} ({actual}/{max} pkt)";
                }

                weightedScoreSum += score * weight;
                totalWeight += weight;

                if (!string.IsNullOrEmpty(discrepancy))
                {
                    feedbackItems.Add(discrepancy);
                }

                details.Add(new RequirementEvaluationDetail
                {
                    label = req.species.ToString(),
                    normalizedScore = score,
                    weight = weight,
                    discrepancy = discrepancy ?? string.Empty
                });
            }
        }

        if (monster.CategoryRequirements != null)
        {
            foreach (var req in monster.CategoryRequirements)
            {
                float weight = req.EffectiveWeight;
                int actualCount = categoryCounts.TryGetValue(req.category, out int count) ? count : 0;
                int requiredMin = req.EffectiveMinCount;

                float score;
                string discrepancy = null;

                if (req.mustHave)
                {
                    if (actualCount >= requiredMin)
                    {
                        score = 1f;
                    }
                    else
                    {
                        score = 0f;
                        discrepancy = requiredMin > 1
                            ? $"za mało części {MonsterData.GetPolishCategoryLabel(req.category)} ({actualCount}/{requiredMin})"
                            : $"brak części {MonsterData.GetPolishCategoryLabel(req.category)}";
                    }
                }
                else
                {
                    if (actualCount == 0)
                    {
                        score = 1f;
                    }
                    else
                    {
                        score = 0f;
                        discrepancy = $"niepożądane części {MonsterData.GetPolishCategoryLabel(req.category)}";
                    }
                }

                weightedScoreSum += score * weight;
                totalWeight += weight;

                if (!string.IsNullOrEmpty(discrepancy))
                {
                    feedbackItems.Add(discrepancy);
                }

                details.Add(new RequirementEvaluationDetail
                {
                    label = req.category.ToString(),
                    normalizedScore = score,
                    weight = weight,
                    discrepancy = discrepancy ?? string.Empty
                });
            }
        }

        bool hasFillingEvaluation = false;
        EFillingEffectiveness fillingEffectiveness = EFillingEffectiveness.Effective;

        if (monster.HasFillingRules)
        {
            hasFillingEvaluation = true;
            float weight = monster.EffectiveFillingWeight;
            fillingEffectiveness = monster.EvaluateFillingEffectiveness(bait.Filling);

            float score;
            string discrepancy = null;
            string effectiveList = monster.FormatFillingList(monster.EffectiveFillings);
            string actualName = bait.Filling == EBaitFilling.None
                ? "brak"
                : BaitFillingCatalog.GetPolishName(bait.Filling);

            switch (fillingEffectiveness)
            {
                case EFillingEffectiveness.Effective:
                    score = 1f;
                    break;
                case EFillingEffectiveness.Ineffective:
                    score = 0.40f;
                    discrepancy = $"nieefektywna baza: {actualName} (efektywne: {effectiveList})";
                    feedbackItems.Add(discrepancy);
                    break;
                default: // Bad
                    score = 0f;
                    discrepancy = bait.Filling == EBaitFilling.None
                        ? $"brak bazy (efektywne: {effectiveList})"
                        : $"zła baza: {actualName} (efektywne: {effectiveList})";
                    feedbackItems.Add(discrepancy);
                    break;
            }

            weightedScoreSum += score * weight;
            totalWeight += weight;

            details.Add(new RequirementEvaluationDetail
            {
                label = $"Filling:{bait.Filling}({fillingEffectiveness})",
                normalizedScore = score,
                weight = weight,
                discrepancy = discrepancy ?? string.Empty
            });
        }

        float matchPercent = totalWeight > 0f
            ? Mathf.Clamp((weightedScoreSum / totalWeight) * 100f, 0f, 100f)
            : 100f;

        int rounded = Mathf.Clamp(Mathf.RoundToInt(matchPercent), 0, 100);
        bool isSuccess = matchPercent + 0.001f >= threshold;

        string feedback = feedbackItems.Count > 0
            ? string.Join(", ", feedbackItems.Take(4))
            : "idealne dopasowanie!";

        return new BaitEvaluationResult
        {
            matchPercent = matchPercent,
            matchPercentRounded = rounded,
            thresholdPercent = threshold,
            isSuccess = isSuccess,
            hasFillingEvaluation = hasFillingEvaluation,
            fillingEffectiveness = fillingEffectiveness,
            feedback = feedback,
            details = details
        };
    }
}
