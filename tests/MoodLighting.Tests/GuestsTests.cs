using HomeDecor.Core;
using MoodLighting.Core;
using Xunit;
using PieceRows = MoodLighting.Core.PieceRows;
using PieceSettings = MoodLighting.Core.PieceSettings;
using PieceChoices = MoodLighting.Core.PieceChoices;

namespace MoodLighting.Tests;

/// <summary>What Home Decor is handed for each light.</summary>
public class GuestsTests
{
    private static readonly int[] Scraps = { 20001, 20002, 20003, 20004, 20005 };

    private static IReadOnlyList<GuestPiece> All(Func<PieceSettings, PieceSettings>? change = null, params int[] buttons)
    {
        var settings = PieceRows.All.Select(kind => change == null ? kind.Defaults : change(kind.Defaults)).ToList();

        return Guests.Of(PieceChoices.Of(settings, _ => true), settings, buttons);
    }

    private static GuestPiece Named(string part) => All().Single(guest => guest.Part == "MoodLighting_" + part);

    // Lights from 0.1.0 are saved with these ids, so a changed id would leave them behind.
    [Fact]
    public void EveryLightKeepsTheFurnitureIdItHad()
    {
        Assert.Equal(Enumerable.Range(996001, 31), All().Select(guest => guest.Furniture));
    }

    [Theory]
    [InlineData("Fairy", DecorSpot.Wall)]
    [InlineData("StarHook", DecorSpot.Wall)]
    [InlineData("StarLantern", DecorSpot.Ceiling)]
    [InlineData("Birch", DecorSpot.Floor)]
    [InlineData("Jars", DecorSpot.Top)]
    [InlineData("MoonLamp", DecorSpot.Top)]
    public void EachLightGoesWhereItIsMadeFor(string part, DecorSpot spot) => Assert.Equal(spot, Named(part).Spot);

    [Fact]
    public void EveryLightIsOnTheLightsTabAndUsesPower()
    {
        Assert.All(All(), guest => Assert.Equal(DecorTab.Lights, guest.Tab));
        Assert.All(All(), guest => Assert.InRange(guest.PowerUse, 1, 50));
        Assert.All(All(settings => settings with { PowerUse = 21 }), guest => Assert.Equal(21, guest.PowerUse));
    }

    [Fact]
    public void TheDefaultsCostOnlyScraps()
    {
        Assert.All(All(), guest => Assert.All(guest.Materials.Split(", "), pair => Assert.Contains(int.Parse(pair.Split(':')[0]), Scraps)));
    }

    [Fact]
    public void ThePlayersCostAndTheColorsButtonAreHandedOver()
    {
        var guest = All(settings => settings with { Cost = "20312:1;20004:2" }, 990002)[0];

        Assert.Equal("20312:1, 20004:2", guest.Materials);
        Assert.Equal(new[] { 990002 }, guest.Buttons);
    }
}
