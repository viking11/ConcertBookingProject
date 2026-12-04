class Booking
{
    public Guid Id {get; set;}
    public Guid ConcertId {get; set;}
    public Concert Concert {get; set;}
    public List<BookedSeat> BookedSeats {get; set;}

    private Booking()
    {
        
    }
}