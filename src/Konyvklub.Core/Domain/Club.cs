namespace Konyvklub.Core.Domain;

public class Club
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string CategoryId { get; set; }
    public required string LeaderId { get; set; }
    public List<string> MemberIds { get; init; } = new();
    public bool Active { get; set; } = true;

    public bool IsMember(string memberId) => MemberIds.Contains(memberId);

    public void AddMember(string memberId)
    {
        if (!IsMember(memberId))
            MemberIds.Add(memberId);
    }

    public void Deactivate() => Active = false;
}
