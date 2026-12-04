class Concert
{
    public Guid Id {get; set;}
    public string BandName {get; set;}
    public DateTime StartTime {get; set;}
    public DateTime EndTime {get; set;}
    public Guid? VenueId {get; set;}
    public Venue? Venue {get; set;}

    private Concert()
    {
        
    }
}