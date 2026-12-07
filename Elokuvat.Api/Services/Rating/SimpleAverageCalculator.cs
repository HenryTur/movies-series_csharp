namespace Elokuvat.Api.Services.Rating;

public class SimpleAverageCalculator : IRatingCalculator
{
    public double? Calculate(IReadOnlyCollection<RatingEntry> entries)
    {
        if (entries.Count == 0)
            return null;

        return Math.Round(entries.Average(e => e.Rating), 2);
    }
}