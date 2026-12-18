using System.Collections.Generic;

namespace ListingSearchSync;

public sealed class Marketplace
{
    private readonly Dictionary<string, Listing> _listings;
    private readonly Dictionary<string, int> _currentVersion;

    public Marketplace()
    {
        _listings = new Dictionary<string, Listing>();
        _currentVersion = new Dictionary<string, int>();
    }

    public ListingCreated Create(string listingId, string title, int priceInKroner)
    {
        int version = 1;

        _currentVersion[listingId] = version;
        _listings[listingId] = new Listing(listingId, title, priceInKroner, version);

        return new ListingCreated(listingId, version, title, priceInKroner);
    }

    public ListingUpdated Update(string listingId, string title, int priceInKroner)
    {
        int version = _currentVersion[listingId] + 1;

        _currentVersion[listingId] = version;
        _listings[listingId] = new Listing(listingId, title, priceInKroner, version);

        return new ListingUpdated(listingId, version, title, priceInKroner);
    }

    public ListingDeleted Delete(string listingId)
    {
        int version = _currentVersion[listingId] + 1;

        _currentVersion[listingId] = version;
        _listings.Remove(listingId);

        return new ListingDeleted(listingId, version);
    }

    public IReadOnlyCollection<Listing> GetCatalogue()
    {
        List<Listing> catalogue = new List<Listing>();

        foreach (Listing listing in _listings.Values)
        {
            catalogue.Add(listing);
        }

        return catalogue;
    }
}