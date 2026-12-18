using FluentAssertions;
using Xunit;

namespace ListingSearchSync;

public class ConsistencyTests
{
    [Fact]
    public void TheIndexCatchesUpWhenTheDelayedEventArrives()
    {
        // Arrange
        Marketplace marketplace = new Marketplace();
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();

        index.Apply(marketplace.Create("L1", "Blå cykel", 800));

        ListingUpdated delayedUpdate = marketplace.Update("L1", "Blå cykel", 600);

        // Act
        index.Apply(delayedUpdate);

        // Assert
        index.Find("L1").Should().Be(new Listing("L1", "Blå cykel", 600, 2));
    }
}