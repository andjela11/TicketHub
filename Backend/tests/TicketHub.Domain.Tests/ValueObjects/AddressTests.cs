
using TicketHub.Domain.Exceptions;
using TicketHub.Domain.Tests.Builders;
using TicketHub.Domain.ValueObjects;

namespace TicketHub.Domain.Tests;

public class AddressTests
{
    [Fact]
    public void Create_WhenTwoSameAddresses_ShouldBeEqual()
    {
        //Arrange
        Address address1 = Address.Create("1 Place Boieldieu", "Paris", "75002", "France");
        Address address2 = Address.Create("1 Place Boieldieu", "Paris", "75002", "France");

        // Act & Assert
        var result = address1 == address2;

        Assert.True(result);
    }

    [Fact]
    public void Create_WhenTwoDifferentAddresses_ShouldNotBeEqual()
    {
        //Arrange
        Address address1 = new AddressBuilder().Build();
        Address address2 = new AddressBuilder()
                        .WithStreetName("Milutina Milankovica")
                        .WithCity("Belgrade")
                        .WithPostalCode("11000")
                        .WithCountry("Serbia")
                        .Build();

        // Act & Assert
        var result = address1 == address2;

        Assert.False(result);
    }

//*********************** CITY
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyCity_ShouldThrowDomainException(string? city)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithCity(city!).Build());

        Assert.Equal("City name can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")] 
    public void Create_WithTooShortCity_ShouldThrowDomainException(string city)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithCity(city).Build());

        Assert.Equal("City name has to be between 3 and 100 characters.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(101)]
    public void Create_WithCityNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string cityName = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new AddressBuilder().WithCity(cityName).Build());
        Assert.Equal("City name has to be between 3 and 100 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(100)]
    public void Create_WithCityNameLengthAtBoundary_ShouldCreateAddress(int length)
    {
        //Arrange
        string cityName = new string('a', length);

         //Act
        var address = new AddressBuilder().WithCity(cityName).Build();

        //Assert
        Assert.Equal(cityName, address.City);
    }

//***************** STREET NAME
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyStreetName_ShouldThrowDomainException(string? streetName)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithStreetName(streetName!).Build());

        Assert.Equal("Street name can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")]   
    public void Create_WithTooShortStreetName_ShouldThrowDomainException(string streetName)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithStreetName(streetName).Build());

        Assert.Equal("Street name has to be between 3 and 300 characters.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(301)]
    public void Create_WithStreetNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string streetName = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new AddressBuilder().WithStreetName(streetName).Build());
        Assert.Equal("Street name has to be between 3 and 300 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(300)]
    public void Create_WithStreetNameLengthAtBoundary_ShouldCreateAddress(int length)
    {
        //Arrange
        string streetName = new string('a', length);

         //Act
        var address = new AddressBuilder().WithStreetName(streetName).Build();

        //Assert
        Assert.Equal(streetName, address.StreetName);
    }

//************* POSTAL CODE

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyPostalCode_ShouldThrowDomainException(string? postalCode)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithPostalCode(postalCode!).Build());

        Assert.Equal("Postal code can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")]   
    public void Create_WithTooShortPostalCode_ShouldThrowDomainException(string postalCode)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithPostalCode(postalCode).Build());

        Assert.Equal("Postal code has to be between 3 and 100 characters.", exception.Message);
    }

    
    [Theory]
    [InlineData(2)]
    [InlineData(101)]
    public void Create_WithPostalCodeLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string postalCode = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new AddressBuilder().WithPostalCode(postalCode).Build());
        Assert.Equal("Postal code has to be between 3 and 100 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(100)]
    public void Create_WithPostalCodeLengthAtBoundary_ShouldCreateAddress(int length)
    {
        string postalCode = new string('a', length);

         //Act
        var address = new AddressBuilder().WithPostalCode(postalCode).Build();

        //Assert
        Assert.Equal(postalCode, address.PostalCode);
    }

    //******************** COUNTRY 
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyCountry_ShouldThrowDomainException(string? country)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithCountry(country!).Build());

        Assert.Equal("Country name can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")] 
    public void Create_WithTooShortCountry_ShouldThrowDomainException(string country)
    {
        var exception = Assert.Throws<DomainException>(() =>
            new AddressBuilder().WithCountry(country).Build());

        Assert.Equal("Country name has to be between 3 and 50 characters.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(51)]
    public void Create_WithCountryNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string country = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        new AddressBuilder().WithCountry(country).Build());
        Assert.Equal("Country name has to be between 3 and 50 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(50)]
    public void Create_WithCountryNameLengthAtBoundary_ShouldCreateAddress(int length)
    {
        string country = new string('a', length);

         //Act
        var address = new AddressBuilder().WithCountry(country).Build();

        //Assert
        Assert.Equal(country, address.Country);
    }

}


