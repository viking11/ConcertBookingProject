using Microsoft.EntityFrameworkCore;

class ConcertBookingDbContext : DbContext
{
    public ConcertBookingDbContext(DbContextOptions<ConcertBookingDbContext> options) : base(options)
    {
        
    }

    public DbSet<Concert> Concerts {get; set;}
    public DbSet<Venue> Venues {get; set;}
    public DbSet<Seat> Seats {get; set;}
    public DbSet<Booking> Bookings {get; set;}
    public DbSet<BookedSeat> BookedSeats {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Concert>().HasKey(t => t.Id);
        modelBuilder.Entity<Venue>().HasKey(t => t.Id);
        modelBuilder.Entity<Seat>().HasKey(t => t.Id);
        modelBuilder.Entity<Booking>().HasKey(t => t.Id);
        modelBuilder.Entity<BookedSeat>().HasKey(t => t.Id);

        modelBuilder.Entity<BookedSeat>().HasIndex(t => new {t.ConcertId, t.SeatId}).IsUnique();

        // When deleting a venue, set all its concerts venueId, to null.
        modelBuilder.Entity<Concert>().HasOne(t => t.Venue).WithMany(t => t.Concerts).HasForeignKey(t => t.VenueId).OnDelete(DeleteBehavior.SetNull);
    }
}