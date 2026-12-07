class BookedSeat
{
    public Guid Id { get; set; }

    public Guid BookingId { get; set; }
    public Booking Booking { get; set; }

    public Guid ConcertId { get; set; }
    public Concert Concert { get; set; }

    public Guid SeatId { get; set; }
    public Seat Seat { get; set; }

    public BookedSeat(Booking booking, Concert concert, Seat seat)
    {
        Id = Guid.CreateVersion7();
        Booking = booking;
        Concert = concert;
        Seat = seat;
    }

    private BookedSeat() { }
}
