using ExiledToolkit.Kit;
using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

public class MaterialListTests
{
    // Its default is what a list that cannot be used falls back to.
    private static readonly PieceKind Piece = Pieces.Paper;

    private static readonly int[] Fallback = MaterialList.Standard(Pieces.Paper.Defaults.Cost);

    private static bool AnyItem(int id) => true;

    [Fact]
    public void EachPairBecomesThatManyPiecesInOrder()
    {
        Assert.True(MaterialList.TryParse("20004:4, 20104:2", out var materials, out _));
        Assert.Equal(new[] { 20004, 20004, 20004, 20004, 20104, 20104 }, materials);
    }

    [Fact]
    public void AnItemListedTwiceIsAddedUp()
    {
        Assert.True(MaterialList.TryParse("20004:2; 20104:1, 20004:3", out var materials, out _));
        Assert.Equal(new[] { 20004, 20004, 20004, 20004, 20004, 20104 }, materials);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" , ")]
    [InlineData("20004")]
    [InlineData("20004:two")]
    [InlineData("20004:0")]
    [InlineData("0:2")]
    [InlineData("20004:100")]
    [InlineData("20004:60, 20004:40")]
    [InlineData("1:1, 2:1, 3:1, 4:1, 5:1, 6:1, 7:1, 8:1")]
    public void AListTheLightCannotUseIsRefusedWithAReason(string text)
    {
        Assert.False(MaterialList.TryParse(text, out var materials, out var problem));
        Assert.Empty(materials);
        Assert.NotEmpty(problem.En);
        Assert.NotEmpty(problem.Zh);
    }

    [Fact]
    public void SevenDifferentItemsAreAllowed()
    {
        Assert.True(MaterialList.TryParse("1:1, 2:1, 3:1, 4:1, 5:1, 6:1, 7:1", out var materials, out _));
        Assert.Equal(7, materials.Length);
    }

    [Fact]
    public void AUsableListIsChosen()
    {
        var (materials, problem) = MaterialList.Choose("20373:2", Piece, AnyItem);

        Assert.Equal(new[] { 20373, 20373 }, materials);
        Assert.Null(problem);
    }

    [Fact]
    public void AnEmptyListFallsBackToTheDefaultAndSaysSo()
    {
        var (materials, problem) = MaterialList.Choose(" ", Piece, AnyItem);

        Assert.Equal(Fallback, materials);
        Assert.Equal("The list is empty, so this light keeps its default cost.", problem!.Reason.En);
    }

    [Fact]
    public void AnUnreadableListFallsBackToTheDefault()
    {
        var (materials, problem) = MaterialList.Choose("scrap", Piece, AnyItem);

        Assert.Equal(Fallback, materials);
        Assert.Contains("not written as item id:count", problem!.Log);
    }

    [Fact]
    public void AnItemTheGameDoesNotHaveFallsBackToTheDefault()
    {
        var (materials, problem) = MaterialList.Choose("20373:1, 99999:1", Piece, id => id != 99999);

        Assert.Equal(Fallback, materials);
        Assert.Equal("The game has no item 99999, so this light keeps its default cost.", problem!.Reason.En);
        Assert.Equal("游戏里没有物品 99999，这件灯饰会改用默认花费。", problem.Reason.Zh);
    }

    [Fact]
    public void ABrokenDefaultThrows()
    {
        Assert.Throws<ArgumentException>(() => MaterialList.Standard("20004"));
    }

    [Fact]
    public void EachPiecesDefaultParses()
    {
        Assert.All(PieceRows.All, kind => Assert.NotEmpty(MaterialList.Standard(kind.Defaults.Cost)));
    }

    // Home Decor splits on exactly ", " and ":", and reads what is between them as whole numbers.
    [Fact]
    public void AListIsWrittenTheWayHomeDecorReadsIt()
    {
        Assert.True(MaterialList.TryParse("20002:1;20004:2,20002:2", out var list, out _));
        Assert.Equal("20002:3, 20004:2", MaterialList.Pairs(list));
    }
}
