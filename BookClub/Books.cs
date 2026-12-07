namespace BookClub;

public class Books
{
    public required string BookId { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string Isbn { get; set; }
    public required int PublishedYear { get; set; }
    public required string CategoryId { get; set; }
    public required bool Active { get; set; }

    public void Validate(DataStore data)
    {
        DataStore.Ensure(DataStore.HasText(Title) && DataStore.HasText(Author) &&
            DataStore.HasText(Isbn) && PublishedYear > 0 &&
            data.Categories.Any(c => c.CategoryId == CategoryId), "Hibás könyvadatok: " + BookId);
    }

    public void UpdateData(DataStore data, Books updated)
    {
        updated.Validate(data);
        Title = updated.Title; Author = updated.Author; Isbn = updated.Isbn;
        PublishedYear = updated.PublishedYear; CategoryId = updated.CategoryId;
    }

    public void Deactivate() => Active = false;
}
