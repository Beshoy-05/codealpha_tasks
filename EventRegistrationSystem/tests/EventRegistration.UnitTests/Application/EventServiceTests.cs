using EventRegistration.Application.Common.Exceptions;
using EventRegistration.Application.DTOs.Events;
using EventRegistration.Application.Services;
using EventRegistration.Application.Validators;
using EventRegistration.Domain.Entities;
using EventRegistration.UnitTests.Helpers;

namespace EventRegistration.UnitTests.Application;

public sealed class EventServiceTests
{
    [Fact]
    public async Task GetEventsAsync_ReturnsPaginatedEventsOrderedByStartDate()
    {
        using var db = new SqliteTestDbContextFactory();
        var baseDate = new DateTime(2027, 5, 1, 10, 0, 0, DateTimeKind.Utc);

        db.Context.Events.AddRange(
            Event.Create("Event C", "Desc C", "Loc C", baseDate.AddDays(3), baseDate.AddDays(3).AddHours(2)),
            Event.Create("Event A", "Desc A", "Loc A", baseDate.AddDays(1), baseDate.AddDays(1).AddHours(2)),
            Event.Create("Event B", "Desc B", "Loc B", baseDate.AddDays(2), baseDate.AddDays(2).AddHours(2)));
        await db.Context.SaveChangesAsync();

        var service = new EventService(db.Context, new GetEventsQueryValidator(), new CreateEventRequestValidator());

        var page1 = await service.GetEventsAsync(new GetEventsQuery(PageNumber: 1, PageSize: 2));
        var page2 = await service.GetEventsAsync(new GetEventsQuery(PageNumber: 2, PageSize: 2));

        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.True(page1.HasNextPage);
        Assert.False(page1.HasPreviousPage);
        Assert.Equal(["Event A", "Event B"], page1.Items.Select(x => x.Title).ToArray());

        Assert.Single(page2.Items);
        Assert.Equal("Event C", page2.Items[0].Title);
        Assert.True(page2.HasPreviousPage);
        Assert.False(page2.HasNextPage);
    }

    [Fact]
    public async Task GetEventsAsync_WithInvalidPageSize_ThrowsRequestValidationException()
    {
        using var db = new SqliteTestDbContextFactory();
        var service = new EventService(db.Context, new GetEventsQueryValidator(), new CreateEventRequestValidator());

        await Assert.ThrowsAsync<RequestValidationException>(() =>
            service.GetEventsAsync(new GetEventsQuery(PageNumber: 1, PageSize: 200)));
    }

    [Fact]
    public async Task CreateEventAsync_WhenEndDateBeforeStartDate_ThrowsRequestValidationException()
    {
        using var db = new SqliteTestDbContextFactory();
        var service = new EventService(db.Context, new GetEventsQueryValidator(), new CreateEventRequestValidator());

        var request = new CreateEventRequest(
            Title: "Invalid Event",
            Description: "End before start",
            Location: "Online",
            StartDate: DateTime.UtcNow.AddDays(5),
            EndDate: DateTime.UtcNow.AddDays(4));

        await Assert.ThrowsAsync<RequestValidationException>(() => service.CreateEventAsync(request));
    }
}
