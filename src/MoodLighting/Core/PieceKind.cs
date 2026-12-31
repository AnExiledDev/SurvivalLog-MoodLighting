using System;
using System.Collections.Generic;
using ExiledToolkit.Kit;
using ExiledToolkit.Lights;

namespace MoodLighting.Core;

/// <summary>The ids of one piece's rows: the recipe crafts the package item, and the package's unpack action and effect place the furniture.</summary>
public sealed record RowIds(int Item, int Furniture, int Recipe, int Action, int Effect);

/// <summary>A piece's name and description.</summary>
public sealed record PieceText(Phrase Name, Phrase Description);

/// <summary>The settings of one light.</summary>
/// <param name="Cost">The scraps it takes to put up, written "20002:3, 20004:1".</param>
public sealed record PieceSettings(string Cost, int PowerUse);

/// <summary>One light the mod adds: its own ids, model and text, its colors, and the settings it starts with.</summary>
public sealed record PieceKind
{
    /// <summary>The Electric Heater, whose package, action and effect rows ours are copied from.</summary>
    private const int HeaterItem = 14014;

    /// <summary>The LED Light. A save holds it in place of a piece.</summary>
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

    /// <summary>Where it goes: "wall", "floor", "ceiling" or "top", joined with "+".</summary>
    public string Surface { get; init; } = "";

    public bool IsOnFloor => Surface.StartsWith("floor", StringComparison.Ordinal);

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

    public PieceSettings Defaults { get; init; } = new("", 0);

    public string Key(string part) => $"MoodLighting_{Part}_{part}";

    /// <summary>Its section of the settings.</summary>
    public string Section => Part;

    /// <summary>The text of its package, under the text keys. Home Decor writes the light's name and description.</summary>
    public IReadOnlyList<Text> Lines
    {
        get
        {
            var package = Texts.Package.With(Title);

            return new[]
            {
                new Text(Key("Package"), package),
                new Text(Key("Unpack"), Texts.Unpack.With(package)),
                new Text(Key("Unpacking"), Texts.Unpacking.With(package)),
            };
        }
    }
}
