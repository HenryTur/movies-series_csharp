namespace Elokuvat.Api.Services.Rating;

public class WeightedAverageCalculator : IRatingCalculator
{
    public const int TrustedReviewThreshold = 3;
    public const int TrustedWeight = 2;
    public const int NormalWeight = 1;

    public double? Calculate(IReadOnlyCollection<RatingEntry> entries)
    {
        if (entries.Count == 0)
            return null;

        var totalWeight = entries.Sum(Weight);
        var weightedSum = entries.Sum(e => e.Rating * Weight(e));

        return Math.Round((double)weightedSum / totalWeight, 2);
    }

    private static int Weight(RatingEntry e) =>
        e.ReviewerReviewCount >= TrustedReviewThreshold ? TrustedWeight : NormalWeight;
}