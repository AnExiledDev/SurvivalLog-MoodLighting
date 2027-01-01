using System.IO.Compression;
using System.Text;
using System.Text.Json;
using ExiledToolkit.Lights;
using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

/// <summary>The model files in the DLL, and the colors painted on them.</summary>
public class LightModelTests
{
    public static IEnumerable<object[]> AllPieces => PieceRows.All.Select(kind => new object[] { kind });

    private static byte[] FileOf(PieceKind kind) => File.ReadAllBytes(Repo.Above("assets", kind.ModelFile));

    private static LightModel ModelOf(PieceKind kind) => LightModel.Read(FileOf(kind));

    private static JsonElement HeadOf(PieceKind kind)
    {
        using var file = new StreamReader(new GZipStream(new MemoryStream(FileOf(kind)), CompressionMode.Decompress), Encoding.UTF8);

        return JsonDocument.Parse(file.ReadLine()!).RootElement;
    }

    private static LightLook Look(LightPattern pattern, params string[] lights) => new(Array.Empty<KeyValuePair<string, Rgb>>(), lights.Select(text => Rgb.Parse(text)!.Value), pattern);

    [Theory, MemberData(nameof(AllPieces))]
    public void EveryModelCanBeDrawn(PieceKind kind)
    {
        var model = ModelOf(kind);
        var dots = model.Glows.Count + model.Parts.Count;

        Assert.NotEmpty(model.Bulbs);
        Assert.All(model.Glows, glow => Assert.InRange(glow.Bulb, 0, model.Bulbs.Count - 1));
        Assert.InRange(model.TriangleCount, 100, 200_000);
        Assert.True(Palette.HeightOf(dots) * Palette.Width >= dots);

        foreach (var mesh in model.Meshes)
        {
            Assert.All(mesh.Triangles, corner => Assert.InRange(corner, 0, mesh.VertexCount - 1));
            Assert.All(mesh.Positions.Concat(mesh.Normals), value => Assert.True(float.IsFinite(value)));
            Assert.Equal(mesh.VertexCount * 2, mesh.Uvs.Length);
        }
    }

    // A piece on the floor stands on it, and one on a wall never goes into it.
    [Theory, MemberData(nameof(AllPieces))]
    public void EveryModelFitsItsSpot(PieceKind kind)
    {
        var (min, max) = ModelOf(kind).Bounds();

        if (kind.IsOnFloor) Assert.InRange(min.Y, -0.01f, 0.02f);
        if (kind.Surface == "wall") Assert.InRange(max.Z, -0.5f, 0.002f);

        Assert.InRange(max.X - min.X, 0.05f, 3f);
        Assert.InRange(max.Y - min.Y, 0.05f, 3f);
    }

    // The parts the player can color are the ones the model has.
    [Theory, MemberData(nameof(AllPieces))]
    public void EveryPartInTheColorsWindowIsOnTheModel(PieceKind kind)
    {
        var model = ModelOf(kind);
        var onModel = model.Parts.Select(part => part.Id).Append(model.Skin?.Part).OfType<string>().Distinct().OrderBy(id => id);

        Assert.Equal(kind.Look.Parts.Select(part => part.Key).OrderBy(id => id), onModel);
        Assert.Equal(kind.Look.Parts.Select(part => part.Key), kind.Colors.Select(part => part.Id));
    }

    // The icons were drawn with the model file's colors, so the default has to be the same.
    [Theory, MemberData(nameof(AllPieces))]
    public void TheDefaultColorsAreTheModelsOwn(PieceKind kind)
    {
        var head = HeadOf(kind);

        Assert.Equal(head.GetProperty("lights").EnumerateArray().Select(light => light.GetString()), kind.Look.Lights.Select(light => light.ToString()));

        foreach (var part in kind.Look.Parts) Assert.Equal(head.GetProperty(part.Key).GetString(), part.Value.ToString());
    }

    [Theory, MemberData(nameof(AllPieces))]
    public void EveryFileThePieceNeedsIsThere(PieceKind kind)
    {
        Assert.True(File.Exists(Repo.Above("assets", kind.IconFile)), kind.IconFile);

        if (ModelOf(kind).Skin is { } skin) Assert.True(File.Exists(Repo.Above("assets", skin.Picture)), skin.Picture);
    }

    [Fact]
    public void ANewCordColorOnlyChangesTheCord()
    {
        var kind = Pieces.Named("Edison");
        var model = ModelOf(kind);
        var before = Palette.Blank(model);
        var after = Palette.Blank(model);
        var parts = kind.Look.Parts.Select(part => new KeyValuePair<string, Rgb>(part.Key, part.Key == "cord" ? Rgb.Parse("#ffffff")!.Value : part.Value));

        Palette.Colors(model, kind.Look, before);
        Palette.Colors(model, new LightLook(parts, kind.Look.Lights, kind.Look.Pattern), after);

        for (var i = 0; i < model.Parts.Count; i++)
        {
            var at = (model.Glows.Count + i) * 4;

            Assert.Equal(model.Parts[i].Id == "cord", !before.AsSpan(at, 4).SequenceEqual(after.AsSpan(at, 4)));
        }

        Assert.True(before.AsSpan(0, model.Glows.Count * 4).SequenceEqual(after.AsSpan(0, model.Glows.Count * 4)));
    }

