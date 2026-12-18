namespace ListingSearchSync;

public abstract record ListingEvent
{
    public string ListingId { get; init; }
    public int Version { get; init; }

    protected ListingEvent(string listingId, int version)
    {
        ListingId = listingId;
        Version = version;
    }
}

public sealed record ListingCreated : ListingEvent
{
    public string Title { get; init; }
    public int PriceInKroner { get; init; }

    public ListingCreated(string listingId, int version, string title, int priceInKroner)
        : base(listingId, version)
    {
        Title = title;
        PriceInKroner = priceInKroner;
    }
}

public sealed record ListingUpdated : ListingEvent
{
    public string Title { get; init; }
    public int PriceInKroner { get; init; }

    public ListingUpdated(string listingId, int version, string title, int priceInKroner)
        : base(listingId, version)
    {
        Title = title;
        PriceInKroner = priceInKroner;
    }
}

public sealed record ListingDeleted : ListingEvent
{
    public ListingDeleted(string listingId, int version)
        : base(listingId, version)
    {
    }
}