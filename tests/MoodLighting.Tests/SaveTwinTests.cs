using ExiledToolkit.Lights;
using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

public class SaveTwinTests
{
    private static readonly IReadOnlyList<PieceKind> Kinds = PieceRows.All;

    private static readonly LookBook Looks = new();

    private static SaveTwin.Fields Placed(PieceKind kind) => new() { AgentConfigId = kind.Ids.Furniture };

    // Without the mod the game must find an id it knows, or the save does not load.
    [Fact]
    public void APlacedPieceIsSavedAsALedLightAndComesBackAsItself()
    {
        var kind = Pieces.Paper;
        var save = Placed(kind);

        Assert.True(SaveTwin.ToStock(ref save, Kinds, Looks));
        Assert.Equal(64000, save.AgentConfigId);
        Assert.StartsWith(SaveTwin.MarkerStart, save.Name);

        Assert.True(SaveTwin.FromStock(ref save, Kinds, Looks));
        Assert.Equal(kind.Ids.Furniture, save.AgentConfigId);
        Assert.Null(save.Name);
    }

    [Fact]
    public void APackedPieceSwapsItsPackedIdToo()
    {
        var kind = Pieces.Paper;
        var save = new SaveTwin.Fields { AgentConfigId = 7, IsBagFurniture = true, BagFurnitureConfigId = kind.Ids.Furniture };

        SaveTwin.ToStock(ref save, Kinds, Looks);

        Assert.Equal((7, 64000), (save.AgentConfigId, save.BagFurnitureConfigId));

        SaveTwin.FromStock(ref save, Kinds, Looks);

        Assert.Equal((7, kind.Ids.Furniture), (save.AgentConfigId, save.BagFurnitureConfigId));
    }

    // A real LED Light has no marker, so loading must never turn it into one of ours.
    [Fact]
    public void ARealLedLightStaysOne()
    {
        var save = new SaveTwin.Fields { AgentConfigId = 64000 };

        Assert.False(SaveTwin.ToStock(ref save, Kinds, Looks));
        Assert.False(SaveTwin.FromStock(ref save, Kinds, Looks));
        Assert.Equal(64000, save.AgentConfigId);
        Assert.Null(save.Name);
    }

    // Only the ids the marker names turn back: a marked packed id never changes the placed one.
    [Fact]
    public void OnlyTheIdsTheMarkerNamesAreTurnedBack()
    {
        var kind = Pieces.Paper;
        var save = new SaveTwin.Fields { AgentConfigId = 64000, IsBagFurniture = true, BagFurnitureConfigId = 64000, Name = kind.SaveMarker + "b" };

        SaveTwin.FromStock(ref save, Kinds, Looks);

        Assert.Equal((64000, kind.Ids.Furniture), (save.AgentConfigId, save.BagFurnitureConfigId));

        save = new SaveTwin.Fields { AgentConfigId = 64000, IsBagFurniture = true, BagFurnitureConfigId = 64000, Name = kind.SaveMarker + "a" };

        SaveTwin.FromStock(ref save, Kinds, Looks);

        Assert.Equal((kind.Ids.Furniture, 64000), (save.AgentConfigId, save.BagFurnitureConfigId));
    }

    [Fact]
    public void ASaveThatAlreadyHasANameIsLeftAlone()
    {
        var save = Placed(Pieces.Paper);

        save.Name = "Kitchen";

        Assert.False(SaveTwin.ToStock(ref save, Kinds, Looks));
        Assert.Equal((Pieces.Paper.Ids.Furniture, "Kitchen"), (save.AgentConfigId, save.Name));
    }

    [Fact]
    public void OtherFurnitureIsNotTouched()
    {
        var save = new SaveTwin.Fields { AgentConfigId = 20001, Name = "Kitchen" };

        Assert.False(SaveTwin.FromStock(ref save, Kinds, Looks));

        save.Name = null;

        Assert.False(SaveTwin.ToStock(ref save, Kinds, Looks));
        Assert.Equal(20001, save.AgentConfigId);
        Assert.Null(save.Name);
    }

    // A piece whose rows could not be added has no furniture row, and a save holding its id would not load.
    [Fact]
    public void APieceTheGameHasNoRowsForLoadsAsALedLight()
    {
        var skipped = Pieces.Paper;
        var save = Placed(skipped);

        SaveTwin.ToStock(ref save, Kinds, Looks);

        Assert.False(SaveTwin.FromStock(ref save, Kinds.Where(kind => kind != skipped).ToList(), Looks));
        Assert.Equal(64000, save.AgentConfigId);
    }

