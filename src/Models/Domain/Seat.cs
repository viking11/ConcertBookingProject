public enum Position
{
    Near,
    Middle,
    Far,
}

class Seat
{
    public Guid Id { get; set; }
    public Position Position { get; set; }
    public decimal Price { get; set; }
    public Venue Venue { get; set; }
    public Guid VenueId { get; set; }

    public Seat(Position position, decimal price)
    {
        // TODO: Research how best to handle exceptions with "Position" enum
        ArgumentOutOfRangeException.ThrowIfNegative(price, nameof(price));

        Id = Guid.CreateVersion7();
        Position = position;
        Price = price;
    }

    private Seat() { }
}
