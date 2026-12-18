
using System;
using TicketHub.Domain.ValueObjects;
namespace TicketHub.Domain.Tests.Builders;

public class AddressBuilder
{
    private string _streetName = "1 Place Boieldieu";
    private string _city = "Paris";
    private string _postalCode = "75002";
    private string _country = "France";

    public AddressBuilder WithCity(string city) { _city = city; return this; }
    public AddressBuilder WithStreetName(string streetName) { _streetName = streetName; return this; }
    public AddressBuilder WithPostalCode(string postalCode) { _postalCode = postalCode; return this; }
    public AddressBuilder WithCountry(string country) { _country = country; return this; }


    public Address Build() => Address.Create(_streetName, _city, _postalCode, _country);
}
