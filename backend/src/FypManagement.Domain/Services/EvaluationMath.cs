using FypManagement.Domain.Common;

namespace FypManagement.Domain.Services;

public sealed record CriterionScoreInput(
    Guid CriterionId,
    string CriterionName,
    decimal MaxScore,
    decimal Weight,
    IReadOnlyList<decimal> EvaluatorScores);

public sealed record CriterionResultSummary(
    Guid CriterionId,
    string CriterionName,
    decimal MaxScore,
    decimal Weight,
    decimal AverageScore,
    decimal WeightedPercentage);

/// <summary>
/// Authoritative decimal grade aggregation logic (SRS v1.1 §4.8, §6.5, FR-EVAL-02/04).
/// Never uses binary floating point.
/// </summary>
public static class EvaluationMath
{
    public static void ValidateRubricWeights(IEnumerable<decimal> weights)
    {
        var list = weights.ToList();
        if (list.Count == 0)
        {
            throw new DomainException("An active rubric must define at least one criterion.", "empty_rubric");
        }

        if (list.Any(w => w <= 0m))
        {
            throw new DomainException("Rubric criterion weights must be greater than zero.", "invalid_rubric_weight");
        }

        var sum = list.Sum();
        if (sum != 100.00m)
        {
            throw new DomainException($"Rubric weights must sum to 100.00 (currently {sum:0.00}).", "rubric_weights_sum_mismatch");
        }
    }

    public static void ValidateScore(decimal score, decimal maxScore)
    {
        if (maxScore <= 0m)
        {
            throw new DomainException("Criterion MaxScore must be greater than zero.", "invalid_max_score");
        }

        if (score < 0m || score > maxScore)
        {
            throw new DomainException($"Score must be between 0.00 and {maxScore:0.00}.", "score_out_of_range");
        }
    }

    public static (decimal FinalScoreOutOf100, IReadOnlyList<CriterionResultSummary> Breakdown) ComputeWeightedTotal(
        IReadOnlyList<CriterionScoreInput> criteria)
    {
        ValidateRubricWeights(criteria.Select(c => c.Weight));

        var breakdown = new List<CriterionResultSummary>(criteria.Count);
        decimal totalWeighted = 0m;

        foreach (var criterion in criteria)
        {
            if (criterion.MaxScore <= 0m)
            {
                throw new DomainException("Criterion MaxScore must be greater than zero.", "invalid_max_score");
            }

            foreach (var s in criterion.EvaluatorScores)
            {
                ValidateScore(s, criterion.MaxScore);
            }

            var average = criterion.EvaluatorScores.Count == 0
                ? 0m
                : decimal.Round(criterion.EvaluatorScores.Average(), 2, MidpointRounding.AwayFromZero);

            var weighted = decimal.Round(
                (average / criterion.MaxScore) * criterion.Weight,
                2,
                MidpointRounding.AwayFromZero);

            totalWeighted += weighted;
            breakdown.Add(new CriterionResultSummary(
                criterion.CriterionId,
                criterion.CriterionName,
                criterion.MaxScore,
                criterion.Weight,
                average,
                weighted));
        }

        return (decimal.Round(totalWeighted, 2, MidpointRounding.AwayFromZero), breakdown);
    }
}
