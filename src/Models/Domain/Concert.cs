class Concert
{
    public Guid Id { get; set; }
    public string BandName { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public Guid? VenueId { get; set; }
    public Venue? Venue { get; set; }

    public Concert(string bandName, DateTime startTime, DateTime endTime)
    {
        if (string.IsNullOrEmpty(bandName))
            throw new ArgumentNullException(bandName, "Bandname cannot be null or empty");

        if (startTime.Kind != DateTimeKind.Utc)
            throw new ArgumentException("StartTime must be UTC");
        if (EndTime.Kind != DateTimeKind.Utc)
            throw new ArgumentException("EndTime must be UTC");

        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(endTime, startTime, nameof(endTime));

        Id = Guid.CreateVersion7();
        BandName = bandName;
        StartTime = startTime;
        EndTime = endTime;
    }

    private Concert() { }
}
