
public enum Position {Near, Middle, Far}
class Seat
{
    public Guid Id {get; set;}
    public Position Position {get; set;}
    public decimal Price {get; set;}
    public Venue Venue {get; set;}
    public Guid VenueId {get; set;}

    private Seat()
    {
        
    }
}