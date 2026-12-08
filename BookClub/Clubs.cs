namespace BookClub;

public class Clubs
{
    public required string ClubId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string CategoryId { get; set; }
    public required string LeaderId { get; set; }
    public required List<string> MemberIds { get; set; }
    public required bool Active { get; set; }

    public bool HasMember(string memberId) => MemberIds.Contains(memberId);

    public void AddMember(string memberId)
    {
        DataStore.Ensure(Active && !HasMember(memberId), "A klubhoz csatlakozás nem engedélyezett.");
        MemberIds.Add(memberId);
    }

    public void Deactivate() => Active = false;

    public void Validate(DataStore data)
    {
        DataStore.Ensure(DataStore.HasText(Name) && DataStore.HasText(Description) &&
            data.Categories.Any(c => c.CategoryId == CategoryId), "Hibás klub: " + ClubId);
        DataStore.Ensure(data.Members.Any(m => m.MemberId == LeaderId && m.Role == "club_leader"),
            "Hibás klubvezető: " + ClubId);
        DataStore.Ensure(MemberIds != null && MemberIds.Distinct().Count() == MemberIds.Count &&
            MemberIds.All(id => data.Members.Any(m => m.MemberId == id)), "Hibás klubtagság: " + ClubId);
    }
}
