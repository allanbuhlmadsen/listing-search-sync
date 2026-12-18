namespace ListingSearchSync;

public sealed record Listing
{
    public string Id { get; init; }
    public string Title { get; init; }
    public int PriceInKroner { get; init; }
    public int Version { get; init; }

    public Listing(string id, string title, int priceInKroner, int version)
    {
        Id = id;
        Title = title;
        PriceInKroner = priceInKroner;
        Version = version;
    }
}