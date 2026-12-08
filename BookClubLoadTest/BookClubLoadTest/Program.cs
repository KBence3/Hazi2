using System.Diagnostics;
using System.Text.Json;
using BookClub;

// Terheléses teszt: nagy adatmennyiséggel tölti fel az alkalmazást, majd sok műveletet futtat,
// és mérésekkel jelzi, hol lassul le a rendszer.
//
// Használat: dotnet run -c Release -- [klubok száma] [tagok száma] [könyvek száma]
// Alapértelmezés: 50 klub, 2000 tag, 200 könyv (kb. 500 esemény, 7-8 ezer jelentkezés).

int clubCount = args.Length > 0 ? int.Parse(args[0]) : 50;
int memberCount = args.Length > 1 ? int.Parse(args[1]) : 2000;
int bookCount = args.Length > 2 ? int.Parse(args[2]) : 200;

var random = new Random(42); // rögzített mag: a futások összehasonlíthatók
var now = DateTime.Now;      // az alkalmazás is a valós időt használja (DateTime.Now)

Console.WriteLine($"Terheléses teszt: {clubCount} klub, {memberCount} tag, {bookCount} könyv");

// 1. Adatgenerálás (a mérésben nem szerepel)
string path = Path.GetTempFileName();
var generated = DataGenerator.WriteJsonFile(path, clubCount, memberCount, bookCount, random, now);
Console.WriteLine($"Generált adat: {generated.Events} esemény, {generated.Registrations} jelentkezés, " +
                  $"{generated.Reviews} értékelés, JSON mérete: {new FileInfo(path).Length / 1024 / 1024} MB\n");

// 2. Betöltés és ellenőrzés
DataStore data = null!;
Measure("Betöltés + ellenőrzés", 1, () => data = DataStore.Load(path));
File.Delete(path);

// A betöltött felhasználókból szerepkör szerinti objektumok készülnek (ahogy a Program.cs is csinálja)
var members = data.Members.Where(u => u.Role == "member").ToDictionary(u => u.MemberId,
    u => new Member { MemberId = u.MemberId, Name = u.Name, Email = u.Email, Role = u.Role });
var leaders = data.Members.Where(u => u.Role == "club_leader").ToDictionary(u => u.MemberId,
    u => new ClubLeader { MemberId = u.MemberId, Name = u.Name, Email = u.Email, Role = u.Role });
var admin = new Administrator { MemberId = "A1", Name = "Admin", Email = "admin@example.com", Role = "administrator" };

var memberList = members.Values.ToList();
var clubsById = data.Clubs.ToDictionary(c => c.ClubId);
var eventsById = data.Events.ToDictionary(e => e.EventId);

// 3. Események keresése sok különböző taggal
int searchCount = 2000;
long found = 0;
Measure("Események keresése", searchCount, () =>
{
    for (int i = 0; i < searchCount; i++)
        found += memberList[random.Next(memberList.Count)].SearchEvents(data).Count();
});
Console.WriteLine($"    (átlag {found / searchCount} találat tagonként)");

// 4. Jelentkezések: olyan (tag, esemény) párok, ahol a tag a klub tagja és még nem jelentkezett
var registeredPairs = data.Registrations.Select(r => (r.EventId, r.MemberId)).ToHashSet();
var openEvents = data.Events.Where(e => e.IsRegistrationOpen(now)).ToList();
var pairs = new List<(Member Member, Events Event)>();
int attempts = 0;
while (pairs.Count < 3000 && attempts++ < 2_000_000)
{
    var ev = openEvents[random.Next(openEvents.Count)];
    var member = memberList[random.Next(memberList.Count)];
    if (clubsById[ev.ClubId].HasMember(member.MemberId) && registeredPairs.Add((ev.EventId, member.MemberId)))
        pairs.Add((member, ev));
}
int registrationsBefore = data.Registrations.Count;
Measure("Jelentkezés eseményre", pairs.Count, () =>
{
    foreach (var (member, ev) in pairs)
        member.RegisterForEvent(data, ev.EventId);
});
var newRegistrations = data.Registrations.Skip(registrationsBefore).ToList();
Console.WriteLine($"    (elfogadott: {newRegistrations.Count(r => r.Status == "confirmed")}, " +
                  $"várólistás: {newRegistrations.Count(r => r.Status == "waitlisted")})");

