using TicketHub.Domain.Entities;
using TicketHub.Domain.Enums;
using TicketHub.Domain.Exceptions;
using TicketHub.Domain.Tests.Builders;
using TicketHub.Domain.ValueObjects;
using EventBuilder = TicketHub.Domain.Tests.Builders.EventBuilder;

namespace TicketHub.Domain.Tests;

public class EventTests
{
    [Fact]
    public void Create_WithValidProperties_ShouldCreate()
    {
        //Arrange
        string name = "Moulin Rouge";
        DateTime start = new DateTime(2030, 12, 25, 18, 0, 0);
        DateTime end = new DateTime(2030, 12, 25, 19, 0, 0);
        var venue = new VenueBuilder().Build();
        Category category = Category.Theatre;
        string description = "Some description";

        //Act
        var newEvent = new EventBuilder()
                        .WithName(name)
                        .WithStartDate(start)
                        .WithEndDate(end)
                        .WithVenue(venue)
                        .WithCategory(category)
                        .WithDescription(description)
                        .Build();

        //Assert
        Assert.Equal(name, newEvent.Name);
        Assert.Equal(category, newEvent.Category);
        Assert.Equal(start, newEvent.StartDate);
        Assert.Equal(end, newEvent.EndDate);
        Assert.Equal(EventStatus.Draft, newEvent.Status);
        Assert.Equal(venue.Id, newEvent.VenueId);
    }

    [Fact]
    public void Create_WithIcorectDate_ShouldThrowDomainException()
    {
        //Arrange
        DateTime start = new DateTime(2030, 5, 25, 18, 0, 0);
        DateTime end = new DateTime(2030, 5, 25, 21, 0, 0);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new EventBuilder().WithStartDate(start).WithEndDate(end).Build());
        Assert.Equal("Date has to be in the future", exception.Message);
    }

    [Fact]
    public void Create_WithEndDateBeforeStart_ShouldThrowDomainException()
    {
        //Arrange
        DateTime end = new DateTime(2030, 5, 23, 21, 0, 0);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new EventBuilder().WithEndDate(end).Build());
        Assert.Equal("End date has to be after start date", exception.Message);
    }

    [Fact]
    public void Create_WithVenueNull_ShouldThrowDomainException()
    {
        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new EventBuilder().WithVenue(null!).Build());
        Assert.Equal("Venue is not valid", exception.Message);
    }

    [Fact]
    public void Create_WithEmptyStringForName_ShouldThrowDomainException()
    {
        //Arrange
        string name = " ";

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new EventBuilder().WithName(name).Build());
        Assert.Equal("Name can not be empty.", exception.Message);
    }

    [Fact]
    public void Create_WithStartDateAndEndDateAreSame_ShouldThrowDomainException()
    {
        //Arrange
        DateTime start = new DateTime(2036, 12, 25, 18, 0, 0);
        DateTime end = new DateTime(2036, 12, 25, 18, 0, 0);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new EventBuilder().WithStartDate(start).WithEndDate(end).Build());
        Assert.Equal("End date has to be after start date", exception.Message);
    }

    [Fact]
    public void Create_WithStartInDstGap_ShouldThrowDomainException()
    {
        // Arrange
        DateTime start = new DateTime(2037, 3, 29, 2, 30, 0); // ne postoji u Parizu
        DateTime end = new DateTime(2037, 3, 29, 5, 0, 0);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new EventBuilder().WithStartDate(start).WithEndDate(end).Build());

        Assert.Equal("Date is not valid", exception.Message);
    }

    [Fact]
    public void Create_WithEndInDstGap_ShouldThrowDomainException()
    {
        // Arrange
        DateTime start = new DateTime(2037, 3, 29, 1, 0, 0); 
        DateTime end = new DateTime(2037, 3, 29, 2, 30, 0);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new EventBuilder().WithStartDate(start).WithEndDate(end).Build());

        Assert.Equal("Date is not valid", exception.Message);
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void Create_WithStartNotUnspecifiedKind_ShouldThrowDomainException(DateTimeKind kind)
    {
        // Arrange
        DateTime start = new DateTime(2032, 3, 29, 18, 0, 0, kind); 
        DateTime end = new DateTime(2032, 3, 29, 20, 30, 0);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new EventBuilder().WithStartDate(start).WithEndDate(end).Build());

        Assert.Equal("Dates must be local venue time without a time zone.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(201)]
    public void Create_WithNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        string name = new string('a', length);

        var exception = Assert.Throws<DomainException>(() => 
        new EventBuilder().WithName(name).Build());
        Assert.Equal("Name has to be between 3 and 200 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(200)]
    public void Create_WithNameLengthAtBoundary_ShouldCreate(int length)
    {
        //Arrange
        string name = new string('a', length);

        //Act
        var newEvent = new EventBuilder().WithName(name).Build();

        //Assert
        Assert.Equal(name, newEvent.Name);
    }

    [Fact]
    public void Publish_WhenEventStatusIsDraft_ShouldChangeEventStatusToPublished()
    {
        //Arrange
        var newEvent = new EventBuilder().Build();

        //Act
        newEvent.Publish();

        //Assert
        Assert.Equal(EventStatus.Published, newEvent.Status);
    }

    [Fact]
    public void Publish_WhenEventStatusIsPublished_ShouldThrowDomainException()
    {
        //Arrange
        var newEvent = new EventBuilder().BuildPublished();

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => newEvent.Publish());
        Assert.Equal("Event cannot be published", exception.Message);
    }

    [Fact]
    public void Publish_WhenEventStatusIsCanceled_ShouldThrowDomainException()
    {
        //Arrange
        var newEvent = new EventBuilder().BuildCancelled();

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => newEvent.Publish());
        Assert.Equal("Event cannot be published", exception.Message);
    }

    [Fact]
    public void Cancel_WhenEventStatusIsDraft_ShouldChangeEventStatusToCanceled()
    {
        //Arrange
        var newEvent = new EventBuilder().Build();

        //Act
        newEvent.Cancel();

        //Assert
        Assert.Equal(EventStatus.Cancelled, newEvent.Status);
    }

    [Fact]
    public void Cancel_WhenEventIsPublished_ShouldChangeEventStatusToCanceled()
    {
        //Arrange
        var newEvent = new EventBuilder().BuildPublished();

        //Act
        newEvent.Cancel();

        //Assert
        Assert.Equal(EventStatus.Cancelled, newEvent.Status);
    }

    [Fact]
    public void Cancel_WhenEventStatusIsCanceled_ShouldThrowDomainException()
    {
        //Arrange
        var newEvent = new EventBuilder().BuildCancelled();

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => newEvent.Cancel());
        Assert.Equal("Event cannot be canceled", exception.Message);
    }
}