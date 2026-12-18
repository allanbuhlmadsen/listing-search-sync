using FluentAssertions;
using Xunit;

namespace ListingSearchSync;

public class RepairTests
{
    [Fact]
    public void AMissedUpdateLeavesTheIndexShowingTheOldPrice()
    {
        // Arrange
        Marketplace marketplace = new Marketplace();
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();

        for (int number = 1; number <= 5; number++)
        {
            string listingId = "L" + number;
            string title = "Annonce " + number;
            int priceInKroner = number * 100;

            index.Apply(marketplace.Create(listingId, title, priceInKroner));
        }

        // Act
        marketplace.Update("L1", "Annonce 1", 50);

        // Assert
        index.Find("L1").Should().Be(new Listing("L1", "Annonce 1", 100, 1));
    }

    [Fact]
    public void RebuildingFromTheCatalogueRepairsAMissedUpdate()
    {
        // Arrange
        Marketplace marketplace = new Marketplace();
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();

        for (int number = 1; number <= 5; number++)
        {
            string listingId = "L" + number;
            string title = "Annonce " + number;
            int priceInKroner = number * 100;

            index.Apply(marketplace.Create(listingId, title, priceInKroner));
        }

        marketplace.Update("L1", "Annonce 1", 50);

        // Act
        index.RebuildFrom(marketplace.GetCatalogue());

        // Assert
        index.Find("L1").Should().Be(new Listing("L1", "Annonce 1", 50, 2));
    }

    [Fact]
    public void ADelayedUpdateAfterADeletionIsRejected()
    {
        // Arrange
        Marketplace marketplace = new Marketplace();
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();

        index.Apply(marketplace.Create("L1", "Blå cykel", 800));

        ListingUpdated delayedUpdate = marketplace.Update("L1", "Blå cykel", 600);
        index.Apply(marketplace.Delete("L1"));

        // Act
        index.Apply(delayedUpdate);

        // Assert
        index.Find("L1").Should().BeNull();
    }

    [Fact]
    public void ARebuildForgetsADeletion_AndADelayedUpdateThenBringsTheListingBack()
    {
        // Arrange
        Marketplace marketplace = new Marketplace();
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();

        index.Apply(marketplace.Create("L1", "Blå cykel", 800));

        ListingUpdated delayedUpdate = marketplace.Update("L1", "Blå cykel", 600);
        index.Apply(marketplace.Delete("L1"));

        // Act
        index.RebuildFrom(marketplace.GetCatalogue());
        index.Apply(delayedUpdate);

        // Assert
        index.Find("L1").Should().Be(new Listing("L1", "Blå cykel", 600, 2));
    }
}