// 5. Lemondások (a felszabaduló helyeket a várólista tölti fel)
var toCancel = data.Registrations
    .Where(r => r.Status == "confirmed" && eventsById[r.EventId].IsRegistrationOpen(now))
    .Take(1500).ToList();
Measure("Jelentkezés lemondása", toCancel.Count, () =>
{
    foreach (var reg in toCancel)
        members[reg.MemberId].CancelRegistration(data, reg);
});

// 6. Új események létrehozása a klubvezetőkkel
int created = 0;
Measure("Esemény létrehozása", clubCount, () =>
{
    foreach (var club in data.Clubs.Take(clubCount).ToList())
    {
        leaders[club.LeaderId].CreateEvent(data, new Events
        {
            EventId = DataStore.NewId("E"), ClubId = club.ClubId,
            BookId = data.Books[random.Next(data.Books.Count)].BookId, Title = "Terhelési teszt est",
            DateTime = now.AddDays(100), Location = "Terem", MaxCapacity = 20,
            Deadline = now.AddDays(99), Active = true
        });
        created++;
    }
});

// 7. Értékelések leadása és módosítása
var reviewedPairs = data.Reviews.Select(r => (r.BookId, r.MemberId)).ToHashSet();
var newReviews = new List<(Member, Books)>();
attempts = 0;
while (newReviews.Count < 3000 && attempts++ < 2_000_000)
{
    var member = memberList[random.Next(memberList.Count)];
    var book = data.Books[random.Next(data.Books.Count)];
    if (reviewedPairs.Add((book.BookId, member.MemberId))) newReviews.Add((member, book));
}
int reviewsBefore = data.Reviews.Count;
Measure("Könyv értékelése", newReviews.Count, () =>
{
    foreach (var (member, book) in newReviews)
        member.ReviewBook(data, book, random.Next(1, 11), "Terhelési teszt");
});
var addedReviews = data.Reviews.Skip(reviewsBefore).ToList();
Measure("Értékelés módosítása", addedReviews.Count, () =>
{
    foreach (var review in addedReviews)
        members[review.MemberId].UpdateReview(review, random.Next(1, 11), "Módosítva");
});

// 8. Statisztikák a teljes időszakra (az eredmény lusta, ezért a ToList() járja végig)
var from = now.AddYears(-2);
var to = now.AddYears(2);
int clubStatCount = 3;   // a klubstatisztika lassú, ezért kevesebbszer futtatjuk
int bookStatCount = 20;
Measure("Legaktívabb klubok", clubStatCount, () =>
{
    for (int i = 0; i < clubStatCount; i++) admin.GetClubStatistics(data, from, to).ToList();
});
Measure("Toplistás könyvek", bookStatCount, () =>
{
    for (int i = 0; i < bookStatCount; i++) admin.GetTopBooks(data, from, to).ToList();
});

// 9. Összegzés
long memory = GC.GetTotalMemory(forceFullCollection: true) / 1024 / 1024;
GC.KeepAlive(data);
Console.WriteLine($"\nMemóriahasználat a teszt végén: kb. {memory} MB");
Console.WriteLine("A teszt hiba nélkül lefutott.");
return 0;

static void Measure(string name, int operations, Action action)
{
    var watch = Stopwatch.StartNew();
    action();
    watch.Stop();
    double perOperation = watch.Elapsed.TotalMilliseconds / operations;
    Console.WriteLine($"{name,-24} {operations,6} művelet  {watch.Elapsed.TotalMilliseconds,9:0} ms  ({perOperation:0.000} ms/művelet)");
}

public class GeneratedCounts
{
    public int Events { get; }
    public int Registrations { get; }
    public int Reviews { get; }

    public GeneratedCounts(int events, int registrations, int reviews)
    {
        Events = events;
        Registrations = registrations;
        Reviews = reviews;
    }
}

