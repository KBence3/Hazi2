namespace BookClub;

public class Registrations
{
    public required string RegistrationId { get; set; }
    public required string EventId { get; set; }
    public required string MemberId { get; set; }
    public required DateTime RegisteredAt { get; set; }
    public required string Status { get; set; }

    public void Confirm()
    {
        DataStore.Ensure(Status == "waitlisted", "Csak várólistás jelentkezés fogadható el.");
        Status = "confirmed";
    }

    public void Cancel(DataStore data, Events selectedEvent)
    {
        DataStore.Ensure(EventId == selectedEvent.EventId && Status != "cancelled" &&
            DateTime.Now <= selectedEvent.Deadline, "A jelentkezés nem mondható le.");
        bool wasConfirmed = Status == "confirmed";
        Status = "cancelled";
        if (wasConfirmed) selectedEvent.PromoteWaitlisted(data);
    }

    public void Validate(DataStore data)
    {
        var selectedEvent = data.Events.Find(e => e.EventId == EventId);
        DataStore.Ensure(selectedEvent != null &&
            data.Members.Any(m => m.MemberId == MemberId && m.Role == "member"),
            "Hibás jelentkezéshivatkozás: " + RegistrationId);
        DataStore.Ensure(data.Clubs.Any(c => c.ClubId == selectedEvent!.ClubId && c.HasMember(MemberId)),
            "A jelentkező nem klubtag: " + RegistrationId);
        DataStore.Ensure(RegisteredAt <= selectedEvent!.Deadline &&
            (Status == "confirmed" || Status == "waitlisted" || Status == "cancelled"),
            "Hibás jelentkezés: " + RegistrationId);
    }
}
