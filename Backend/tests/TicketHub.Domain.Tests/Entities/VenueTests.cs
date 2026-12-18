using TicketHub.Domain.Entities;
using TicketHub.Domain.Exceptions;
using TicketHub.Domain.Tests.Builders;
using TicketHub.Domain.ValueObjects;

namespace TicketHub.Domain.Tests;
public class VenueTests
{
    [Fact]
    public void Create_WithValidProperties_ShouldCreateValidVenue()
    {
        //Arange
        string name = "Comique";
        Address address = new AddressBuilder().Build();
        int capacity = 300;
        string timeZoneId = "Europe/Paris";

        //Act
        var venue = new VenueBuilder()
                    .WithName(name)
                    .WithAddress(address)
                    .WithCapacity(capacity)
                    .WithTimeZoneId(timeZoneId)
                    .Build();

        //Assert
        Assert.Equal(name, venue.Name);
        Assert.Equal(capacity, venue.Capacity);
        Assert.Equal(address.City, venue.Address.City);
        Assert.Equal(timeZoneId, venue.TimeZoneId);
    }

    [Fact]
    public void Create_WithInvalidCapacity_ShouldThrowDomainException()
    {
        //Arange
        int capacity = -6;

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new VenueBuilder().WithCapacity(capacity).Build());
        Assert.Equal("Capacity has to be greater then 0", exception.Message);
        
    }

    [Fact]
    public void Create_WithEmptyTimeZone_ShouldThrowDomainException()
    {
        //Arange
        string timeZoneId = "";

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new VenueBuilder().WithTimeZoneId(timeZoneId).Build());
        Assert.Equal("Time zone cannot be empty.", exception.Message);
        
    }
    [Fact]
    public void Create_WithInvalidAddress_ShouldThrowDomainException()
    {
        //Arange
        Address address = null!;

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new VenueBuilder().WithAddress(address).Build());
        Assert.Equal("Address cannot be null", exception.Message);
        
    }

    [Fact]
    public void Create_WithInvalidTimeZoneId_ShouldThrowException()
    {
        //Arange
        string timeZoneId = "Mars/Olympus";

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new VenueBuilder().WithTimeZoneId(timeZoneId).Build());
        Assert.Equal("Time zone is not valid.", exception.Message);
    }
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyName_ShouldThrowDomainException(string? name)
    {
        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new VenueBuilder().WithName(name!).Build());
        Assert.Equal("Name can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(201)]
    public void Create_WithNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string name = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new VenueBuilder().WithName(name).Build());
        Assert.Equal("Name has to be between 3 and 200 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(200)]
    public void Create_WithNameLengthAtBoundary_ShouldCreateVenue(int length)
    {
        //Arrange
        string name = new string('a', length);

         //Act
        var newVenue = new VenueBuilder().WithName(name).Build();

        //Assert
        Assert.Equal(name, newVenue.Name);
    }
}