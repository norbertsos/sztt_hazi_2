namespace Konyvklub.Core.Domain;

public class Review
{
    public required string Id { get; init; }
    public required string BookId { get; init; }
    public required string MemberId { get; init; }
    public int Rating { get; private set; }
    public string Comment { get; private set; } = "";
    public DateTime Timestamp { get; private set; }

    public Review(int rating, string comment, DateTime timestamp)
    {
        Rating = rating;
        Comment = comment;
        Timestamp = timestamp;
    }

    public void Update(int rating, string comment, DateTime now)
    {
        Rating = rating;
        Comment = comment;
        Timestamp = now;
    }
}
