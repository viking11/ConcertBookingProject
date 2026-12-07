class Venue
{
    public Guid Id { get; set; }
    public string Property { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }
    public List<Seat> Seats { get; set; } = [];
    public List<Concert> Concerts { get; set; } = [];

    public Venue(string property, TimeOnly opensAt, TimeOnly closesAt)
    {
        if (string.IsNullOrEmpty(property))
            throw new ArgumentNullException(property, "property cannot be null or empty");

        Id = Guid.CreateVersion7();
        Property = property;
        OpensAt = opensAt;
        ClosesAt = closesAt;
    }

    private Venue() { }
}
