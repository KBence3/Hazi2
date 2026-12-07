using System.Text.Json;

namespace BookClub;

public class DataStore
{
    public required List<Categories> Categories { get; set; }
    public required List<Books> Books { get; set; }
    public required List<User> Members { get; set; }
    public required List<Clubs> Clubs { get; set; }
    public required List<Events> Events { get; set; }
    public required List<Registrations> Registrations { get; set; }
    public required List<Reviews> Reviews { get; set; }

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static DataStore Load(string path)
    {
        var data = JsonSerializer.Deserialize<DataStore>(File.ReadAllText(path), Options);
        Ensure(data != null, "A JSON-fájl üres.");
        data!.Validate();
        return data;
    }

    public void Save(string path) => File.WriteAllText(path, JsonSerializer.Serialize(this, Options));

    public static void Ensure(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    public static bool HasText(string value) => !string.IsNullOrWhiteSpace(value);
    public static string NewId(string prefix) => prefix + Guid.NewGuid().ToString("N");

    private static void ValidateIds(IEnumerable<string> ids, string type)
    {
        Ensure(ids.All(HasText) && ids.Distinct().Count() == ids.Count(), "Hibás vagy ismétlődő azonosító: " + type);
    }

    public void Validate()
    {
        Ensure(Categories != null && Books != null && Members != null && Clubs != null &&
            Events != null && Registrations != null && Reviews != null, "Hiányzó adatlista.");
        Ensure(!Categories.Any(x => x == null) && !Books.Any(x => x == null) &&
            !Members.Any(x => x == null) && !Clubs.Any(x => x == null) &&
            !Events.Any(x => x == null) && !Registrations.Any(x => x == null) &&
            !Reviews.Any(x => x == null), "Üres rekord található.");
        ValidateIds(Categories.Select(x => x.CategoryId), "category");
        ValidateIds(Books.Select(x => x.BookId), "book");
        ValidateIds(Members.Select(x => x.MemberId), "member");
        ValidateIds(Clubs.Select(x => x.ClubId), "club");
        ValidateIds(Events.Select(x => x.EventId), "event");
        ValidateIds(Registrations.Select(x => x.RegistrationId), "registration");
        ValidateIds(Reviews.Select(x => x.ReviewId), "review");
        foreach (var category in Categories) Ensure(HasText(category.Name), "Üres kategórianév.");
        foreach (var book in Books) book.Validate(this);
        foreach (var member in Members)
            Ensure(HasText(member.Name) && HasText(member.Email) &&
                (member.Role == "member" || member.Role == "club_leader" || member.Role == "administrator"),
                "Hibás felhasználó: " + member.MemberId);
        foreach (var club in Clubs) club.Validate(this);
        foreach (var selectedEvent in Events) selectedEvent.Validate(this);
        foreach (var registration in Registrations) registration.Validate(this);
        Ensure(!Registrations.GroupBy(r => (r.EventId, r.MemberId)).Any(g => g.Count() > 1),
            "Duplicate registration.");
        foreach (var review in Reviews) review.Validate(this);
        Ensure(!Reviews.GroupBy(r => (r.BookId, r.MemberId)).Any(g => g.Count() > 1),
            "Duplicate review.");
    }
}
