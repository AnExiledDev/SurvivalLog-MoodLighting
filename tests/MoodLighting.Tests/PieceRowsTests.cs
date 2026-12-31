using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

public class PieceRowsTests
{
    private static readonly PieceKind Piece = Pieces.Paper;

    public static IEnumerable<object[]> AllPieces => PieceRows.All.Select(kind => new object[] { kind });

    private static PiecePlan Plan(PieceSettings? settings = null) => PlanOf(Piece, settings);

    private static PiecePlan PlanOf(PieceKind kind, PieceSettings? settings = null) => PieceRows.Plan(kind, MaterialList.Standard(kind.Defaults.Materials), settings ?? kind.Defaults);

    private static RowPlan Row(PiecePlan plan, Table table) => plan.Rows.First(row => row.Table == table);

    private static object Field(PiecePlan plan, Table table, string name) => FieldOf(Row(plan, table), name);

    private static object FieldOf(RowPlan row, string name) => row.Fields.Single(field => field.Name == name).Value;

    private static RowPlan RowAt(PiecePlan plan, Table table, int id) => plan.Rows.Single(row => row.Table == table && row.Id == id);

    // The game follows recipe -> package -> unpack action -> effect, and package -> furniture. One wrong link makes a
    // recipe that crafts an LED Light.
    [Theory, MemberData(nameof(AllPieces))]
    public void EveryLinkPointsAtThePiecesOwnRows(PieceKind kind)
    {
        var plan = PlanOf(kind);
        var ids = kind.Ids;

        Assert.Equal(new[] { ids.Item }, (int[])FieldOf(RowAt(plan, Table.Recipe, ids.Recipe), "ProductID"));
        Assert.Equal(ids.Furniture, FieldOf(RowAt(plan, Table.Item, ids.Item), "TargetFurnitureID"));
        Assert.Equal(ids.Action, FieldOf(RowAt(plan, Table.Item, ids.Item), "UseAction"));
        Assert.Equal(ids.Effect, FieldOf(RowAt(plan, Table.Action, ids.Action), "EffectConfigID"));
        Assert.Equal(ids.Furniture, Row(plan, Table.Furniture).Id);
    }

    [Theory, MemberData(nameof(AllPieces))]
    public void EachRowSetsItsOwnIdAndCopiesAnother(PieceKind kind)
    {
        Assert.All(PlanOf(kind).Rows, row =>
        {
            Assert.Equal(row.Id, FieldOf(row, "ID"));
            Assert.NotEqual(row.CopyFrom, row.Id);
        });
    }

    [Fact]
    public void TheLevelAndPriceGoIntoTheRows()
    {
        var plan = Plan(Piece.Defaults with { CraftLevel = 3, ShopPrice = 75 });

        Assert.Equal((3, 3), ((int)Field(plan, Table.Recipe, "show_level"), (int)Field(plan, Table.Recipe, "craft_level")));
        Assert.Equal(75, Field(plan, Table.Furniture, "FurniturePrice"));
    }

    [Fact]
    public void TheMaterialsAreTheOnesGiven()
    {
        var plan = PieceRows.Plan(Piece, new[] { 20102, 20104, 20104 }, Piece.Defaults);

        Assert.Equal(new[] { 20102, 20104, 20104 }, (int[])Field(plan, Table.Recipe, "MaterialList"));
        Assert.Equal(new[] { 20102, 20104, 20104 }, (int[])Field(plan, Table.Recipe, "perfect_item_id"));
    }

    // Two recipes with one key are filed as one, and only one of them shows at the workbench.
    [Fact]
    public void NoTwoPiecesTakeTheSameMaterials()
    {
        Assert.Equal(PieceRows.All.Count, PieceRows.All.Select(kind => PieceRows.MaterialKey(MaterialList.Standard(kind.Defaults.Materials))).Distinct().Count());
    }

    [Fact]
    public void NoTwoPiecesShareAnIdInAnyTable()
    {
        var rows = PieceRows.All.SelectMany(kind => PieceRows.Plan(kind, MaterialList.Standard(kind.Defaults.Materials), kind.Defaults).Rows).Select(row => (row.Table, row.Id)).ToList();

        Assert.Equal(rows.Count, rows.Distinct().Count());
    }

