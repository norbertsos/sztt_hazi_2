namespace Konyvklub.Core.Domain;

public class Book
{
    public required string Id { get; init; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Isbn { get; set; }
    public int PublishedYear { get; set; }
    public required string CategoryId { get; set; }
    public bool Active { get; set; } = true;

    public void Deactivate() => Active = false;
}
