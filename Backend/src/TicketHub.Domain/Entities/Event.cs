using TicketHub.Domain.Enums;
using TicketHub.Domain.Exceptions;

namespace TicketHub.Domain.Entities;
public class Event
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Category Category { get; private set; }
    public DateTime StartDate { get; private set; } 
    public DateTime EndDate { get; private set; } 
    public int VenueId { get; private set; }
    public Venue? Venue { get; private set; }
    public EventStatus Status { get; private set; }
    
    private Event(string name, DateTime startDate, DateTime endDate,
    int venueId, Category category, EventStatus status, string? description)
    {
        Name = name;
        StartDate = startDate;
        EndDate = endDate;
        VenueId = venueId;
        Category = category;
        Status = status;
        Description = description ?? string.Empty;
    }

    public static Event Create(string name, DateTime startDate, DateTime endDate,
    Venue venue, Category category, TimeProvider timeProvider, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Name can not be empty.");
        }

        name = name.Trim();
        if (name.Length < 3 || name.Length > 200)
        {
            throw new DomainException("Name has to be between 3 and 200 characters.");
        }

        if(venue is null)
        {
            throw new DomainException("Venue is not valid");
        }

        EventTimeValidation(startDate, endDate, TimeZoneInfo.FindSystemTimeZoneById(venue.TimeZoneId), timeProvider);

        return new Event(name, startDate, endDate, venue.Id, category, EventStatus.Draft, description);
    }

    public void Publish()
    {
        if(Status != EventStatus.Draft)
        {
            throw new DomainException("Event cannot be published");
        }

        Status = EventStatus.Published;
    }

    public void Cancel()
    {
        if(Status != EventStatus.Draft && Status != EventStatus.Published)
        {
            throw new DomainException("Event cannot be canceled");
        }

        Status = EventStatus.Cancelled;
    }

    private static void EventTimeValidation(DateTime startDate, DateTime endDate, TimeZoneInfo timeZoneInfo, TimeProvider timeProvider)
    {
        if (startDate.Kind != DateTimeKind.Unspecified || endDate.Kind != DateTimeKind.Unspecified)
        {
            throw new DomainException("Dates must be local venue time without a time zone.");
        }

        if(timeZoneInfo.IsInvalidTime(startDate) || timeZoneInfo.IsInvalidTime(endDate))
        {
            throw new DomainException("Date is not valid");
        }

        var startUtc = TimeZoneInfo.ConvertTimeToUtc(startDate, timeZoneInfo);
        if(startUtc <= timeProvider.GetUtcNow().UtcDateTime)
        {
            throw new DomainException("Date has to be in the future");
        }

        var endUtc = TimeZoneInfo.ConvertTimeToUtc(endDate, timeZoneInfo);
        
        if(startUtc >= endUtc)
        {
            throw new DomainException("End date has to be after start date");
        }
    }
}