    [Fact]
    public void APieceIsFoundByItsFurnitureAndTheGamesAreNot()
    {
        Assert.All(PieceRows.All, kind => Assert.Same(kind, PieceRows.OfFurniture(kind.Ids.Furniture)));
        Assert.All(PieceRows.All, kind => Assert.Null(PieceRows.OfFurniture(PieceKind.Stock.Furniture)));
    }

    [Fact]
    public void ThereAreThirtyLightsAndTheStarLanternHangsTwoWays()
    {
        Assert.Equal(31, PieceRows.All.Count);
        Assert.Equal(("ceiling", "wall"), (Pieces.Named("StarLantern").Surface, Pieces.Named("StarHook").Surface));
    }

    // From the Data Dump: 1 is a small floor spot, 2 a medium one and 4 a wall spot.
    [Theory, MemberData(nameof(AllPieces))]
    public void EachPieceTakesTheSpotItsSurfaceNeeds(PieceKind kind)
    {
        Assert.Contains((int)Field(PlanOf(kind), Table.Furniture, "SlotType"), kind.IsOnFloor ? new[] { 1, 2 } : new[] { 4 });
    }

    // Copied from a light the player can switch, and it must not warm the room.
    [Theory, MemberData(nameof(AllPieces))]
    public void EachPieceDrawsPowerAndGivesNoHeat(PieceKind kind)
    {
        var plan = PlanOf(kind, kind.Defaults with { PowerUse = 21 });

        Assert.Equal((21, 0, true), ((int)Field(plan, Table.Furniture, "PowerCost"), (int)Field(plan, Table.Furniture, "HeatOutput"), (bool)Field(plan, Table.Furniture, "IsElectrical")));
    }

    // A furniture that names a button the game has no row for breaks its whole menu.
    [Fact]
    public void TheColorsButtonIsOnlyThereWhenTheGameHasIt()
    {
        var with = PieceRows.Plan(Piece, new[] { 1 }, Piece.Defaults, colorsButton: 990002);

        Assert.Equal(new[] { 1722, 1723, 990002 }, (int[])Field(with, Table.Furniture, "FurnitureFunc"));
        Assert.Equal(new[] { 1722, 1723 }, (int[])Field(Plan(), Table.Furniture, "FurnitureFunc"));
    }

    [Theory, MemberData(nameof(AllPieces))]
    public void TheDefaultsCanBeSet(PieceKind kind)
    {
        Assert.InRange(kind.Defaults.CraftLevel, PieceRows.LowestCraftLevel, PieceRows.TopCraftLevel);
        Assert.InRange(kind.Defaults.PowerUse, 1, 50);
        Assert.InRange(kind.Defaults.ShopPrice, 1, 9999);
    }

    // GetLocalTxt shows the key itself when it is missing, and the _Local fields hold the Chinese text directly.
    [Theory, MemberData(nameof(AllPieces))]
    public void EveryTextKeyHasEnglishAndChineseAndEachLocalFieldMatchesItsKey(PieceKind kind)
    {
        var plan = PlanOf(kind);
        var texts = plan.Lines.ToDictionary(text => text.Key);

        foreach (var row in plan.Rows)
        {
            foreach (var field in row.Fields.Where(field => field.Name.EndsWith("_Local")))
            {
                var key = (string)row.Fields.Single(other => other.Name == field.Name[..^"_Local".Length]).Value;

                if (key == "") continue;

                Assert.True(texts.ContainsKey(key), $"{row.Table}.{field.Name}: no text for {key}");
                Assert.Equal(texts[key].Zh, field.Value);
            }
        }

        Assert.All(plan.Lines, text =>
        {
            Assert.False(string.IsNullOrWhiteSpace(text.En));
            Assert.False(string.IsNullOrWhiteSpace(text.Zh));
        });
    }

    [Fact]
    public void NoTextKeyIsUsedTwice()
    {
        var keys = PieceRows.All.SelectMany(kind => kind.Lines).Select(text => text.Key).ToList();

        Assert.Equal(keys.Count, keys.Distinct().Count());
    }

