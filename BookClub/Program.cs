namespace BookClub;

public class Program
{
    private static DataStore data = null!;
    private static string dataPath = null!;

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        dataPath = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data.json");
        try { data = DataStore.Load(dataPath); }
        catch (Exception ex) { Console.WriteLine("Betöltési hiba: " + ex.Message); return; }

        while (true)
        {
            Console.WriteLine("\n=== KÖNYVKLUB RENDSZER ===");
            Console.WriteLine("1. Belépés tagként");
            Console.WriteLine("2. Belépés klubvezetőként");
            Console.WriteLine("3. Belépés adminisztrátorként");
            Console.WriteLine("0. Kilépés");
            try
            {
                switch (Read("Szerepkör"))
                {
                    case "1":
                        var member = SelectUser("member");
                        MemberMenu(new Member { MemberId = member.MemberId, Name = member.Name, Email = member.Email, Role = member.Role });
                        break;
                    case "2":
                        var leader = SelectUser("club_leader");
                        ClubLeaderMenu(new ClubLeader { MemberId = leader.MemberId, Name = leader.Name, Email = leader.Email, Role = leader.Role });
                        break;
                    case "3":
                        var adminUser = SelectUser("administrator");
                        AdministratorMenu(new Administrator { MemberId = adminUser.MemberId, Name = adminUser.Name, Email = adminUser.Email, Role = adminUser.Role });
                        break;
                    case "0": return;
                    default: Console.WriteLine("Érvénytelen menüpont."); break;
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }

    private static string Read(string label)
    {
        Console.Write(label + ": ");
        return Console.ReadLine() ?? "";
    }
    private static int ReadInt(string label) => int.Parse(Read(label));
    private static DateTime ReadDate(string label) => DateTime.Parse(Read(label + " (éééé-hh-nn óó:pp)"));

    private static T SelectItem<T>(IEnumerable<T> source, Func<T, string> display, string prompt)
    {
        var items = source.ToList();
        if (items.Count == 0) throw new InvalidOperationException("Nincs választható elem.");
        for (int i = 0; i < items.Count; i++)
            Console.WriteLine($"{i + 1}. {display(items[i])}");
        int index = ReadInt(prompt) - 1;
        if (index < 0 || index >= items.Count) throw new InvalidOperationException("Érvénytelen sorszám.");
        return items[index];
    }

    private static User SelectUser(string role) =>
        SelectItem(data.Members.Where(m => m.Role == role).OrderBy(m => m.Name),
            m => $"{m.Name} ({m.Email})", "Felhasználó sorszáma");

    private static Books SelectBook(bool activeOnly = false) =>
        SelectItem(data.Books.Where(b => !activeOnly || b.Active).OrderBy(b => b.Title),
            b => $"{b.Title} — {b.Author} | ISBN: {b.Isbn} | Aktív: {b.Active}", "Könyv sorszáma");

    private static Clubs SelectClub(IEnumerable<Clubs>? clubs = null) =>
        SelectItem((clubs ?? data.Clubs).OrderBy(c => c.Name),
            c => $"{c.Name} — {c.Description} | Aktív: {c.Active}", "Klub sorszáma");

    private static Categories SelectCategory() =>
        SelectItem(data.Categories.Where(c => c.Active).OrderBy(c => c.Name),
            c => c.Name, "Kategória sorszáma");

    private static Events SelectEvent(IEnumerable<Events>? events = null) =>
        SelectItem((events ?? data.Events).OrderBy(e => e.DateTime),
            e => $"{e.Title} | {e.DateTime:g} | {e.Location}", "Esemény sorszáma");

    private static Registrations SelectRegistration(IEnumerable<Registrations> registrations) =>
        SelectItem(registrations.OrderBy(r => r.RegisteredAt),
            r => $"Esemény: {data.Events.First(e => e.EventId == r.EventId).Title} | Állapot: {r.Status} | Jelentkezés ideje: {r.RegisteredAt:g}",
            "Jelentkezés sorszáma");

    private static void ShowEvents(IEnumerable<Events> events)
    {
        var list = events.OrderBy(e => e.DateTime).ToList();
        if (list.Count == 0) { Console.WriteLine("Nincs megjeleníthető esemény."); return; }
        for (int i = 0; i < list.Count; i++)
            Console.WriteLine($"{i + 1}. {list[i].Title} | {list[i].DateTime:g} | {list[i].Location} | Szabad helyek: {list[i].GetAvailablePlaces(data)}");
    }

    private static void ShowBooks()
    {
        var list = data.Books.OrderBy(b => b.Title).ToList();
        if (list.Count == 0) { Console.WriteLine("Nincs megjeleníthető könyv."); return; }
        for (int i = 0; i < list.Count; i++)
            Console.WriteLine($"{i + 1}. {list[i].Title} — {list[i].Author}, {list[i].PublishedYear}, ISBN: {list[i].Isbn}, Aktív: {list[i].Active}");
    }

    private static void ShowClubs(IEnumerable<Clubs> clubs)
    {
        var list = clubs.OrderBy(c => c.Name).ToList();
        if (list.Count == 0) { Console.WriteLine("Nincs megjeleníthető klub."); return; }
        for (int i = 0; i < list.Count; i++)
            Console.WriteLine($"{i + 1}. {list[i].Name} — {list[i].Description}, Aktív: {list[i].Active}");
    }

    private static void ShowRegistrations(IEnumerable<Registrations> registrations)
    {
        var list = registrations.OrderBy(r => r.RegisteredAt).ToList();
        if (list.Count == 0) { Console.WriteLine("Nincs megjeleníthető jelentkezés."); return; }
        for (int i = 0; i < list.Count; i++)
            Console.WriteLine($"{i + 1}. {data.Events.First(e => e.EventId == list[i].EventId).Title} | {list[i].Status} | {list[i].RegisteredAt:g}");
    }

    private static void ShowReviews()
    {
        if (data.Reviews.Count == 0) { Console.WriteLine("Nincs megjeleníthető értékelés."); return; }
        foreach (var review in data.Reviews.OrderBy(r => r.Timestamp))
            Console.WriteLine($"{data.Books.First(b => b.BookId == review.BookId).Title} | {review.Rating}/10 | {review.Comment} | {review.Timestamp:g}");
    }

    private static void Save() => data.Save(dataPath);

    private static void MemberMenu(Member member)
    {
        while (true)
        {
            Console.WriteLine($"\n=== TAG: {member.Name} ===");
            Console.WriteLine("1. Aktív klubok megtekintése\n2. Csatlakozás klubhoz\n3. Események keresése\n4. Jelentkezés eseményre\n5. Saját jelentkezések\n6. Jelentkezés lemondása\n7. Könyvek megtekintése\n8. Könyv értékelése\n9. Értékelések megtekintése\n10. Klubjaim eseményei\n0. Vissza");
            try
            {
                switch (Read("Művelet"))
                {
                    case "1": ShowClubs(member.SearchClub(data)); break;
                    case "2":
                        ShowClubs(member.SearchClub(data));
                        member.JoinClub(SelectClub(member.SearchClub(data)));
                        Save(); break;
                    case "3": ShowEvents(member.SearchEvents(data)); break;
                    case "4":
                        var availableEvents = member.SearchEvents(data).ToList();
                        ShowEvents(availableEvents);
                        member.RegisterForEvent(data, SelectEvent(availableEvents).EventId);
                        Save(); break;
                    case "5": ShowRegistrations(member.GetMyRegistrations(data)); break;
                    case "6":
                        var myRegistrations = member.GetMyRegistrations(data).Where(r => r.Status != "cancelled").ToList();
                        ShowRegistrations(myRegistrations);
                        member.CancelRegistration(data, SelectRegistration(myRegistrations));
                        Save(); break;
                    case "7": ShowBooks(); break;
                    case "8":
                        ShowBooks();
                        var book = SelectBook();
                        member.ReviewBook(data, book, ReadInt("Értékelés (1-10)"), Read("Komment"));
                        Save(); break;
                    case "9": ShowReviews(); break;
                    case "10": ShowEvents(member.GetMyClubEvents(data)); break;
                    case "0": return;
                    default: Console.WriteLine("Érvénytelen menüpont."); break;
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }

    private static void ClubLeaderMenu(ClubLeader leader)
    {
        while (true)
        {
            Console.WriteLine($"\n=== KLUBVEZETŐ: {leader.Name} ===");
            Console.WriteLine("1. Saját klubok\n2. Új klub létrehozása\n3. Klub inaktiválása\n4. Saját események\n5. Új esemény létrehozása\n6. Esemény lemondása\n7. Klub jelentkezései\n0. Vissza");
            try
            {
                var clubs = leader.GetMyClubs(data).ToList();
                var events = leader.GetMyEvents(data).ToList();
                switch (Read("Művelet"))
                {
                    case "1": ShowClubs(clubs); break;
                    case "2":
                        var category = SelectCategory();
                        leader.CreateClub(data, Read("Klub neve"), Read("Description"), category);
                        Save(); break;
                    case "3":
                        ShowClubs(clubs);
                        leader.DeactivateClub(SelectClub(clubs));
                        Save(); break;
                    case "4": ShowEvents(events); break;
                    case "5":
                        var activeClubs = clubs.Where(c => c.Active).ToList();
                        ShowClubs(activeClubs);
                        var selectedClub = SelectClub(activeClubs);
                        ShowBooks();
                        var selectedBook = SelectBook(true);
                        leader.CreateEvent(data, new Events
                        {
                            EventId = DataStore.NewId("E"), ClubId = selectedClub.ClubId,
                            BookId = selectedBook.BookId, Title = Read("Esemény címe"),
                            DateTime = ReadDate("Esemény időpontja"), Location = Read("Helyszín vagy link"),
                            MaxCapacity = ReadInt("Maximális létszám"), Deadline = ReadDate("Jelentkezési határidő"),
                            Active = true
                        });
                        Save(); break;
                    case "6":
                        ShowEvents(events);
                        leader.CancelEvent(data, SelectEvent(events));
                        Save(); break;
                    case "7": ShowRegistrations(leader.GetMyClubRegistrations(data)); break;
                    case "0": return;
                    default: Console.WriteLine("Érvénytelen menüpont."); break;
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }

    private static Books ReadBookData(string id, bool active)
    {
        var category = SelectCategory();
        return new Books
        {
            BookId = id, Title = Read("Title"), Author = Read("Author"), Isbn = Read("ISBN"),
            PublishedYear = ReadInt("Kiadás éve"), CategoryId = category.CategoryId, Active = active
        };
    }

    private static void AdministratorMenu(Administrator administrator)
    {
        while (true)
        {
            Console.WriteLine($"\n=== ADMINISZTRÁTOR: {administrator.Name} ===");
            Console.WriteLine("1. Könyvek megtekintése\n2. Új könyv felvétele\n3. Könyv módosítása\n4. Könyv inaktiválása\n5. Klubstatisztikák\n6. Legnépszerűbb könyvek\n7. Események megtekintése\n8. Jelentkezések megtekintése\n9. Értékelések megtekintése\n0. Vissza");
            try
            {
                switch (Read("Művelet"))
                {
                    case "1": ShowBooks(); break;
                    case "2":
                        administrator.AddBook(data, ReadBookData(DataStore.NewId("B"), true));
                        Save(); break;
                    case "3":
                        ShowBooks();
                        var bookToUpdate = SelectBook();
                        administrator.UpdateBook(data, ReadBookData(bookToUpdate.BookId, bookToUpdate.Active));
                        Save(); break;
                    case "4":
                        ShowBooks();
                        administrator.DeactivateBook(SelectBook());
                        Save(); break;
                    case "5":
                        foreach (var line in administrator.GetClubStatistics(data, ReadDate("Kezdődátum"), ReadDate("Záródátum")))
                            Console.WriteLine(line);
                        break;
                    case "6":
                        foreach (var line in administrator.GetTopBooks(data, ReadDate("Kezdődátum"), ReadDate("Záródátum")))
                            Console.WriteLine(line);
                        break;
                    case "7": ShowEvents(data.Events); break;
                    case "8": ShowRegistrations(data.Registrations); break;
                    case "9": ShowReviews(); break;
                    case "0": return;
                    default: Console.WriteLine("Érvénytelen menüpont."); break;
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }
}
