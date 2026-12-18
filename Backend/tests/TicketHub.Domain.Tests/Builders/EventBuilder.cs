using Microsoft.Extensions.Time.Testing;

using TicketHub.Domain.Entities;
using TicketHub.Domain.Enums;

namespace TicketHub.Domain.Tests.Builders;

public class EventBuilder
{
    public static readonly DateTimeOffset Now = new(2030, 6, 1, 12, 0, 0, TimeSpan.Zero);

    private string _name = "Moulin Rouge";
    private string _description = "Some description";
    private Category _category = Category.Theatre;
    private DateTime _startDate = new DateTime(2030, 7, 25, 18, 0, 0, DateTimeKind.Unspecified);
    private DateTime _endDate = new DateTime(2030, 7, 25, 19, 0, 0, DateTimeKind.Unspecified);
    private Venue _venue = new VenueBuilder().Build();
    private TimeProvider _timeProvider = new FakeTimeProvider(Now);

    public EventBuilder WithName(string name) { _name = name; return this;}
    public EventBuilder WithDescription(string desc) { _description = desc; return this;}
    public EventBuilder WithCategory(Category category) { _category = category; return this;}
    public EventBuilder WithStartDate(DateTime startDate) { _startDate = startDate; return this;}
    public EventBuilder WithEndDate(DateTime endDate) { _endDate = endDate; return this;}
    public EventBuilder WithVenue(Venue venue) { _venue = venue; return this;}
    public EventBuilder WithTimeProvider(TimeProvider timeProvider) {_timeProvider = timeProvider; return this;}

    public Event Build() => Event.Create(_name, _startDate, _endDate, _venue, _category, _timeProvider, _description);
    public Event BuildPublished() 
    { 
        var ev = Build();
        ev.Publish();
        return ev;
    }

    public Event BuildCancelled() 
    { 
        var ev = Build();
        ev.Cancel();
        return ev;
    }
}
