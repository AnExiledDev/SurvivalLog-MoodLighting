using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

// A game without the mod drops what it does not know, so Uninstall prep must turn every piece id into one of the game's
// and leave everything else alone (the game's furniture most of all).
public class UninstallTests
{
    [Fact]
    public void EachPieceBecomesAnLedLightAndItsPackageElectronicComponents()
    {
        Assert.All(PieceRows.All, kind =>
        {
            Assert.Equal(64000, Uninstall.StockFurniture(kind.Ids.Furniture, PieceRows.All));
            Assert.Equal(20210, Uninstall.StockItem(kind.Ids.Item, PieceRows.All));
        });
    }

    [Theory]
    [InlineData(65001)]
    [InlineData(20002)]
    [InlineData(64000)]
    [InlineData(0)]
    public void AnythingElseIsLeftAlone(int id)
    {
        Assert.Null(Uninstall.StockItem(id, PieceRows.All));
        Assert.Null(Uninstall.StockFurniture(id, PieceRows.All));
    }

    [Fact]
    public void EveryRecipeIsTakenOff() => Assert.Equal(PieceRows.All.Select(kind => kind.Ids.Recipe), Uninstall.RecipesOf(PieceRows.All));

    [Fact]
    public void BoughtPiecesAreRecordedAsStockPieces()
    {
        var ours = Pieces.Paper.Ids.Furniture;
        var records = new Dictionary<int, int> { [64000] = 4, [ours] = 2, [20001] = 1 };

        Assert.Equal(new[] { (ours, 64000, 2) }, Uninstall.LedgerMoves(records, PieceRows.All));
        Assert.Empty(Uninstall.LedgerMoves(new Dictionary<int, int> { [ours] = 0 }, PieceRows.All));
    }
}
