using System;

using TicketHub.Domain.Entities;
using TicketHub.Domain.ValueObjects;

namespace TicketHub.Domain.Tests.Builders;

public class VenueBuilder
{
    private string _name = "Comique";
    private Address _address = new AddressBuilder().Build();
    private int _capacity = 200;
    private string _timeZoneId = "Europe/Paris";

    public VenueBuilder WithName(string name) { _name = name; return this; }
    public VenueBuilder WithAddress(Address address) { _address = address; return this; }
    public VenueBuilder WithCapacity(int capacity) { _capacity = capacity; return this; }
    public VenueBuilder WithTimeZoneId(string timeZoneId) { _timeZoneId = timeZoneId; return this; }


    public Venue Build() => Venue.Create(_name, _address, _capacity, _timeZoneId);
}
