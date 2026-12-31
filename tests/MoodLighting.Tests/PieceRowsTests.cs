using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

public class PieceRowsTests
{
    private static readonly PieceKind Piece = Pieces.Paper;

    public static IEnumerable<object[]> AllPieces => PieceRows.All.Select(kind => new object[] { kind });

    private static PiecePlan Plan() => PieceRows.Plan(Piece);

    private static RowPlan Row(PiecePlan plan, Table table) => plan.Rows.First(row => row.Table == table);

    private static object Field(PiecePlan plan, Table table, string name) => FieldOf(Row(plan, table), name);

    private static object FieldOf(RowPlan row, string name) => row.Fields.Single(field => field.Name == name).Value;

    private static RowPlan RowAt(PiecePlan plan, Table table, int id) => plan.Rows.Single(row => row.Table == table && row.Id == id);

    // The game follows package -> unpack action -> effect, and package -> furniture. One wrong link makes a package from
    // an older save unpack into an LED Light.
    [Theory, MemberData(nameof(AllPieces))]
    public void EveryLinkPointsAtThePiecesOwnRows(PieceKind kind)
    {
        var plan = PieceRows.Plan(kind);
        var ids = kind.Ids;

        Assert.Equal(ids.Furniture, FieldOf(RowAt(plan, Table.Item, ids.Item), "TargetFurnitureID"));
        Assert.Equal(ids.Action, FieldOf(RowAt(plan, Table.Item, ids.Item), "UseAction"));
        Assert.Equal(ids.Effect, FieldOf(RowAt(plan, Table.Action, ids.Action), "EffectConfigID"));
    }

    [Theory, MemberData(nameof(AllPieces))]
    public void EachRowSetsItsOwnIdAndCopiesAnother(PieceKind kind)
    {
        Assert.All(PieceRows.Plan(kind).Rows, row =>
        {
            Assert.Equal(row.Id, FieldOf(row, "ID"));
            Assert.NotEqual(row.CopyFrom, row.Id);
        });
    }

    [Fact]
    public void NoTwoPiecesShareAnIdInAnyTable()
    {
        var rows = PieceRows.All.SelectMany(kind => PieceRows.Plan(kind).Rows).Select(row => (row.Table, row.Id)).ToList();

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

    // GetLocalTxt shows the key itself when it is missing, and the _Local fields hold the Chinese text directly.
    [Theory, MemberData(nameof(AllPieces))]
    public void EveryTextKeyHasEnglishAndChineseAndEachLocalFieldMatchesItsKey(PieceKind kind)
    {
        var plan = PieceRows.Plan(kind);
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
    public void ThePackageAndTheUnpackActionShowOneIcon()
    {
        var plan = Plan();

        Assert.StartsWith("../../Res/", Piece.WebIcon);
        Assert.Equal(Piece.WebIcon, Field(plan, Table.Item, "WebIcon"));
        Assert.Equal(Piece.WebIcon, FieldOf(RowAt(plan, Table.Action, Piece.Ids.Action), "WebIcon"));
    }

    [Theory, MemberData(nameof(AllPieces))]
    public void AGameWithAllTheRowsToCopyHasNoProblems(PieceKind kind)
    {
        Assert.Empty(PieceRows.Problems(PieceRows.Plan(kind), (table, id) => IsStock(kind, table, id) ? Slot.Stock : Slot.Empty));
    }

    [Fact]
    public void RowsWeWroteEarlierCanBeWrittenAgain()
    {
        Assert.Empty(PieceRows.Problems(Plan(), (table, id) => IsStock(Piece, table, id) ? Slot.Stock : Slot.Ours));
    }

    [Fact]
    public void AGameRowAtOneOfOurIdsStopsTheWholePiece()
    {
        var problems = PieceRows.Problems(Plan(), (table, id) => IsStock(Piece, table, id) || (table == Table.Effect && id == Piece.Ids.Effect) ? Slot.Stock : Slot.Empty);

        Assert.Equal(new[] { $"Effect {Piece.Ids.Effect} is already used by the game" }, problems);
    }

    [Fact]
    public void AMissingRowToCopyIsReported()
    {
        var problems = PieceRows.Problems(Plan(), (table, id) => IsStock(Piece, table, id) && table != Table.Effect ? Slot.Stock : Slot.Empty);

        Assert.Equal(new[] { "Effect 100014014, the row to copy, is missing" }, problems);
    }

    private static bool IsStock(PieceKind kind, Table table, int id) => PieceRows.Plan(kind).Rows.Any(row => row.Table == table && row.CopyFrom == id);
}
