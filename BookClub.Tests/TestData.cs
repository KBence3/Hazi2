using BookClub;

namespace KonyvKlub.Tests;

public static class TestData
{
    public static DataStore Create()
    {
        var data = new DataStore
        {
            Categories = new List<Categories>
            {
                new() { CategoryId = "CAT01", Name = "Sci-Fi", Active = true }
            },
            Books = new List<Books>
            {
                CreateBook("B1", "Dűne"),
                CreateBook("B2", "Alapítvány"),
                CreateBook("B3", "Inaktív könyv", active: false),
                CreateBook("B4", "Könyv 4"),
                CreateBook("B5", "Könyv 5"),
                CreateBook("B6", "Könyv 6"),
                CreateBook("B7", "Könyv 7")
            },
            Members = new List<User>
            {
                CreateUser("M1", "member"),
                CreateUser("M2", "member"),
                CreateUser("M3", "member"),
                CreateUser("M4", "member"),
                CreateUser("L1", "club_leader"),
                CreateUser("L2", "club_leader"),
                CreateUser("A1", "administrator")
            },
            Clubs = new List<Clubs>
            {
                CreateClub("C1", "Klub 1", "L1", "M1", "M2", "M3"),
                CreateClub("C2", "Klub 2", "L2", "M4")
            },
            Events = new List<Events>(),
            Registrations = new List<Registrations>(),
            Reviews = new List<Reviews>()
        };

        return data;
    }

    public static Books CreateBook(string id, string title, bool active = true) => new()
    {
        BookId = id,
        Title = title,
        Author = "Teszt szerző",
        Isbn = id.PadRight(13, '0'),
        PublishedYear = 2000,
        CategoryId = "CAT01",
        Active = active
    };

    public static User CreateUser(string id, string role) => new()
    {
        MemberId = id,
        Name = id,
        Email = id + "@example.com",
        Role = role
    };

    public static Clubs CreateClub(string id, string name, string leaderId, params string[] members) => new()
    {
        ClubId = id,
        Name = name,
        Description = "Teszt klub",
        CategoryId = "CAT01",
        LeaderId = leaderId,
        MemberIds = members.ToList(),
        Active = true
    };

    public static Events CreateEvent(
        string id = "E1",
        string clubId = "C1",
        string bookId = "B1",
        int capacity = 10,
        DateTime? dateTime = null,
        DateTime? deadline = null,
        bool active = true) => new()
    {
        EventId = id,
        ClubId = clubId,
        BookId = bookId,
        Title = "Teszt esemény",
        DateTime = dateTime ?? DateTime.Now.AddDays(10),
        Location = "Könyvtár",
        MaxCapacity = capacity,
        Deadline = deadline ?? DateTime.Now.AddDays(9),
        Active = active
    };

    public static Registrations CreateRegistration(
        string id,
        string eventId,
        string memberId,
        string status,
        DateTime? registeredAt = null) => new()
    {
        RegistrationId = id,
        EventId = eventId,
        MemberId = memberId,
        RegisteredAt = registeredAt ?? DateTime.Now,
        Status = status
    };

    public static Member CreateMember(string id) => new()
    {
        MemberId = id,
        Name = id,
        Email = id + "@example.com",
        Role = "member"
    };

    public static ClubLeader CreateLeader(string id) => new()
    {
        MemberId = id,
        Name = id,
        Email = id + "@example.com",
        Role = "club_leader"
    };

    public static Administrator CreateAdministrator() => new()
    {
        MemberId = "A1",
        Name = "Admin",
        Email = "admin@example.com",
        Role = "administrator"
    };
}