    private static LightLook Picked(PieceKind kind) =>
        new(kind.Look.Parts.Select(part => new KeyValuePair<string, Rgb>(part.Key, Rgb.Parse("#123456")!.Value)), new[] { Rgb.Parse("#00ff80")!.Value, Rgb.Parse("#ff0080")!.Value }, LightPattern.Chase, 150, 60, false);

    // The colors live in a number that means nothing the next time the game starts, so the save has to hold the look.
    [Fact]
    public void ThePickedColorsAreThereInTheNextGame()
    {
        var look = Picked(Pieces.Paper);
        var before = new LookBook();
        var save = Placed(Pieces.Paper) with { LookId = before.Keep(look) };

        SaveTwin.ToStock(ref save, Kinds, before);

        Assert.Equal(0, save.LookId);

        var after = new LookBook();

        after.Keep(Pieces.Named("Fairy").Look);
        SaveTwin.FromStock(ref save, Kinds, after);

        Assert.Equal(look.Text, after.Of(save.LookId)!.Text);
    }

    // An update can give a light a new part to color. A save from before then has no color for it.
    [Fact]
    public void APartTheSaveHasNoColorForGetsItsDefault()
    {
        var kind = Pieces.Paper;
        var full = Picked(kind);
        var missing = kind.Look.Parts[^1];
        var old = new LightLook(full.Parts.Where(part => part.Key != missing.Key), full.Lights, full.Pattern, full.Speed, full.Brightness, full.LightsRoom);
        var save = Placed(kind) with { LookId = Looks.Keep(old) };

        SaveTwin.ToStock(ref save, Kinds, Looks);
        SaveTwin.FromStock(ref save, Kinds, Looks);

        var back = Looks.Of(save.LookId)!;

        Assert.Equal(kind.Look.Parts.Select(part => part.Key), back.Parts.Select(part => part.Key));
        Assert.Equal(missing.Value, back.Parts[^1].Value);
        Assert.Equal(full.Lights, back.Lights);
    }

    [Fact]
    public void APackedPieceKeepsItsColorsToo()
    {
        var look = Picked(Pieces.Paper);
        var save = new SaveTwin.Fields { AgentConfigId = 7, IsBagFurniture = true, BagFurnitureConfigId = Pieces.Paper.Ids.Furniture, BagLookId = Looks.Keep(look) };

        SaveTwin.ToStock(ref save, Kinds, Looks);

        Assert.Equal(0, save.BagLookId);

        SaveTwin.FromStock(ref save, Kinds, Looks);

        Assert.Equal((0, look.Text), (save.LookId, Looks.Of(save.BagLookId)!.Text));
    }

    [Fact]
    public void APieceInItsDefaultColorsStaysOnThem()
    {
        var save = Placed(Pieces.Paper);

        SaveTwin.ToStock(ref save, Kinds, Looks);
        SaveTwin.FromStock(ref save, Kinds, Looks);

        Assert.Equal(0, save.LookId);
    }

    // A save made by hand or by a later version must still load.
    [Fact]
    public void ColorsThatCannotBeReadGiveTheDefaultOnes()
    {
        var save = new SaveTwin.Fields { AgentConfigId = 64000, Name = Pieces.Paper.SaveMarker + "a|nonsense" };

        Assert.True(SaveTwin.FromStock(ref save, Kinds, Looks));
        Assert.Equal((Pieces.Paper.Ids.Furniture, 0), (save.AgentConfigId, save.LookId));
    }

    public static IEnumerable<object[]> AllPieces => PieceRows.All.Select(kind => new object[] { kind });

    // The save skips everything this check says no to, so a piece it missed would be saved under an id the game
    // without the mod can't load.
    [Theory, MemberData(nameof(AllPieces))]
    public void TheSaveCheckFindsEveryPiecePlacedOrPacked(PieceKind kind)
    {
        Assert.True(PieceRows.HasPiece(kind.Ids.Furniture, false, 0));
        Assert.True(PieceRows.HasPiece(7, true, kind.Ids.Furniture));
    }

    [Fact]
    public void TheSaveCheckSkipsOnlyWhatToStockLeavesAlone()
    {
        var others = new[]
        {
            new SaveTwin.Fields { AgentConfigId = 64000 },
            new SaveTwin.Fields { AgentConfigId = 7, IsBagFurniture = true, BagFurnitureConfigId = 64000 },

            // A packed id only counts while the thing is packed.
            new SaveTwin.Fields { AgentConfigId = 7, IsBagFurniture = false, BagFurnitureConfigId = Pieces.Paper.Ids.Furniture },
        };

        foreach (var other in others)
        {
            var save = other;

            Assert.False(PieceRows.HasPiece(save.AgentConfigId, save.IsBagFurniture, save.BagFurnitureConfigId));
            Assert.False(SaveTwin.ToStock(ref save, Kinds, Looks));
        }
    }
}
