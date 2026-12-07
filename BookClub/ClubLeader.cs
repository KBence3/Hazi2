namespace BookClub;

public class ClubLeader : User
{
    public Clubs CreateClub(DataStore data, string name, string description, Categories category)
    {
        var club = new Clubs
        {
            ClubId = DataStore.NewId("C"), Name = name, Description = description,
            CategoryId = category.CategoryId, LeaderId = MemberId,
            MemberIds = new List<string> { MemberId }, Active = true
        };
        DataStore.Ensure(Role == "club_leader" && data.Categories.Any(c => c.CategoryId == category.CategoryId),
            "Hibás klubadatok.");
        club.Validate(data);
        DataStore.Ensure(!data.Clubs.Any(c => c.ClubId == club.ClubId), "Ismétlődő klubazonosító.");
        data.Clubs.Add(club);
        return club;
    }

    public void DeactivateClub(Clubs club)
    {
        DataStore.Ensure(Role == "club_leader" && club.LeaderId == MemberId, "Ez nem a saját klubod.");
        club.Deactivate();
    }

    public Events CreateEvent(DataStore data, Events newEvent)
    {
        var now = DateTime.Now;
        DataStore.Ensure(Role == "club_leader" &&
            data.Clubs.Any(c => c.ClubId == newEvent.ClubId && c.LeaderId == MemberId && c.Active),
            "Ez nem a saját aktív klubod.");
        newEvent.ValidateForCreation(data, now);
        DataStore.Ensure(!data.Events.Any(e => e.EventId == newEvent.EventId), "Ismétlődő eseményazonosító.");
        data.Events.Add(newEvent);
        return newEvent;
    }

    public void CancelEvent(DataStore data, Events selectedEvent)
    {
        DataStore.Ensure(Role == "club_leader" &&
            data.Clubs.Any(c => c.ClubId == selectedEvent.ClubId && c.LeaderId == MemberId),
            "Ez nem a saját eseményed.");
        selectedEvent.Cancel();
    }

    public IEnumerable<Clubs> GetMyClubs(DataStore data) => data.Clubs.Where(c => c.LeaderId == MemberId);
    public IEnumerable<Events> GetMyEvents(DataStore data) =>
        data.Events.Where(e => GetMyClubs(data).Any(c => c.ClubId == e.ClubId));
    public IEnumerable<Registrations> GetMyClubRegistrations(DataStore data) =>
        data.Registrations.Where(r => GetMyEvents(data).Any(e => e.EventId == r.EventId));
}
