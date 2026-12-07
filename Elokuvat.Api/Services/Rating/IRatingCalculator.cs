namespace Elokuvat.Api.Services.Rating;

public record RatingEntry(int Rating, int ReviewerReviewCount);

public interface IRatingCalculator
{
    /// <summary>Palauttaa keskiarvon kahden desimaalin tarkkuudella, tai null jos arvosteluja ei ole.</summary>
    double? Calculate(IReadOnlyCollection<RatingEntry> entries);
}