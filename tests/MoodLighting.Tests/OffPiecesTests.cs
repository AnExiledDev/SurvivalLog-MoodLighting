using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

// A piece that is switched off must not reach the game in any way, its ids stay taken for when it comes back, and a
// save that still holds one keeps it as the stock piece it copies.
public class OffPiecesTests
{
    /// <summary>Every id a piece writes rows under.</summary>
    private static IEnumerable<int> IdsOf(PieceKind kind) => new[] { kind.Ids.Item, kind.Ids.Furniture, kind.Ids.Recipe, kind.Ids.Action, kind.Ids.Effect };

    private static readonly LookBook Looks = new();

    // Every piece is on today, so the rules for a save that holds one that is off are tried with the paper lamp switched off.
    private static readonly PieceKind[] Off = { Pieces.Paper };
    private static readonly PieceKind[] On = PieceRows.All.Except(Off).ToArray();

    private static IEnumerable<int> OffIds => PieceRows.Off.SelectMany(IdsOf);

    /// <summary>Every plan the game gets.</summary>
    private static IEnumerable<PiecePlan> GamePlans() => PieceRows.All.Select(kind => PieceRows.Plan(kind, MaterialList.Standard(kind.Defaults.Materials), kind.Defaults));

    private static IEnumerable<int> Numbers(object value) => value switch
    {
        int one => new[] { one },
        int[] many => many,
        _ => Array.Empty<int>(),
    };

    [Fact]
    public void NoPieceIsBothOnAndOff() => Assert.Empty(PieceRows.All.Intersect(PieceRows.Off));

    // When it comes back it needs its own ids, its text keys and its save marker, so no other piece may use them.
    [Fact]
    public void AnOffPiecesIdsStayTaken()
    {
        var onIds = PieceRows.All.SelectMany(IdsOf).ToHashSet();

        Assert.Empty(OffIds.Where(onIds.Contains));
        Assert.Empty(PieceRows.Off.Select(kind => kind.Part).Intersect(PieceRows.All.Select(kind => kind.Part)));
    }

    [Fact]
    public void NoRowTheGameGetsNamesAnOffPiece()
    {
        var off = OffIds.ToHashSet();

        foreach (var plan in GamePlans())
        foreach (var row in plan.Rows)
        {
            Assert.DoesNotContain(row.Id, off);
            Assert.All(row.Fields, field => Assert.Empty(Numbers(field.Value).Where(off.Contains)));
        }
    }

    [Fact]
    public void NoTextLineTheGameGetsIsAnOffPieces()
    {
        foreach (var plan in GamePlans())
        foreach (var line in plan.Lines)
        foreach (var kind in PieceRows.Off)
        {
            Assert.DoesNotContain(kind.Key(""), line.Key);
            Assert.DoesNotContain(kind.Title.En, line.En);
            Assert.DoesNotContain(kind.Title.Zh, line.Zh);
        }
    }

    // The recipes Uninstall prep takes off the unlocked list are the ones the game has, and the save cleanup takes
    // off the others.
    [Fact]
    public void AnOffPiecesRecipesAreNotAmongTheGamesRecipes()
    {
        var off = Uninstall.RecipesOf(Off).ToList();

        Assert.Contains(Pieces.Paper.Ids.Recipe, off);
        Assert.Empty(Uninstall.RecipesOf(On).Intersect(off));
    }

    // A light is saved as an LED Light with a marker in its name. Once switched off it loads as that LED
    // Light in the same spot, without the marker, and the second load finds nothing to do.
    [Fact]
    public void APlacedOffPieceLoadsAsTheStockPieceItWasSavedAs()
    {
        var kind = Pieces.Paper;
        var save = new SaveTwin.Fields { AgentConfigId = kind.Ids.Furniture };

        SaveTwin.ToStock(ref save, Off, Looks);
        Assert.StartsWith(kind.SaveMarker, save.Name);

        Assert.True(SaveTwin.Retire(ref save, Off));
        Assert.Equal(PieceKind.Stock.Furniture, save.AgentConfigId);
        Assert.Null(save.Name);

        Assert.False(SaveTwin.FromStock(ref save, On, Looks));
        Assert.False(SaveTwin.Retire(ref save, Off));
        Assert.Equal(PieceKind.Stock.Furniture, save.AgentConfigId);
    }

