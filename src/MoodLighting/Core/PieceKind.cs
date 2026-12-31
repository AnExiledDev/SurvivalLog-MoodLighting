using System;
using System.Collections.Generic;
using ExiledToolkit.Kit;
using ExiledToolkit.Lights;

namespace MoodLighting.Core;

/// <summary>The ids of one piece's rows: the recipe crafts the package item, and the package's unpack action and effect place the furniture.</summary>
public sealed record RowIds(int Item, int Furniture, int Recipe, int Action, int Effect);

/// <summary>A piece's name and description.</summary>
public sealed record PieceText(Phrase Name, Phrase Description);

/// <summary>
/// What the player sets for one piece. Materials is written as id:count pairs, "20102:1, 20104:1". Returns is what
/// taking the piece down gives back, written the same way: blank gives back ReturnPercent of the materials, "none"
/// nothing.
/// </summary>
public sealed record PieceSettings(
    string Materials,
    int CraftLevel,
    int ShopPrice,
    int ShopStock,
    int ReturnPercent = MaterialList.DefaultReturnPercent,
    string Returns = "",
    int PowerUse = 0);

/// <summary>One light the mod adds: its own ids, model and text, its colors, and the settings it starts with.</summary>
public sealed record PieceKind
{
    /// <summary>The Electric Heater, whose package, recipe, action and effect rows ours are copied from.</summary>
    private const int HeaterItem = 14014;

    /// <summary>The LED Light. Our furniture rows are copied from it, and a save holds it in place of a piece.</summary>
    private const int LedLight = 64000;

    /// <summary>Electronic Components, what a package becomes when the player gets ready to remove the mod.</summary>
    public const int UninstallItem = 20210;

    public static readonly RowIds Stock = new(HeaterItem, LedLight, 314, 100014014, 100014014);

    /// <summary>The game's prefab the models are built on. It has a light and the parts that turn it on and off.</summary>
    public const string StockPrefab = "P_WallLight_003_S1_M01";

    public Phrase Title { get; init; }

    public Phrase Description { get; init; }

    /// <summary>The English name, for the log.</summary>
    public string Name => Title.En;

    /// <summary>"Fairy": the middle of each text key, MoodLighting_Fairy_Name.</summary>
    public string Part { get; init; } = "";

    public RowIds Ids { get; init; } = new(0, 0, 0, 0, 0);

    /// <summary>The kind of spot it goes on: 1 small, 2 medium, 4 wall.</summary>
    public int SpotType { get; init; }

    /// <summary>Where Floor Plan lets it go: "wall", "floor", "ceiling" or "top", joined with "+".</summary>
    public string Surface { get; init; } = "";

    public bool IsOnFloor => Surface.StartsWith("floor", StringComparison.Ordinal);

    /// <summary>The box that stands there until it is unpacked.</summary>
    public string BoxPrefab => SpotType == 1 ? "P_WoodBox_01" : "P_WoodBox_02";

    /// <summary>The parts the player can color, besides the lights.</summary>
    public IReadOnlyList<ColorPart> Colors { get; init; } = Array.Empty<ColorPart>();

    /// <summary>The colors and pattern it starts with.</summary>
    public LightLook Look { get; init; } = new(Array.Empty<KeyValuePair<string, Rgb>>(), Array.Empty<Rgb>());

    /// <summary>The prefab the furniture row names. The game has none by this name; the mod hands it the piece's own model.</summary>
    public string ResName => "P_MoodLighting_" + Part;

    /// <summary>The model inside the DLL.</summary>
    public string ModelFile => Part + ".lightmesh";

    /// <summary>The icon inside the DLL, and its file name where the web UI looks for it.</summary>
    public string IconFile => $"UI_Item_Icon_MoodLighting_{Part}.png";

    /// <summary>Where the web UI finds the icon, written the way the game writes its own (from a page two folders below WebUI).</summary>
    public string WebIcon => "../../" + PieceRows.WebIconFolder + "/" + IconFile;

    /// <summary>What the save's name field starts with while this piece is saved as an LED Light.</summary>
    public string SaveMarker => $"{SaveTwin.MarkerStart}.{Part}:";

    public PieceSettings Defaults { get; init; } = new("", 0, 0, 0);

    public string Key(string part) => $"MoodLighting_{Part}_{part}";

    /// <summary>Its section of the settings.</summary>
    public string Section => Part;

    /// <summary>The names and descriptions its rows point at, under their text keys.</summary>
    public IReadOnlyList<Text> Lines
    {
        get
        {
            var package = Texts.Package.With(Title);

            return new[]
            {
                new Text(Key("Package"), package),
                new Text(Key("Name"), Title),
                new Text(Key("Des"), Description),
                new Text(Key("Unpack"), Texts.Unpack.With(package)),
                new Text(Key("Unpacking"), Texts.Unpacking.With(package)),
            };
        }
    }
}
