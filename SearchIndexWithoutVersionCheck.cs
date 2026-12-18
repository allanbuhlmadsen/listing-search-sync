using System.Collections.Generic;

namespace ListingSearchSync;

public sealed class SearchIndexWithoutVersionCheck
{
    private readonly Dictionary<string, Listing> _listings;

    public SearchIndexWithoutVersionCheck()
    {
        _listings = new Dictionary<string, Listing>();
    }

    public void Apply(ListingEvent listingEvent)
    {
        switch (listingEvent)
        {
            case ListingCreated created:
                _listings[created.ListingId] = new Listing(
                    created.ListingId,
                    created.Title,
                    created.PriceInKroner,
                    created.Version);
                break;

            case ListingUpdated updated:
                _listings[updated.ListingId] = new Listing(
                    updated.ListingId,
                    updated.Title,
                    updated.PriceInKroner,
                    updated.Version);
                break;

            case ListingDeleted deleted:
                _listings.Remove(deleted.ListingId);
                break;
        }
    }

    public Listing? Find(string listingId)
    {
        Listing? found;

        if (_listings.TryGetValue(listingId, out found))
        {
            return found;
        }

        return null;
    }
}