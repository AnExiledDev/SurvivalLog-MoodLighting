using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

/// <summary>
/// What a light costs is settled once for the Decorate screen and the Mod Manager's questions alike, so what the Mods
/// screen says about a list is what the game then does with it.
/// </summary>
public class PieceChoicesTests
{
    private const string Section = "Paper";

    private static IReadOnlyList<PieceChoice> Choices(string? cost = null) =>
        PieceChoices.Of(PieceRows.All.Select(kind => cost != null && kind == Pieces.Paper ? kind.Defaults with { Cost = cost } : kind.Defaults).ToList(), id => id != 99999);

    private static PieceChoice Lamp(IReadOnlyList<PieceChoice> choices) => choices.Single(choice => choice.Kind == Pieces.Paper);

    [Fact]
    public void EveryDefaultCanBeUsed() => Assert.All(Choices(), choice => Assert.Null(choice.Problem));

    [Fact]
    public void ThePlayersListIsWhatTheLightCosts()
    {
        var choices = Choices("20312:2");

        Assert.Equal(new[] { 20312, 20312 }, Lamp(choices).Cost);
        Assert.Equal("", PieceChoices.Problem(choices, Section, "Cost", false));
    }

    [Fact]
    public void AListThatFailsFallsBackAndTheScreenSaysWhy()
    {
        var choices = Choices("99999:2");

        Assert.Equal(MaterialList.Standard(Pieces.Paper.Defaults.Cost), Lamp(choices).Cost);
        Assert.StartsWith("The game has no item 99999,", PieceChoices.Problem(choices, Section, "Cost", false));
        Assert.StartsWith("游戏里没有物品 99999", PieceChoices.Problem(choices, Section, "Cost", true));
    }

    [Fact]
    public void OtherSettingsAndOtherLightsGetNoAnswer()
    {
        var choices = Choices("");

        Assert.NotEqual("", PieceChoices.Problem(choices, Section, "Cost", false));
        Assert.Equal("", PieceChoices.Problem(choices, Section, "PowerCost", false));
        Assert.Equal("", PieceChoices.Problem(choices, "Fairy", "Cost", false));
        Assert.Equal("", PieceChoices.Problem(choices, "Uninstall", "UninstallPrep", false));
    }
}