    [Fact]
    public void APackedOffPieceLoadsAsThePackedStockPiece()
    {
        var kind = Pieces.Paper;
        var save = new SaveTwin.Fields { AgentConfigId = 7, IsBagFurniture = true, BagFurnitureConfigId = kind.Ids.Furniture };

        SaveTwin.ToStock(ref save, Off, Looks);

        Assert.True(SaveTwin.Retire(ref save, Off));
        Assert.Equal((7, PieceKind.Stock.Furniture), (save.AgentConfigId, save.BagFurnitureConfigId));
        Assert.Null(save.Name);
        Assert.False(SaveTwin.Retire(ref save, Off));
    }

    // A save from a game that never saved it as stock still holds the piece's own id.
    [Fact]
    public void AnOffPiecesOwnIdBecomesTheStockOne()
    {
        var kind = Pieces.Paper;
        var save = new SaveTwin.Fields { AgentConfigId = kind.Ids.Furniture, IsBagFurniture = true, BagFurnitureConfigId = kind.Ids.Furniture };

        Assert.True(SaveTwin.Retire(ref save, Off));
        Assert.Equal((PieceKind.Stock.Furniture, PieceKind.Stock.Furniture), (save.AgentConfigId, save.BagFurnitureConfigId));
    }

    [Fact]
    public void ThePiecesThatAreOnAreLeftAlone()
    {
        foreach (var kind in On)
        {
            var save = new SaveTwin.Fields { AgentConfigId = kind.Ids.Furniture };

            SaveTwin.ToStock(ref save, On, Looks);

            var saved = save;

            Assert.False(SaveTwin.Retire(ref save, Off));
            Assert.Equal(saved, save);
            Assert.True(SaveTwin.FromStock(ref save, On, Looks));
            Assert.Equal(kind.Ids.Furniture, save.AgentConfigId);
        }

        var ledLight = new SaveTwin.Fields { AgentConfigId = PieceKind.Stock.Furniture };

        Assert.False(SaveTwin.Retire(ref ledLight, Off));
        Assert.Equal(PieceKind.Stock.Furniture, ledLight.AgentConfigId);
    }

    // Packages, moving-in furniture and purchase records in a save turn into the stock ones.
    [Fact]
    public void AnOffPiecesPackagesAndRecordsBecomeStockOnes()
    {
        var kind = Pieces.Paper;

        Assert.Equal(20210, Uninstall.StockItem(kind.Ids.Item, Off));
        Assert.Equal(PieceKind.Stock.Furniture, Uninstall.StockFurniture(kind.Ids.Furniture, Off));

        var records = new Dictionary<int, int> { [kind.Ids.Furniture] = 2, [Pieces.Named("Fairy").Ids.Furniture] = 1 };

        Assert.Equal(new[] { (kind.Ids.Furniture, PieceKind.Stock.Furniture, 2) }, Uninstall.LedgerMoves(records, Off));
    }

    [Fact]
    public void TheOtherPiecesPackagesAreNotTouched()
    {
        foreach (var kind in On)
        {
            Assert.Null(Uninstall.StockItem(kind.Ids.Item, Off));
            Assert.Null(Uninstall.StockFurniture(kind.Ids.Furniture, Off));
        }

        Assert.Null(Uninstall.StockItem(20210, Off));
    }

    // The player reads these, and an off piece is not in the game.
    [Theory]
    [InlineData("README.md")]
    [InlineData("CONFIG.md")]
    [InlineData("NEXUS.md")]
    [InlineData("CHANGELOG.md")]
    public void ThePlayersDocsDoNotNameAnOffPiece(string file)
    {
        var text = File.ReadAllText(Repo.Above(file));

        foreach (var kind in PieceRows.Off)
        {
            Assert.DoesNotContain(kind.Title.En, text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(kind.Title.Zh, text);
            Assert.DoesNotContain(kind.Part, text);
        }
    }
}
