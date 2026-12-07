namespace BookClub;

public class Reviews
{
    public required string ReviewId { get; set; }
    public required string BookId { get; set; }
    public required string MemberId { get; set; }
    public required int Rating { get; set; }
    public required string Comment { get; set; }
    public required DateTime Timestamp { get; set; }

    public static void ValidateRating(int rating, string comment)
    {
        DataStore.Ensure(rating >= 1 && rating <= 10 && comment != null, "Hibás értékelés.");
    }

    public void Update(int rating, string comment)
    {
        ValidateRating(rating, comment);
        Rating = rating; Comment = comment; Timestamp = DateTime.Now;
    }

    public void Validate(DataStore data)
    {
        ValidateRating(Rating, Comment);
        DataStore.Ensure(data.Books.Any(b => b.BookId == BookId) &&
            data.Members.Any(m => m.MemberId == MemberId && m.Role == "member"),
            "Hibás értékeléshivatkozás: " + ReviewId);
    }
}