    // The birch's bark is a picture, so its color goes over that and not on the palette.
    [Fact]
    public void ANewBarkColorReachesTheBark()
    {
        var kind = Pieces.Named("Birch");
        var look = new LightLook(new[] { new KeyValuePair<string, Rgb>("cord", Rgb.Parse("#ff0000")!.Value) }, kind.Look.Lights, kind.Look.Pattern);

        Assert.Equal((1f, 0f, 0f), Palette.SkinTint(ModelOf(kind), look));
        Assert.Equal((1f, 1f, 1f), Palette.SkinTint(ModelOf(Pieces.Named("Photos")), look));
    }

    [Theory, MemberData(nameof(AllPieces))]
    public void TheBulbsShineInTheColorThatWasPicked(PieceKind kind)
    {
        var model = ModelOf(kind);
        var glow = Palette.Blank(model);

        Palette.Glow(model, Look(LightPattern.Steady, "#00ff00"), 1, glow);

        for (var i = 0; i < model.Glows.Count; i++)
        {
            if (glow[i * 4 + 1] < 20) continue;

            Assert.True(glow[i * 4 + 1] > glow[i * 4] && glow[i * 4 + 1] > glow[i * 4 + 2], $"dot {i} is not green");
        }

        // Paper and moon lamps glow through their picture and have no bulbs to see.
        if (model.Glows.Count > 0) Assert.Contains(Enumerable.Range(0, model.Glows.Count), i => glow[i * 4 + 1] > 150);
        else Assert.True(Palette.SkinGlow(model, Look(LightPattern.Steady, "#00ff00"), 1).G > 0.5f);

        var (r, g, b, level) = Palette.Room(model, Look(LightPattern.Steady, "#00ff00"), 1);

        Assert.True(g > r && g > b && level > 0.5f);
    }

    // A moving piece redraws its picture many times a second, so each redraw must leave nothing for the collector.
    [Fact]
    public void RedrawingAMovingPieceMakesNoGarbage()
    {
        var model = ModelOf(Pieces.Named("Classic"));
        var look = Look(LightPattern.Chase, "#ff0000", "#0000ff");
        var bytes = Palette.Blank(model);

        Palette.Glow(model, look, 0.5f, bytes);
        Palette.Peak(model, look);

        var before = GC.GetAllocatedBytesForCurrentThread();

        Palette.Glow(model, look, 1.5f, bytes);
        Palette.Peak(model, look);

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    [Fact]
    public void AMovingPatternChangesThePictureAndASteadyOneDoesNot()
    {
        var model = ModelOf(Pieces.Named("Classic"));

        Assert.Equal(GlowAt(LightPattern.Steady, 0), GlowAt(LightPattern.Steady, 3.3f));
        Assert.NotEqual(GlowAt(LightPattern.Chase, 0), GlowAt(LightPattern.Chase, 3.3f));

        byte[] GlowAt(LightPattern pattern, float time)
        {
            var bytes = Palette.Blank(model);

            Palette.Glow(model, Look(pattern, "#ff0000", "#0000ff"), time, bytes);

            return bytes;
        }
    }

    [Fact]
    public void BrightnessMovesThePeak()
    {
        var kind = Pieces.Paper;
        var dim = new LightLook(kind.Look.Parts, kind.Look.Lights, kind.Look.Pattern, brightness: 50);

        Assert.Equal(Palette.Peak(ModelOf(kind), kind.Look) / 2, Palette.Peak(ModelOf(kind), dim), 3);
    }

    // Every blob stays inside the lamp's glass, however long the game runs.
    [Fact]
    public void TheLavaStaysInItsGlass()
    {
        var model = ModelOf(Pieces.Named("Lava"));
        var ((minX, minY, _), (maxX, maxY, _)) = model.Bounds();

        Assert.Equal(9, model.Movers);

        for (var blob = 0; blob < model.Movers; blob++)
        for (var time = 0f; time < 600; time += 0.7f)
        {
            var (at, _) = LavaMotion.Blob(blob, time);

            Assert.InRange(at.X, minX, maxX);
            Assert.InRange(at.Y, minY, maxY);
        }
    }

    [Fact]
    public void TheRoomLightFollowsItsSettings()
    {
        Assert.Equal(0, new RoomLight(false, 100, 7).Intensity(2, 1));
        Assert.Equal(new RoomLight(true, 100, 7).Intensity(2, 1) * 1.5f, new RoomLight(true, 150, 7).Intensity(2, 1), 3);
    }

    // The number sits in the game's dye field, and 1 to 8 there are the game's dyes.
    [Fact]
    public void ALooksNumberIsNeverOneOfTheGamesDyes()
    {
        var book = new LookBook();
        var red = book.Keep(Look(LightPattern.Steady, "#ff0000"));

        Assert.True(red > 8);
        Assert.Equal(red, book.Keep(Look(LightPattern.Steady, "#ff0000")));
        Assert.NotEqual(red, book.Keep(Look(LightPattern.Fade, "#ff0000")));
        Assert.All(Enumerable.Range(0, 9), dye => Assert.Null(book.Of(dye)));
    }
}