/// <summary>Érvényes, nagy méretű JSON-fájlt állít elő a feladat szerkezetében.</summary>
public static class DataGenerator
{
    public static GeneratedCounts WriteJsonFile(string path, int clubCount, int memberCount, int bookCount,
                                                Random random, DateTime now)
    {
        var categories = Enumerable.Range(1, 10)
            .Select(i => new { categoryId = $"CAT{i}", name = $"Kategória {i}", active = true }).ToList();

        var books = Enumerable.Range(1, bookCount).Select(i => new
        {
            bookId = $"B{i}", title = $"Könyv {i}", author = $"Szerző {i % 100}", isbn = $"978{i:D10}",
            publishedYear = 1950 + i % 70, categoryId = $"CAT{1 + i % 10}", active = true
        }).ToList();

        var users = new List<object>();
        for (int i = 1; i <= memberCount; i++)
            users.Add(new { memberId = $"M{i}", name = $"Tag {i}", email = $"m{i}@example.com", role = "member" });
        for (int i = 1; i <= clubCount; i++)
            users.Add(new { memberId = $"L{i}", name = $"Vezető {i}", email = $"l{i}@example.com", role = "club_leader" });

        var clubs = new List<object>();
        var events = new List<object>();
        var registrations = new List<object>();
        int eventNumber = 0, registrationNumber = 0;

        for (int c = 1; c <= clubCount; c++)
        {
            var memberIds = Enumerable.Range(1, memberCount).OrderBy(_ => random.Next()).Take(Math.Min(60, memberCount))
                                      .Select(i => $"M{i}").ToList();
            clubs.Add(new
            {
                clubId = $"C{c}", name = $"Klub {c}", description = "Teszt klub", categoryId = $"CAT{1 + c % 10}",
                leaderId = $"L{c}", memberIds = memberIds.Append($"L{c}").ToList(), active = true
            });

            for (int e = 0; e < 10; e++)
            {
                eventNumber++;
                // klubonként 5 már megtartott (a statisztikához) és 5 jövőbeli esemény (a jelentkezésekhez)
                bool past = e < 5;
                var dateTime = (past ? now.AddDays(-random.Next(5, 300)) : now.AddDays(random.Next(30, 330)))
                               .Date.AddHours(18);
                int capacity = random.Next(5, 31);
                events.Add(new
                {
                    eventId = $"E{eventNumber}", clubId = $"C{c}", bookId = $"B{1 + random.Next(bookCount)}",
                    title = $"Est {eventNumber}", dateTime = dateTime.ToString("s"), location = "Terem",
                    maxCapacity = capacity, deadline = dateTime.AddDays(-1).ToString("s"), active = true
                });

                // az első "capacity" jelentkező elfogadott, a többi várólistás
                var firstRegistration = past ? dateTime.AddDays(-20) : now.AddDays(-30);
                int applicants = Math.Min(memberIds.Count, random.Next(capacity / 2, capacity + 6));
                for (int a = 0; a < applicants; a++)
                {
                    registrationNumber++;
                    registrations.Add(new
                    {
                        registrationId = $"REG{registrationNumber}", eventId = $"E{eventNumber}",
                        memberId = memberIds[a], registeredAt = firstRegistration.AddMinutes(a).ToString("s"),
                        status = a < capacity ? "confirmed" : "waitlisted"
                    });
                }
            }
        }

        var reviews = new List<object>();
        int reviewNumber = 0;
        for (int b = 1; b <= bookCount; b++)
            foreach (int m in Enumerable.Range(1, memberCount).OrderBy(_ => random.Next()).Take(Math.Min(20, memberCount)))
            {
                reviewNumber++;
                reviews.Add(new
                {
                    reviewId = $"REV{reviewNumber}", bookId = $"B{b}", memberId = $"M{m}", rating = random.Next(1, 11),
                    comment = "Generált értékelés", timestamp = now.AddDays(-random.Next(1, 340)).ToString("s")
                });
            }

        var root = new { categories, books, members = users, clubs, events, registrations, reviews };
        File.WriteAllText(path, JsonSerializer.Serialize(root));
        return new GeneratedCounts(events.Count, registrations.Count, reviews.Count);
    }
}
