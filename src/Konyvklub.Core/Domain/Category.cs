namespace Konyvklub.Core.Domain;

public class Category
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public bool Active { get; set; } = true;
}
