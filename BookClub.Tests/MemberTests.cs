using BookClub;
using Xunit;

namespace KonyvKlub.Tests;

public class MemberTests
{
    [Fact]
    public void RegisterForEvent_WhenEventIsFull_GoesToWaitlist()
    {
        var data = TestData.Create();
        data.Events.Add(TestData.CreateEvent(capacity: 1));
        var member1 = TestData.CreateMember("M1");
        var member2 = TestData.CreateMember("M2");

        member1.RegisterForEvent(data, "E1");
        member2.RegisterForEvent(data, "E1");

        Assert.Equal("confirmed", data.Registrations.Single(r => r.MemberId == "M1").Status);
        Assert.Equal("waitlisted", data.Registrations.Single(r => r.MemberId == "M2").Status);
    }

    [Fact]
    public void RegisterForEvent_Twice_Throws()
    {
        var data = TestData.Create();
        data.Events.Add(TestData.CreateEvent());
        var member = TestData.CreateMember("M1");

        member.RegisterForEvent(data, "E1");

        Assert.Throws<InvalidOperationException>(() => member.RegisterForEvent(data, "E1"));
    }

    [Fact]
    public void RegisterForEvent_WhenNotClubMember_Throws()
    {
        var data = TestData.Create();
        data.Events.Add(TestData.CreateEvent());
        var member = TestData.CreateMember("M4");

        Assert.Throws<InvalidOperationException>(() => member.RegisterForEvent(data, "E1"));
    }

    [Fact]
    public void CancelRegistration_PromotesOldestWaitlistedRegistration()
    {
        var data = TestData.Create();
        var selectedEvent = TestData.CreateEvent(capacity: 1);
        data.Events.Add(selectedEvent);

        var confirmed = TestData.CreateRegistration("R1", "E1", "M1", "confirmed");
        var olderWaitlisted = TestData.CreateRegistration("R2", "E1", "M2", "waitlisted", DateTime.Now.AddDays(-2));
        var newerWaitlisted = TestData.CreateRegistration("R3", "E1", "M3", "waitlisted", DateTime.Now.AddDays(-1));
        data.Registrations.AddRange(new[] { confirmed, olderWaitlisted, newerWaitlisted });

        TestData.CreateMember("M1").CancelRegistration(data, confirmed);

        Assert.Equal("cancelled", confirmed.Status);
        Assert.Equal("confirmed", olderWaitlisted.Status);
        Assert.Equal("waitlisted", newerWaitlisted.Status);
    }

    [Fact]
    public void CancelRegistration_AfterDeadline_Throws()
    {
        var data = TestData.Create();
        var selectedEvent = TestData.CreateEvent(
            capacity: 1,
            dateTime: DateTime.Now.AddDays(-1),
            deadline: DateTime.Now.AddHours(-1));
        data.Events.Add(selectedEvent);
        var registration = TestData.CreateRegistration("R1", "E1", "M1", "confirmed");
        data.Registrations.Add(registration);

        Assert.Throws<InvalidOperationException>(() =>
            TestData.CreateMember("M1").CancelRegistration(data, registration));
    }

    [Fact]
    public void ReviewBook_WithRatingOutOfRange_Throws()
    {
        var data = TestData.Create();
        var member = TestData.CreateMember("M1");
        var book = data.Books.Single(b => b.BookId == "B1");

        Assert.Throws<InvalidOperationException>(() => member.ReviewBook(data, book, 0, "Hibás"));
        Assert.Throws<InvalidOperationException>(() => member.ReviewBook(data, book, 11, "Hibás"));
        Assert.Empty(data.Reviews);
    }
}
