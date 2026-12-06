using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Services;

public class ClubService(LibraryData data)
{
    public List<Club> ActiveClubs() => data.Clubs.Where(c => c.Active).OrderBy(c => c.Name).ToList();

    public List<Club> ClubsOf(Member member) => data.Clubs.Where(c => c.IsMember(member.Id)).OrderBy(c => c.Name).ToList();

    public List<Club> ClubsLedBy(Member leader) => data.Clubs.Where(c => c.LeaderId == leader.Id).OrderBy(c => c.Name).ToList();

    public void Join(Member member, string clubId)
    {
        var club = data.FindClub(clubId) ?? throw new BusinessRuleException("Nincs ilyen klub.");
        if (!club.Active)
            throw new BusinessRuleException("Inaktív klubhoz nem lehet csatlakozni.");
        if (club.IsMember(member.Id))
            throw new BusinessRuleException("Már tagja vagy ennek a klubnak.");
        club.AddMember(member.Id);
    }

    public Club Create(Member leader, string name, string description, string categoryId)
    {
        if (!leader.IsLeader())
            throw new BusinessRuleException("Klubot csak klubvezető hozhat létre.");
        name = Guard.Text(name, "név");
        description = Guard.Text(description, "leírás");
        if (data.Clubs.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new BusinessRuleException("Már van ilyen nevű klub.");
        var category = data.FindCategory(categoryId) ?? throw new BusinessRuleException("Nincs ilyen kategória.");
        if (!category.Active)
            throw new BusinessRuleException("Inaktív kategória nem választható.");

        var club = new Club
        {
            Id = data.NewId("C"),
            Name = name,
            Description = description,
            CategoryId = category.Id,
            LeaderId = leader.Id,
            MemberIds = { leader.Id },
        };
        data.Clubs.Add(club);
        return club;
    }

    public void Deactivate(Member leader, string clubId)
    {
        var club = data.FindClub(clubId) ?? throw new BusinessRuleException("Nincs ilyen klub.");
        if (club.LeaderId != leader.Id)
            throw new BusinessRuleException("Csak a saját klubodat inaktiválhatod.");
        if (!club.Active)
            throw new BusinessRuleException("A klub már inaktív.");
        club.Deactivate();
    }
}