    [Fact]
    public void TheFurnitureThePackageAndTheUnpackActionShowOneIcon()
    {
        var plan = Plan();

        Assert.StartsWith("../../Res/", Piece.WebIcon);
        Assert.Equal(Piece.WebIcon, Field(plan, Table.Furniture, "ICON"));
        Assert.Equal(Piece.WebIcon, Field(plan, Table.Item, "WebIcon"));
        Assert.Equal(Piece.WebIcon, FieldOf(RowAt(plan, Table.Action, Piece.Ids.Action), "WebIcon"));
    }

    [Theory, MemberData(nameof(AllPieces))]
    public void AGameWithAllTheRowsToCopyHasNoProblems(PieceKind kind)
    {
        Assert.Empty(PieceRows.Problems(PlanOf(kind), (table, id) => IsStock(kind, table, id) ? Slot.Stock : Slot.Empty, NoOtherRecipe));
    }

    [Fact]
    public void RowsWeWroteEarlierCanBeWrittenAgain()
    {
        Assert.Empty(PieceRows.Problems(Plan(), (table, id) => IsStock(Piece, table, id) ? Slot.Stock : Slot.Ours, NoOtherRecipe));
    }

    [Fact]
    public void AGameRowAtOneOfOurIdsStopsTheWholePiece()
    {
        var problems = PieceRows.Problems(Plan(), (table, id) => IsStock(Piece, table, id) || (table == Table.Recipe && id == Piece.Ids.Recipe) ? Slot.Stock : Slot.Empty, NoOtherRecipe);

        Assert.Equal(new[] { $"Recipe {Piece.Ids.Recipe} is already used by the game" }, problems);
    }

    [Fact]
    public void AMissingRowToCopyIsReported()
    {
        var problems = PieceRows.Problems(Plan(), (table, id) => IsStock(Piece, table, id) && table != Table.Recipe ? Slot.Stock : Slot.Empty, NoOtherRecipe);

        Assert.Equal(new[] { "Recipe 314, the row to copy, is missing" }, problems);
    }

    [Fact]
    public void AnotherRecipeWithTheSameMaterialsStopsTheWholePiece()
    {
        var ours = PieceRows.MaterialKey(MaterialList.Standard(Piece.Defaults.Materials));
        var problems = PieceRows.Problems(Plan(), (table, id) => IsStock(Piece, table, id) ? Slot.Stock : Slot.Empty, materials => PieceRows.MaterialKey(materials) == ours ? 555 : null);

        Assert.Equal(new[] { "Recipe 555 already uses the same materials, so only one of the two could be crafted" }, problems);
    }

    // Taking a piece down gives back about half of what it was made from, so a stock piece's parts never come out of ours.
    [Fact]
    public void TakingAPieceDownGivesBackHalfOfItsOwnMaterials()
    {
        var plan = PieceRows.Plan(Piece, new[] { 20102, 20102, 20102, 20104, 20210, 20210 }, Piece.Defaults);

        Assert.Equal(new[] { 20102, 20102, 20210 }, (int[])Field(plan, Table.Furniture, "RemoveGet"));
    }

    [Fact]
    public void TakingAPieceDownGivesBackWhatItIsHandedOrTheSetShare()
    {
        var materials = new[] { 20102, 20102, 20102, 20104, 20210, 20210 };
        var all = PieceRows.Plan(Piece, materials, Piece.Defaults with { ReturnPercent = 100 });
        var listed = PieceRows.Plan(Piece, materials, Piece.Defaults, new[] { 20312, 20312 });

        Assert.Equal(materials, (int[])Field(all, Table.Furniture, "RemoveGet"));
        Assert.Equal(new[] { 20312, 20312 }, (int[])Field(listed, Table.Furniture, "RemoveGet"));
    }

    [Fact]
    public void MaterialKeyIgnoresOrderButNotCount()
    {
        Assert.Equal(PieceRows.MaterialKey(new[] { 3, 1, 2, 1 }), PieceRows.MaterialKey(new[] { 1, 1, 2, 3 }));
        Assert.NotEqual(PieceRows.MaterialKey(new[] { 1, 2 }), PieceRows.MaterialKey(new[] { 1, 2, 2 }));
    }

    private static int? NoOtherRecipe(IReadOnlyList<int> materials) => null;

    private static bool IsStock(PieceKind kind, Table table, int id) => PlanOf(kind).Rows.Any(row => row.Table == table && row.CopyFrom == id);
}
