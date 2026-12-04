class Venue
{
    public Guid Id {get; set;}
    public string Property {get; set;}
    public TimeOnly OpensAt {get; set;}
    public TimeOnly ClosesAt {get; set;}
    public List<Seat> Seats = [];
    public List<Concert> Concerts = [];

    private Venue()
    {
        
    }
}