using System.Collections.Generic;

namespace ListingSearchSync;

public sealed class SearchIndexWithVersionCheck
{
    private readonly Dictionary<string, Listing> _listings;
    private readonly Dictionary<string, int> _lastAppliedVersion;

    public SearchIndexWithVersionCheck()
    {
        _listings = new Dictionary<string, Listing>();
        _lastAppliedVersion = new Dictionary<string, int>();
    }

    public void Apply(ListingEvent listingEvent)
    {
        int alreadyApplied;

        if (_lastAppliedVersion.TryGetValue(listingEvent.ListingId, out alreadyApplied))
        {
            if (listingEvent.Version <= alreadyApplied)
            {
                return;
            }
        }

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

        _lastAppliedVersion[listingEvent.ListingId] = listingEvent.Version;
    }

    public void RebuildFrom(IReadOnlyCollection<Listing> catalogue)
    {
        _listings.Clear();
        _lastAppliedVersion.Clear();

        foreach (Listing listing in catalogue)
        {
            _listings[listing.Id] = listing;
            _lastAppliedVersion[listing.Id] = listing.Version;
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