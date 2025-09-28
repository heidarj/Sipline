namespace Sipline.Domain.Aggregates;

public class HighlightAggregate
{
    public Guid EventId { get; init; }
    public Guid? TopBeerId { get; private set; }
    public double? TopBeerScore { get; private set; }
    public int TotalRatings { get; private set; }

    public HighlightAggregate(Guid eventId)
    {
        EventId = eventId;
    }

    public void UpdateCandidate(Guid beerId, double avgScore, int totalRatingsForBeer)
    {
        TotalRatings += 0; // placeholder until full aggregation logic
        if (TopBeerScore is null || avgScore > TopBeerScore)
        {
            TopBeerScore = avgScore;
            TopBeerId = beerId;
        }
    }
}
