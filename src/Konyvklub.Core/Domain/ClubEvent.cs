namespace Konyvklub.Core.Domain;

public class ClubEvent
{
    public required string Id { get; init; }
    public required string ClubId { get; init; }
    public required string BookId { get; init; }
    public required string Title { get; init; }
    public DateTime DateTime { get; init; }
    public required string Location { get; init; }
    public int MaxCapacity { get; init; }
    public DateTime Deadline { get; init; }
    public bool Active { get; set; } = true;

    public bool IsOpen(DateTime now) => Active && DateTime > now && Deadline >= now;

    public void Cancel() => Active = false;
}
