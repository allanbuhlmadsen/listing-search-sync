using FluentAssertions;
using Xunit;

namespace ListingSearchSync;

public class OrderingWithVersionCheckTests
{
    [Fact]
    public void Update_DuplicateOfUpdate_Delete_LeavesTheListingDeleted()
    {
        // Arrange
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();
        index.Apply(new ListingCreated("L1", 1, "Blå cykel", 800));

        ListingUpdated update = new ListingUpdated("L1", 2, "Blå cykel", 600);
        ListingDeleted deletion = new ListingDeleted("L1", 3);

        // Act
        index.Apply(update);
        index.Apply(update);
        index.Apply(deletion);

        // Assert
        index.Find("L1").Should().BeNull();
    }

    [Fact]
    public void Update_Delete_DuplicateOfUpdate_LeavesTheListingDeleted()
    {
        // Arrange
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();
        index.Apply(new ListingCreated("L1", 1, "Blå cykel", 800));

        ListingUpdated update = new ListingUpdated("L1", 2, "Blå cykel", 600);
        ListingDeleted deletion = new ListingDeleted("L1", 3);

        // Act
        index.Apply(update);
        index.Apply(deletion);
        index.Apply(update);

        // Assert
        index.Find("L1").Should().BeNull();
    }

    [Fact]
    public void Delete_Update_DuplicateOfUpdate_LeavesTheListingDeleted()
    {
        // Arrange
        SearchIndexWithVersionCheck index = new SearchIndexWithVersionCheck();
        index.Apply(new ListingCreated("L1", 1, "Blå cykel", 800));

        ListingUpdated update = new ListingUpdated("L1", 2, "Blå cykel", 600);
        ListingDeleted deletion = new ListingDeleted("L1", 3);

        // Act
        index.Apply(deletion);
        index.Apply(update);
        index.Apply(update);

        // Assert
        index.Find("L1").Should().BeNull();
    }
}
