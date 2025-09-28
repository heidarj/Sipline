namespace Sipline.Domain.Ratings;

public class Rating
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EventId { get; init; }
    public Guid BeerId { get; init; }
    public Guid UserId { get; init; }
    public int Score { get; private set; }
    public int Revision { get; private set; } = 1;
    public DateTimeOffset CreatedUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedUtc { get; private set; }
    public bool Locked { get; private set; } // set when event closed

    public Rating(Guid eventId, Guid beerId, Guid userId, int score)
    {
        EventId = eventId;
        BeerId = beerId;
        UserId = userId;
        SetScore(score);
    }

    private void SetScore(int score)
    {
        if (score is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(score));
        Score = score;
    }

    public void Edit(int newScore)
    {
        if (Locked) throw new InvalidOperationException("Rating locked");
        SetScore(newScore);
        Revision += 1;
        UpdatedUtc = DateTimeOffset.UtcNow;
    }

    public void Lock() => Locked = true;
}
