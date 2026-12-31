using ExiledToolkit.Kit;
using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

public sealed class TextsTests
{
    // A line with its Chinese missing, or a {0} only one language has, shows the player a broken sentence.
    [Fact]
    public void EveryLineHasBothLanguagesWithTheSameSlots()
    {
        Assert.NotEmpty(TextsCheck.Collect(typeof(Texts)));
        Assert.Empty(TextsCheck.Problems(typeof(Texts)));
    }

    // The package and unpack lines are built from the piece's name, so each language has to get its own name.
    [Fact]
    public void APackageAndItsUnpackLinesNameThePieceInEachLanguage()
    {
        var lines = Pieces.Paper.Lines.ToDictionary(line => line.Key);

        Assert.Equal("Paper Floor Lamp Package", lines["MoodLighting_Paper_Package"].En);
        Assert.Equal("落地纸灯包裹", lines["MoodLighting_Paper_Package"].Zh);
        Assert.Equal("Unpack Paper Floor Lamp Package", lines["MoodLighting_Paper_Unpack"].En);
        Assert.Equal("拆封 落地纸灯包裹", lines["MoodLighting_Paper_Unpack"].Zh);
        Assert.Equal("Unpacking Paper Floor Lamp Package...", lines["MoodLighting_Paper_Unpacking"].En);
        Assert.Equal("拆封 落地纸灯包裹中…", lines["MoodLighting_Paper_Unpacking"].Zh);
    }

    // The Chinese note on a list that can't be read says what is wrong with it, like the English one.
    [Fact]
    public void AnUnreadableListSaysWhyInEachLanguage()
    {
        var (_, problem) = MaterialList.Choose("20102", Pieces.Paper, _ => true, _ => null, Array.Empty<(PieceKind, IReadOnlyList<int>, bool)>());

        Assert.Equal("The list cannot be read ('20102' is not written as item id:count), so the piece keeps its default materials.", problem!.Reason.En);
        Assert.Equal("这份清单无法读取（「20102」没有写成「物品编号:数量」），这件灯饰会改用默认材料。", problem.Reason.Zh);
    }
}
