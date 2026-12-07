namespace BookClub;

public class Administrator : User
{
    public Books AddBook(DataStore data, Books book)
    {
        DataStore.Ensure(book.Active && !data.Books.Any(b => b.BookId == book.BookId), "Hibás új könyv.");
        book.Validate(data);
        data.Books.Add(book);
        return book;
    }

    public Books UpdateBook(DataStore data, Books book)
    {
        var existing = data.Books.FirstOrDefault(b => b.BookId == book.BookId)
            ?? throw new InvalidOperationException("A könyv nem található.");
        existing.UpdateData(data, book);
        return existing;
    }

    public void DeactivateBook(Books book) => book.Deactivate();

    public IEnumerable<string> GetClubStatistics(DataStore data, DateTime startDate, DateTime endDate)
    {
        DataStore.Ensure(startDate.Date <= endDate.Date, "Hibás dátumtartomány.");
        return data.Clubs.Select(c => new
        {
            c.Name,
            Count = data.Registrations.Count(r => r.Status == "confirmed" &&
                data.Events.Any(e => e.EventId == r.EventId && e.ClubId == c.ClubId &&
                    e.Active && e.DateTime <= DateTime.Now &&
                    e.DateTime.Date >= startDate.Date && e.DateTime.Date <= endDate.Date))
        }).OrderByDescending(x => x.Count).Select(x => $"{x.Name}: {x.Count} registrations");
    }

    public IEnumerable<string> GetTopBooks(DataStore data, DateTime startDate, DateTime endDate)
    {
        DataStore.Ensure(startDate.Date <= endDate.Date, "Hibás dátumtartomány.");
        return data.Reviews.Where(r => r.Timestamp.Date >= startDate.Date && r.Timestamp.Date <= endDate.Date)
            .GroupBy(r => r.BookId)
            .Select(g => new
            {
                Title = data.Books.First(b => b.BookId == g.Key).Title,
                Average = g.Average(r => r.Rating), Count = g.Count()
            })
            .OrderByDescending(x => x.Average).ThenByDescending(x => x.Count)
            .Take(5).Select(x => $"{x.Title}: {x.Average:F2} ({x.Count} reviews)");
    }
}
