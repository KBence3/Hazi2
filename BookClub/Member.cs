namespace BookClub;

public class Member : User
{
    public void JoinClub(Clubs club)
    {
        DataStore.Ensure(Role == "member", "A klubhoz csatlakozás nem engedélyezett.");
        club.AddMember(MemberId);
    }

    public IEnumerable<Events> SearchEvents(DataStore data)
    {
        var now = DateTime.Now;
        return data.Events.Where(e => e.IsRegistrationOpen(now) &&
            data.Clubs.Any(c => c.ClubId == e.ClubId && c.HasMember(MemberId)));
    }

    public void RegisterForEvent(DataStore data, string eventId)
    {
        var selectedEvent = SearchEvents(data).FirstOrDefault(e => e.EventId == eventId);
        DataStore.Ensure(Role == "member" && selectedEvent != null &&
            !data.Registrations.Any(r => r.EventId == eventId && r.MemberId == MemberId),
            "A jelentkezés nem engedélyezett.");

        data.Registrations.Add(new Registrations
        {
            RegistrationId = DataStore.NewId("REG"),
            EventId = eventId,
            MemberId = MemberId,
            RegisteredAt = DateTime.Now,
            Status = selectedEvent!.GetAvailablePlaces(data) > 0 ? "confirmed" : "waitlisted"
        });
    }

    public void CancelRegistration(DataStore data, Registrations registration)
    {
        var current = data.Registrations.FirstOrDefault(r =>
            r.RegistrationId == registration.RegistrationId && r.MemberId == MemberId);
        DataStore.Ensure(Role == "member" && current != null && current.Status != "cancelled",
            "A jelentkezés nem mondható le.");
        var selectedEvent = data.Events.First(e => e.EventId == current!.EventId);
        current.Cancel(data, selectedEvent);
    }

    public void ReviewBook(DataStore data, Books book, int rating, string comment)
    {
        DataStore.Ensure(Role == "member" && data.Books.Any(b => b.BookId == book.BookId) &&
            rating >= 1 && rating <= 10, "Hibás értékelés.");
        Reviews.ValidateRating(rating, comment);
        var review = data.Reviews.Find(r => r.BookId == book.BookId && r.MemberId == MemberId);
        if (review == null)
        {
            data.Reviews.Add(new Reviews
            {
                ReviewId = DataStore.NewId("REV"), BookId = book.BookId, MemberId = MemberId,
                Rating = rating, Comment = comment, Timestamp = DateTime.Now
            });
        }
        else review.Update(rating, comment);
    }

    public IEnumerable<Clubs> SearchClub(DataStore data) => data.Clubs.Where(c => c.Active);
    public IEnumerable<Events> GetMyClubEvents(DataStore data) =>
        data.Events.Where(e => data.Clubs.Any(c => c.ClubId == e.ClubId && c.HasMember(MemberId)));
    public IEnumerable<Registrations> GetMyRegistrations(DataStore data) =>
        data.Registrations.Where(r => r.MemberId == MemberId);

    public void UpdateReview(Reviews review, int rating, string comment)
    {
        DataStore.Ensure(review.MemberId == MemberId, "Csak a saját értékelésedet módosíthatod.");
        review.Update(rating, comment);
    }
}
