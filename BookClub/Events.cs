namespace BookClub;

public class Events
{
    public required string EventId { get; set; }
    public required string ClubId { get; set; }
    public required string BookId { get; set; }
    public required string Title { get; set; }
    public required DateTime DateTime { get; set; }
    public required string Location { get; set; }
    public required int MaxCapacity { get; set; }
    public required DateTime Deadline { get; set; }
    public required bool Active { get; set; }

    public int GetAvailablePlaces(DataStore data) =>
        MaxCapacity - data.Registrations.Count(r => r.EventId == EventId && r.Status == "confirmed");
    public bool IsRegistrationOpen(DateTime now) => Active && DateTime > now && Deadline >= now;
    public void Cancel() => Active = false;

    public void PromoteWaitlisted(DataStore data)
    {
        if (!Active || GetAvailablePlaces(data) <= 0) return;
        var next = data.Registrations.Where(r => r.EventId == EventId && r.Status == "waitlisted")
            .OrderBy(r => r.RegisteredAt).FirstOrDefault();
        next?.Confirm();
    }

    public void Validate(DataStore data)
    {
        DataStore.Ensure(data.Clubs.Any(c => c.ClubId == ClubId) &&
            data.Books.Any(b => b.BookId == BookId), "Hibás eseményhivatkozás: " + EventId);
        DataStore.Ensure(DataStore.HasText(Title) && DataStore.HasText(Location) &&
            MaxCapacity > 0 && Deadline < DateTime, "Hibás esemény: " + EventId);
        DataStore.Ensure(GetAvailablePlaces(data) >= 0, "Az esemény létszáma túllépte a kapacitást: " + EventId);
        DataStore.Ensure(!Active || GetAvailablePlaces(data) == 0 ||
            !data.Registrations.Any(r => r.EventId == EventId && r.Status == "waitlisted"),
            "Szabad hely mellett várólista van: " + EventId);
    }

    public void ValidateForCreation(DataStore data, DateTime now)
    {
        Validate(data);
        DataStore.Ensure(Active && DateTime >= now && Deadline >= now &&
            data.Clubs.Any(c => c.ClubId == ClubId && c.Active) &&
            data.Books.Any(b => b.BookId == BookId && b.Active), "Új esemény nem hozható létre.");
    }
}
