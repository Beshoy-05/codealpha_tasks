using EventRegistration.Domain.Entities;
using EventRegistration.Domain.Exceptions;

namespace EventRegistration.UnitTests.Domain;

public sealed class EventTests
{
    [Fact]
    public void Create_WithValidData_SetsPropertiesAndUtcDates()
    {
        var start = new DateTime(2027, 3, 10, 9, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2027, 3, 10, 17, 0, 0, DateTimeKind.Utc);

        var ev = Event.Create("  .NET Conf  ", "  Annual conference  ", "  Cairo  ", start, end);

        Assert.NotEqual(Guid.Empty, ev.Id);
        Assert.Equal(".NET Conf", ev.Title);
        Assert.Equal("Annual conference", ev.Description);
        Assert.Equal("Cairo", ev.Location);
        Assert.Equal(start, ev.StartDate);
        Assert.Equal(end, ev.EndDate);
        Assert.Equal(DateTimeKind.Utc, ev.CreatedAt.Kind);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WhenEndDateIsNotAfterStartDate_ThrowsDomainException(int hourOffset)
    {
        var start = new DateTime(2027, 3, 10, 9, 0, 0, DateTimeKind.Utc);
        var end = start.AddHours(hourOffset);

        var ex = Assert.Throws<DomainException>(() =>
            Event.Create("Conf", "Desc", "Cairo", start, end));

        Assert.Contains("end date must be after", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("", "Desc", "Cairo")]
    [InlineData("Title", "   ", "Cairo")]
    [InlineData("Title", "Desc", "")]
    public void Create_WhenRequiredTextMissing_ThrowsDomainException(
        string title,
        string description,
        string location)
    {
        var start = new DateTime(2027, 3, 10, 9, 0, 0, DateTimeKind.Utc);
        var end = start.AddHours(2);

        Assert.Throws<DomainException>(() =>
            Event.Create(title, description, location, start, end));
    }
}
