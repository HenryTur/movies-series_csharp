using Elokuvat.Api.Services.Rating;

namespace Elokuvat.Tests.Calculators;

public class RatingCalculatorTests
{
    private readonly SimpleAverageCalculator _simple = new();
    private readonly WeightedAverageCalculator _weighted = new();

    [Fact]
    public void Simple_NoEntries_ReturnsNull()
        => Assert.Null(_simple.Calculate(Array.Empty<RatingEntry>()));

    [Fact]
    public void Simple_TwoRatings_ReturnsAverage()
    {
        var entries = new[] { new RatingEntry(5, 1), new RatingEntry(2, 1) };
        Assert.Equal(3.5, _simple.Calculate(entries));
    }

    [Fact]
    public void Simple_RoundsToTwoDecimals()
    {
        var entries = new[] { new RatingEntry(5, 1), new RatingEntry(4, 1), new RatingEntry(4, 1) };
        Assert.Equal(4.33, _simple.Calculate(entries));
    }

    [Fact]
    public void Weighted_NoEntries_ReturnsNull()
        => Assert.Null(_weighted.Calculate(Array.Empty<RatingEntry>()));

    [Fact]
    public void Weighted_TrustedReviewerCountsDouble()
    {
        // (5*2 + 2*1) / 3 = 4
        var entries = new[] { new RatingEntry(5, 3), new RatingEntry(2, 1) };
        Assert.Equal(4.0, _weighted.Calculate(entries));
    }

    [Fact]
    public void Weighted_ThresholdIsInclusive()
    {
        // Täsmälleen 3 arvostelua on jo luotettu
        var atThreshold = new[] { new RatingEntry(5, 3), new RatingEntry(1, 1) };
        var belowThreshold = new[] { new RatingEntry(5, 2), new RatingEntry(1, 1) };

        Assert.Equal(3.67, _weighted.Calculate(atThreshold));
        Assert.Equal(3.0, _weighted.Calculate(belowThreshold));
    }

    [Fact]
    public void Weighted_NoTrustedReviewers_EqualsSimpleAverage()
    {
        var entries = new[] { new RatingEntry(4, 1), new RatingEntry(2, 2), new RatingEntry(3, 1) };
        Assert.Equal(_simple.Calculate(entries), _weighted.Calculate(entries));
    }
}