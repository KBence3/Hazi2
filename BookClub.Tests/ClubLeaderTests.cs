using BookClub;
using Xunit;

namespace KonyvKlub.Tests;

public class ClubLeaderTests
{
    [Fact]
    public void CreateEvent_WithInactiveBook_Throws()
    {
        var data = TestData.Create();
        var newEvent = TestData.CreateEvent(bookId: "B3");

        Assert.Throws<InvalidOperationException>(() =>
            TestData.CreateLeader("L1").CreateEvent(data, newEvent));
        Assert.DoesNotContain(data.Events, e => e.EventId == newEvent.EventId);
    }

    [Fact]
    public void CreateEvent_WithDeadlineNotBeforeTheEvent_Throws()
    {
        var data = TestData.Create();
        var eventDate = DateTime.Now.AddDays(10);
        var newEvent = TestData.CreateEvent(
            dateTime: eventDate,
            deadline: eventDate);

        Assert.Throws<InvalidOperationException>(() =>
            TestData.CreateLeader("L1").CreateEvent(data, newEvent));
        Assert.DoesNotContain(data.Events, e => e.EventId == newEvent.EventId);
    }

    [Fact]
    public void CreateEvent_InAnotherLeadersClub_Throws()
    {
        var data = TestData.Create();
        var newEvent = TestData.CreateEvent(clubId: "C1");

        Assert.Throws<InvalidOperationException>(() =>
            TestData.CreateLeader("L2").CreateEvent(data, newEvent));
        Assert.DoesNotContain(data.Events, e => e.EventId == newEvent.EventId);
    }

    [Fact]
    public void CancelEvent_MakesTheEventInactiveButDoesNotDeleteIt()
    {
        var data = TestData.Create();
        var selectedEvent = TestData.CreateEvent();
        data.Events.Add(selectedEvent);
        var registration = TestData.CreateRegistration("R1", "E1", "M1", "confirmed");
        data.Registrations.Add(registration);

        TestData.CreateLeader("L1").CancelEvent(data, selectedEvent);

        Assert.False(selectedEvent.Active);
        Assert.Contains(selectedEvent, data.Events);
        Assert.Contains(registration, data.Registrations);
    }
}
