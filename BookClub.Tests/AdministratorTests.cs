using BookClub;
using Xunit;

namespace KonyvKlub.Tests;

public class AdministratorTests
{
    [Fact]
    public void DeactivateBook_KeepsTheBookAndItsReviews()
    {
        var data = TestData.Create();
        var book = data.Books.Single(b => b.BookId == "B1");
        var review = new Reviews
        {
            ReviewId = "REV1",
            BookId = "B1",
            MemberId = "M1",
            Rating = 8,
            Comment = "Teszt értékelés",
            Timestamp = DateTime.Now
        };
        data.Reviews.Add(review);

        TestData.CreateAdministrator().DeactivateBook(book);

        Assert.False(book.Active);
        Assert.Contains(book, data.Books);
        Assert.Contains(review, data.Reviews);
    }

    [Fact]
    public void GetClubStatistics_CountsOnlyConfirmedRegistrationsOfActiveEventsInThePeriod()
    {
        var data = TestData.Create();
        var start = DateTime.Now.Date.AddDays(-10);
        var end = DateTime.Now.Date.AddDays(-8);

        var event1 = TestData.CreateEvent("E1", "C1", capacity: 2,
            dateTime: start.AddHours(12), deadline: start.AddHours(10));
        var event2 = TestData.CreateEvent("E2", "C2",
            dateTime: end.AddHours(12), deadline: end.AddHours(10));
        var event3 = TestData.CreateEvent("E3", "C1",
            dateTime: start.AddDays(1).AddHours(12),
            deadline: start.AddDays(1).AddHours(10), active: false);
        var event4 = TestData.CreateEvent("E4", "C2",
            dateTime: end.AddDays(20).AddHours(12),
            deadline: end.AddDays(20).AddHours(10));

        data.Events.AddRange(new[] { event1, event2, event3, event4 });
        data.Registrations.AddRange(new[]
        {
            TestData.CreateRegistration("R1", "E1", "M1", "confirmed"),
            TestData.CreateRegistration("R2", "E1", "M2", "confirmed"),
            TestData.CreateRegistration("R3", "E1", "M3", "waitlisted"),
            TestData.CreateRegistration("R4", "E2", "M4", "confirmed"),
            TestData.CreateRegistration("R5", "E3", "M1", "confirmed"),
            TestData.CreateRegistration("R6", "E4", "M4", "confirmed")
        });

        var result = TestData.CreateAdministrator()
            .GetClubStatistics(data, start, end).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Klub 1: 2 registrations", result[0]);
        Assert.Equal("Klub 2: 1 registrations", result[1]);
    }

    [Fact]
    public void GetTopBooks_OrdersByAverageThenByReviewCountAndReturnsMaxFive()
    {
        var data = TestData.Create();
        var timestamp = DateTime.Now.AddDays(-1);

        data.Reviews.AddRange(new[]
        {
            CreateReview("R1", "B1", 8, timestamp),
            CreateReview("R2", "B1", 8, timestamp),
            CreateReview("R3", "B2", 10, timestamp),
            CreateReview("R4", "B3", 9, timestamp),
            CreateReview("R5", "B4", 8, timestamp),
            CreateReview("R6", "B5", 7, timestamp),
            CreateReview("R7", "B6", 6, timestamp)
        });

        var result = TestData.CreateAdministrator()
            .GetTopBooks(data, timestamp.Date, timestamp.Date).ToList();

        Assert.Equal(5, result.Count);
        Assert.Equal("Alapítvány: 10.00 (1 reviews)", result[0]);
        Assert.Equal("Inaktív könyv: 9.00 (1 reviews)", result[1]);
        Assert.Equal("Dűne: 8.00 (2 reviews)", result[2]);
        Assert.Equal("Könyv 4: 8.00 (1 reviews)", result[3]);
        Assert.Equal("Könyv 5: 7.00 (1 reviews)", result[4]);
    }

    private static Reviews CreateReview(string id, string bookId, int rating, DateTime timestamp) => new()
    {
        ReviewId = id,
        BookId = bookId,
        MemberId = "M1",
        Rating = rating,
        Comment = "Teszt",
        Timestamp = timestamp
    };
}
