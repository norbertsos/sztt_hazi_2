namespace Konyvklub.Core.Domain;

public class Member
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public MemberRole Role { get; set; }

    public bool IsLeader() => Role == MemberRole.ClubLeader;
}
