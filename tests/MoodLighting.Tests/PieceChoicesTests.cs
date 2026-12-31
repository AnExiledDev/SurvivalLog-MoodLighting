using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

/// <summary>
/// The pieces' materials and returns are settled once for the table rows and the Mod Manager's questions alike, so
/// what the Mods screen says about a list is what the game then does with it.
/// </summary>
public class PieceChoicesTests
{
    private const string Section = "Paper";
    private const string HalfOfTheDefault = "20376:2,20001:2";

    private static IReadOnlyList<PieceChoice> Choices(Func<PieceSettings, PieceSettings>? change = null) =>
        PieceChoices.Of(PieceRows.All.Select(kind => change != null && kind == Pieces.Paper ? change(kind.Defaults) : kind.Defaults).ToList(), id => id != 99999, _ => null);

    private static PieceChoice Lamp(IReadOnlyList<PieceChoice> choices) => choices.Single(choice => choice.Kind == Pieces.Paper);

    [Fact]
    public void WithTheDefaultsTheListsCanBeUsedAndABlankReturnsGivesBackHalf()
    {
        var choices = Choices();

        Assert.Equal("", PieceChoices.Problem(choices, Section, "Materials", false));
        Assert.Equal("", PieceChoices.Problem(choices, Section, "Returns", false));
        Assert.Equal(HalfOfTheDefault, PieceChoices.Blank(choices, Section, "Returns"));
        Assert.Equal(MaterialList.Standard(HalfOfTheDefault), Lamp(choices).Back);
        Assert.Equal("Follows Return percent: 50% of the materials.", PieceChoices.BlankNote(choices, Section, "Returns", false));
        Assert.Equal("按「Return percent」返还材料的 50%。", PieceChoices.BlankNote(choices, Section, "Returns", true));
    }

    [Fact]
    public void TheBlankReturnsFollowsTheReturnPercent()
    {
        var choices = Choices(settings => settings with { ReturnPercent = 100 });

        Assert.Equal("20376:3,20001:4,20372:1", PieceChoices.Blank(choices, Section, "Returns"));
        Assert.StartsWith("Follows Return percent: 100%", PieceChoices.BlankNote(choices, Section, "Returns", false));
    }

    [Fact]
    public void ABlankReturnsFollowsThePlayersMaterials()
    {
        var choices = Choices(settings => settings with { Materials = "20312:4" });

        Assert.Equal("20312:2", PieceChoices.Blank(choices, Section, "Returns"));
        Assert.Equal(new[] { 20312, 20312 }, Lamp(choices).Back);
    }

    // The piece is made of its default when the player's list fails, so that is what a blank Returns halves.
    [Fact]
    public void ABlankReturnsFollowsTheDefaultWhenThePlayersMaterialsFail()
    {
        var choices = Choices(settings => settings with { Materials = "99999:2" });

        Assert.Equal(HalfOfTheDefault, PieceChoices.Blank(choices, Section, "Returns"));
        Assert.StartsWith("The game has no item 99999,", PieceChoices.Problem(choices, Section, "Materials", false));
        Assert.StartsWith("游戏里没有物品 99999", PieceChoices.Problem(choices, Section, "Materials", true));
    }

    [Fact]
    public void AReturnsListSetByHandIsWhatComesBack()
    {
        var listed = Choices(settings => settings with { Returns = "20312:2" });

        Assert.Equal(new[] { 20312, 20312 }, Lamp(listed).Back);
        Assert.Equal("", PieceChoices.Problem(listed, Section, "Returns", false));
        Assert.Equal(HalfOfTheDefault, PieceChoices.Blank(listed, Section, "Returns"));
        Assert.Empty(Lamp(Choices(settings => settings with { Returns = "none" })).Back);
    }

    [Fact]
    public void AReturnsListTheGameCannotUseIsExplainedOnTheScreen()
    {
        var choices = Choices(settings => settings with { Returns = "99999:1" });

        Assert.StartsWith("The game has no item 99999, so taking the piece down gives back", PieceChoices.Problem(choices, Section, "Returns", false));
        Assert.Equal(MaterialList.Standard(HalfOfTheDefault), Lamp(choices).Back);
    }

    [Fact]
    public void OtherSettingsGetNoAnswer()
    {
        var choices = Choices(settings => settings with { Materials = "" });

        Assert.Equal("", PieceChoices.Problem(choices, Section, "PowerCost", false));
        Assert.Equal("", PieceChoices.Problem(choices, "Dismantle", "ReturnPercent", false));
        Assert.Equal("", PieceChoices.Blank(choices, Section, "Materials"));
        Assert.Equal("", PieceChoices.BlankNote(choices, Section, "Materials", false));
        Assert.NotEqual("", PieceChoices.Problem(choices, Section, "Materials", false));
    }
}
