
using TicketHub.Domain.Exceptions;
using TicketHub.Domain.ValueObjects;

namespace TicketHub.Domain.Tests;

public class AddressTests
{
    [Fact]
    public void CreateAddress_WhenTwoSameAddresses_ShouldBeEqual()
    {
        //Arrange
        Address address1 = Address.CreateAddress("1 Place Boieldieu", "Paris", "75002", "France");
        Address address2 = Address.CreateAddress("1 Place Boieldieu", "Paris", "75002", "France");

        // Act & Assert
        var result = address1 == address2;

        Assert.True(result);
    }

    [Fact]
    public void CreateAddress_WhenTwoDifferentAddresses_ShouldNotBeEqual()
    {
        //Arrange
        Address address1 = Address.CreateAddress("1 Place Boieldieu", "Paris", "75002", "France");
        Address address2 = Address.CreateAddress("Milutina Milankovica", "Belgrade", "11000", "Serbia");

        // Act & Assert
        var result = address1 == address2;

        Assert.False(result);
    }

//*********************** CITY
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateAddress_WithEmptyCity_ShouldThrowDomainException(string? city)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress("1 Place Boieldieu", city!, "75002", "France"));

        Assert.Equal("City name can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")] 
    public void CreateAddress_WithTooShortCity_ShouldThrowDomainException(string city)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress("1 Place Boieldieu", city, "75002", "France"));

        Assert.Equal("City name has to be between 3 and 100 characters.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(101)]
    public void CreateAddress_WithCityNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string cityName = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        Address.CreateAddress("1 Place Boieldieu", cityName, "75002", "France"));
        Assert.Equal("City name has to be between 3 and 100 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(100)]
    public void CreateAddress_WithCityNameLengthAtBoundary_ShouldCreateAddress(int length)
    {
        //Arrange
        string cityName = new string('a', length);

         //Act
        var address = Address.CreateAddress("1 Place Boieldieu", cityName, "75002", "France");

        //Assert
        Assert.Equal(cityName, address.City);
    }

//***************** STREET NAME
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateAddress_WithEmptyStreetName_ShouldThrowDomainException(string? streetName)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress(streetName!, "Paris", "75002", "France"));

        Assert.Equal("Street name can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")]   
    public void CreateAddress_WithTooShortStreetName_ShouldThrowDomainException(string streetName)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress(streetName, "Paris", "75002", "France"));

        Assert.Equal("Street name has to be between 3 and 300 characters.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(301)]
    public void CreateAddress_WithStreetNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string streetName = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        Address.CreateAddress(streetName, "Paris", "75002", "France"));
        Assert.Equal("Street name has to be between 3 and 300 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(300)]
    public void CreateAddress_WithStreetNameLengthAtBoundary_ShouldCreateAddress(int length)
    {
        //Arrange
        string streetName = new string('a', length);

         //Act
        var address = Address.CreateAddress(streetName, "Paris", "75002", "France");

        //Assert
        Assert.Equal(streetName, address.StreetName);
    }

//************* POSTAL CODE

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateAddress_WithEmptyPostalCode_ShouldThrowDomainException(string? postalCode)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress("1 Place Boieldieu", "Paris", postalCode!, "France"));

        Assert.Equal("Postal code can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")]   
    public void CreateAddress_WithTooShortPostalCode_ShouldThrowDomainException(string postalCode)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress("1 Place Boieldieu", "Paris", postalCode, "France"));

        Assert.Equal("Postal code has to be between 3 and 100 characters.", exception.Message);
    }

    
    [Theory]
    [InlineData(2)]
    [InlineData(101)]
    public void CreateAddress_WithPostalCodeLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string postalCode = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        Address.CreateAddress("1 Place Boieldieu", "Paris", postalCode, "France"));
        Assert.Equal("Postal code has to be between 3 and 100 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(100)]
    public void CreateAddress_WithPostalCodeLengthAtBoundary_ShouldCreateAddress(int length)
    {
        string postalCode = new string('a', length);

         //Act
        var address = Address.CreateAddress("1 Place Boieldieu", "Paris", postalCode, "France");

        //Assert
        Assert.Equal(postalCode, address.PostalCode);
    }

    //******************** COUNTRY 
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateAddress_WithEmptyCountry_ShouldThrowDomainException(string? country)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress("1 Place Boieldieu", "Paris", "75002", country!));

        Assert.Equal("Country name can not be empty.", exception.Message);
    }

    [Theory]
    [InlineData("  ab  ")] 
    public void CreateAddress_WithTooShortCountry_ShouldThrowDomainException(string country)
    {
        var exception = Assert.Throws<DomainException>(() =>
            Address.CreateAddress("1 Place Boieldieu", "Paris", "75002", country));

        Assert.Equal("Country name has to be between 3 and 50 characters.", exception.Message);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(51)]
    public void CreateAddress_WithCountryNameLengthOutOfRange_ShouldThrowDomainException(int length)
    {
        //Arrange
        string country = new string('a', length);

        //Act & Assert
        var exception = Assert.Throws<DomainException>(() => 
        Address.CreateAddress("1 Place Boieldieu", "Paris", "75002", country));
        Assert.Equal("Country name has to be between 3 and 50 characters.", exception.Message);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(50)]
    public void CreateAddress_WithCountryNameLengthAtBoundary_ShouldCreateAddress(int length)
    {
        string country = new string('a', length);

         //Act
        var address = Address.CreateAddress("1 Place Boieldieu", "Paris", "75002", country);

        //Assert
        Assert.Equal(country, address.Country);
    }

}


