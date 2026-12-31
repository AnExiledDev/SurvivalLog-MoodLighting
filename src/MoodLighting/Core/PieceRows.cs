using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Kit;
using ExiledToolkit.Lights;

namespace MoodLighting.Core;

public enum Table
{
    Item,
    Furniture,
    Recipe,
    Action,
    Effect,
}

/// <summary>One field to set on a row, by the name the table gives it: an int, a float, a string, a bool or an int[] list.</summary>
public sealed record RowField(string Name, object Value);

/// <summary>A row to add: a copy of the stock row <paramref name="CopyFrom"/> under <paramref name="Id"/>, with these fields changed.</summary>
public sealed record RowPlan(Table Table, int Id, int CopyFrom, IReadOnlyList<RowField> Fields);

/// <summary>A text key the rows point at, and the line written under it in each language.</summary>
public sealed record Text(string Key, FilledPhrase Line)
{
    public Text(string key, Phrase phrase)
        : this(key, phrase.With())
    {
    }

    public string En => Line.En;

    public string Zh => Line.Zh;
}

public sealed record PiecePlan(IReadOnlyList<RowPlan> Rows, IReadOnlyList<Text> Lines);

/// <summary>What the game's tables hold at one id, as far as writing our rows is concerned.</summary>
public enum Slot
{
    Empty,
    Ours,
    Stock,
}

/// <summary>
/// The lights and the table rows that make them. Each row is a copy of a game row with our fields changed, so a light
/// installs, moves and comes down like any other.
/// </summary>
public static class PieceRows
{
    /// <summary>The mod's own folder of icons, below WebUI.</summary>
    public const string WebIconFolder = "Res/Mods/MoodLighting";

    /// <summary>
    /// The Production levels a recipe can ask for. A new game starts at 1, and the game never hides a level 1 recipe, so
    /// the lowest is 2.
    /// </summary>
    public const int LowestCraftLevel = 2;
    public const int TopCraftLevel = 5;

    /// <summary>The pre-disaster furniture shops (Config_ShopFurniture).</summary>
    public static readonly IReadOnlyList<int> Shops = new[] { 1, 14, 15, 16 };

    /// <summary>The game's Turn on and Turn off buttons.</summary>
    private static readonly int[] SwitchButtons = { 1722, 1723 };

    /// <summary>The pieces in the game. Every row, setting, shop listing, text line, icon and model comes from this list.</summary>
    public static readonly IReadOnlyList<PieceKind> All = new[]
    {
        Piece(1, "Fairy", new(Texts.Fairy.Name, Texts.Fairy.Description), "wall", spotType: 4, cord: (Texts.Parts.Wire, "#c9a05a"), body: null, new[] { "#ffb056" }, LightPattern.Twinkle,
            new PieceSettings("20372:2, 20002:1", CraftLevel: 2, ShopPrice: 15, ShopStock: 1, PowerUse: 1)),
        Piece(2, "Globe", new(Texts.Globe.Name, Texts.Globe.Description), "wall", spotType: 4, cord: (Texts.Parts.Cord, "#26282a"), body: null, new[] { "#ffc37a" }, LightPattern.Steady,
            new PieceSettings("20372:2, 20002:3", CraftLevel: 2, ShopPrice: 20, ShopStock: 1, PowerUse: 1)),
        Piece(3, "Edison", new(Texts.Edison.Name, Texts.Edison.Description), "wall", spotType: 4, cord: (Texts.Parts.Cord, "#2a2523"), body: (Texts.Parts.Sockets, "#b08a48"), new[] { "#ff9a3d" }, LightPattern.Steady,
            new PieceSettings("20372:2, 20002:3, 20004:1", CraftLevel: 2, ShopPrice: 25, ShopStock: 1, PowerUse: 1)),
        Piece(4, "Classic", new(Texts.Classic.Name, Texts.Classic.Description), "wall", spotType: 4, cord: (Texts.Parts.Cord, "#1f5a2e"), body: null, new[] { "#ff2a1c", "#1fc83a", "#ffae1c", "#2a62ff" }, LightPattern.Chase,
            new PieceSettings("20372:2, 20002:2, 20003:1", CraftLevel: 2, ShopPrice: 20, ShopStock: 1, PowerUse: 1)),
        Piece(5, "Lanterns", new(Texts.Lanterns.Name, Texts.Lanterns.Description), "wall", spotType: 4, cord: (Texts.Parts.Cord, "#3a2a22"), body: (Texts.Parts.CapsAndTassels, "#c0392b"), new[] { "#ff6a3a", "#ffb347", "#ff8fa8" }, LightPattern.Steady,
            new PieceSettings("20372:1, 20001:4, 20002:1", CraftLevel: 2, ShopPrice: 25, ShopStock: 1, PowerUse: 1)),
        Piece(6, "Icicle", new(Texts.Icicle.Name, Texts.Icicle.Description), "wall", spotType: 4, cord: (Texts.Parts.Wire, "#e8ecee"), body: null, new[] { "#bfe0ff" }, LightPattern.Twinkle,
            new PieceSettings("20372:2, 20103:1, 20002:1", CraftLevel: 2, ShopPrice: 20, ShopStock: 1, PowerUse: 1)),
        Piece(7, "Curtain", new(Texts.Curtain.Name, Texts.Curtain.Description), "wall", spotType: 4, cord: (Texts.Parts.Wire, "#d9c9a4"), body: (Texts.Parts.Rod, "#8a6a3a"), new[] { "#ffb056" }, LightPattern.Twinkle,
            new PieceSettings("20372:4, 20002:2, 20376:1", CraftLevel: 3, ShopPrice: 40, ShopStock: 1, PowerUse: 2)),
        Piece(8, "Net", new(Texts.Net.Name, Texts.Net.Description), "wall", spotType: 4, cord: (Texts.Parts.Net, "#2d5f3a"), body: null, new[] { "#ff2a1c", "#1fc83a", "#ffae1c", "#2a62ff" }, LightPattern.Twinkle,
            new PieceSettings("20372:4, 20002:2", CraftLevel: 3, ShopPrice: 30, ShopStock: 1, PowerUse: 1)),
        Piece(9, "Stars", new(Texts.Stars.Name, Texts.Stars.Description), "wall", spotType: 4, cord: (Texts.Parts.Cord, "#f0ead8"), body: null, new[] { "#ffd76a", "#fff0c8" }, LightPattern.Steady,
            new PieceSettings("20372:2, 20103:1, 20002:2", CraftLevel: 2, ShopPrice: 20, ShopStock: 1, PowerUse: 1)),
        Piece(10, "Chili", new(Texts.Chili.Name, Texts.Chili.Description), "wall", spotType: 4, cord: (Texts.Parts.Cord, "#2c5a26"), body: (Texts.Parts.Stems, "#4f8a2c"), new[] { "#ff2410" }, LightPattern.Steady,
            new PieceSettings("20372:2, 20003:3", CraftLevel: 2, ShopPrice: 20, ShopStock: 1, PowerUse: 1)),
        Piece(11, "Photos", new(Texts.Photos.Name, Texts.Photos.Description), "wall", spotType: 4, cord: (Texts.Parts.Wire, "#8a7350"), body: (Texts.Parts.PhotoFrames, "#f6f2ea"), new[] { "#ffc070" }, LightPattern.Steady,
            new PieceSettings("20372:1, 20001:2, 20376:1", CraftLevel: 2, ShopPrice: 20, ShopStock: 1, PowerUse: 1)),
        Piece(12, "Ivy", new(Texts.Ivy.Name, Texts.Ivy.Description), "wall", spotType: 4, cord: (Texts.Parts.Vine, "#4a3a24"), body: (Texts.Parts.Leaves, "#4f8a3c"), new[] { "#ffd890" }, LightPattern.Twinkle,
            new PieceSettings("20372:2, 20103:2, 20002:1", CraftLevel: 2, ShopPrice: 25, ShopStock: 1, PowerUse: 1)),
        Piece(13, "Strip", new(Texts.Strip.Name, Texts.Strip.Description), "wall", spotType: 4, cord: (Texts.Parts.EndCaps, "#d8dadc"), body: (Texts.Parts.Channel, "#b9bdc1"), new[] { "#ff3fb4", "#8a4bff", "#22c8ff" }, LightPattern.Flow,
            new PieceSettings("20372:1, 20210:1, 20003:2", CraftLevel: 3, ShopPrice: 35, ShopStock: 1, PowerUse: 1)),
        Piece(14, "Infinity", new(Texts.Infinity.Name, Texts.Infinity.Description), "wall", spotType: 4, cord: null, body: (Texts.Parts.Frame, "#1c1d20"), new[] { "#22c8ff", "#7a4bff", "#ff3fb4" }, LightPattern.Flow,
            new PieceSettings("20210:2, 20002:4, 20376:2", CraftLevel: 4, ShopPrice: 70, ShopStock: 1, PowerUse: 1)),
        Piece(15, "Hex", new(Texts.Hex.Name, Texts.Hex.Description), "wall", spotType: 4, cord: null, body: (Texts.Parts.Edges, "#eceff1"), new[] { "#ff3fb4", "#8a4bff", "#2b7bff", "#22d8e8" }, LightPattern.Steady,
            new PieceSettings("20210:2, 20103:3", CraftLevel: 4, ShopPrice: 70, ShopStock: 1, PowerUse: 2)),
        Piece(16, "Halo", new(Texts.Halo.Name, Texts.Halo.Description), "wall", spotType: 4, cord: null, body: (Texts.Parts.Rings, "#2a2c2f"), new[] { "#ffd2a0" }, LightPattern.Steady,
            new PieceSettings("20210:1, 20361:2, 20103:1", CraftLevel: 3, ShopPrice: 60, ShopStock: 1, PowerUse: 2)),
        Piece(17, "Rope", new(Texts.Rope.Name, Texts.Rope.Description), "wall", spotType: 4, cord: (Texts.Parts.Clips, "#e8e8e8"), body: null, new[] { "#2ee6c8", "#2b7bff" }, LightPattern.Flow,
            new PieceSettings("20372:2, 20103:2", CraftLevel: 3, ShopPrice: 35, ShopStock: 1, PowerUse: 1)),
        Piece(18, "Bar", new(Texts.Bar.Name, Texts.Bar.Description), "floor", spotType: 2, cord: (Texts.Parts.Cable, "#1d1e20"), body: (Texts.Parts.Stand, "#232427"), new[] { "#ff4fa0", "#7a4bff", "#2bb8ff" }, LightPattern.Flow,
            new PieceSettings("20210:2, 20360:1, 20003:1", CraftLevel: 3, ShopPrice: 60, ShopStock: 1, PowerUse: 2)),
        Piece(19, "Heart", new(Texts.Heart.Name, Texts.Heart.Description), "wall", spotType: 4, cord: (Texts.Parts.Cable, "#1d1e20"), body: (Texts.Parts.Backboard, "#d9c2cc"), new[] { "#ff2f6d", "#ff8fc0" }, LightPattern.Steady,
            new PieceSettings("20372:1, 20002:3, 20106:1", CraftLevel: 3, ShopPrice: 45, ShopStock: 1, PowerUse: 1)),
        Piece(20, "Moon", new(Texts.Moon.Name, Texts.Moon.Description), "wall", spotType: 4, cord: (Texts.Parts.Cable, "#1d1e20"), body: (Texts.Parts.Backboard, "#b7bfd6"), new[] { "#ffd45a", "#7ec8ff", "#ffffff" }, LightPattern.Steady,
            new PieceSettings("20372:1, 20002:4, 20106:1", CraftLevel: 3, ShopPrice: 45, ShopStock: 1, PowerUse: 1)),
        Piece(21, "Bolt", new(Texts.Bolt.Name, Texts.Bolt.Description), "wall", spotType: 4, cord: (Texts.Parts.Cable, "#1d1e20"), body: (Texts.Parts.Backboard, "#c9c6b4"), new[] { "#ffe52e", "#2bc8ff" }, LightPattern.Steady,
            new PieceSettings("20372:1, 20002:2, 20106:1", CraftLevel: 3, ShopPrice: 45, ShopStock: 1, PowerUse: 1)),
        Piece(22, "Cat", new(Texts.Cat.Name, Texts.Cat.Description), "wall", spotType: 4, cord: (Texts.Parts.Cable, "#1d1e20"), body: (Texts.Parts.Backboard, "#c6bdd6"), new[] { "#ff9a3d", "#ff5fb0", "#5ff0d8" }, LightPattern.Steady,
            new PieceSettings("20372:2, 20002:4, 20106:1", CraftLevel: 3, ShopPrice: 50, ShopStock: 1, PowerUse: 1)),
        Piece(23, "Ramen", new(Texts.Ramen.Name, Texts.Ramen.Description), "wall", spotType: 4, cord: (Texts.Parts.Cable, "#1d1e20"), body: (Texts.Parts.Backboard, "#cfc6b8"), new[] { "#ff3b2e", "#ffd34d", "#5fe8ff" }, LightPattern.Steady,
            new PieceSettings("20372:2, 20002:5, 20106:1", CraftLevel: 3, ShopPrice: 50, ShopStock: 1, PowerUse: 1)),
        Piece(24, "Arrow", new(Texts.Arrow.Name, Texts.Arrow.Description), "wall", spotType: 4, cord: (Texts.Parts.Rim, "#d8b46a"), body: (Texts.Parts.Face, "#a8322a"), new[] { "#ffc878" }, LightPattern.Chase,
            new PieceSettings("20372:2, 20002:3, 20360:2", CraftLevel: 4, ShopPrice: 60, ShopStock: 1, PowerUse: 2)),
        Piece(25, "Birch", new(Texts.Birch.Name, Texts.Birch.Description), "floor", spotType: 2, cord: (Texts.Parts.Bark, "#efe9e0"), body: (Texts.Parts.Pot, "#6b7a96"), new[] { "#ffc98a" }, LightPattern.Twinkle,
            new PieceSettings("20376:3, 20372:1, 20002:1", CraftLevel: 3, ShopPrice: 50, ShopStock: 1, PowerUse: 2)),
        Piece(26, "Jars", new(Texts.Jars.Name, Texts.Jars.Description), "floor+top", spotType: 1, cord: (Texts.Parts.Lids, "#b98b4a"), body: (Texts.Parts.Crate, "#9a6a40"), new[] { "#e8ff5a", "#ffd45a" }, LightPattern.Twinkle,
            new PieceSettings("20376:1, 20372:1, 20002:3", CraftLevel: 2, ShopPrice: 25, ShopStock: 1, PowerUse: 1)),
        Piece(27, "MoonLamp", new(Texts.MoonLamp.Name, Texts.MoonLamp.Description), "floor+top", spotType: 1, cord: null, body: (Texts.Parts.Stand, "#8a5c36"), new[] { "#ffe2b0" }, LightPattern.Steady,
            new PieceSettings("20376:1, 20210:1, 20103:2", CraftLevel: 3, ShopPrice: 45, ShopStock: 1, PowerUse: 1)),
        Piece(28, "Lava", new(Texts.Lava.Name, Texts.Lava.Description), "floor", spotType: 2, cord: null, body: (Texts.Parts.BaseAndCap, "#c4c8cc"), new[] { "#ff4a1c", "#ff2f9e" }, LightPattern.Steady,
            new PieceSettings("20210:1, 20002:3, 20004:2", CraftLevel: 4, ShopPrice: 65, ShopStock: 1, PowerUse: 2)),
        Piece(29, "Paper", new(Texts.Paper.Name, Texts.Paper.Description), "floor", spotType: 2, cord: null, body: (Texts.Parts.Frame, "#4a3020"), new[] { "#ffcf90" }, LightPattern.Steady,
            new PieceSettings("20376:3, 20001:4, 20372:1", CraftLevel: 3, ShopPrice: 45, ShopStock: 1, PowerUse: 2)),
        Piece(30, "StarLantern", new(Texts.StarLantern.Name, Texts.StarLantern.Description), "ceiling", spotType: 4, cord: (Texts.Parts.Cord, "#2a2523"), body: (Texts.Parts.Fittings, "#b08a48"), new[] { "#ffc46a", "#ff8a4a" }, LightPattern.Steady,
            new PieceSettings("20372:1, 20002:3, 20360:1", CraftLevel: 3, ShopPrice: 45, ShopStock: 1, PowerUse: 1)),
        Piece(31, "StarHook", new(Texts.StarHook.Name, Texts.StarHook.Description), "wall", spotType: 4, cord: (Texts.Parts.Cord, "#2a2523"), body: (Texts.Parts.Fittings, "#b08a48"), new[] { "#ffc46a", "#ff8a4a" }, LightPattern.Steady,
            new PieceSettings("20372:1, 20002:3, 20360:1, 20361:1", CraftLevel: 3, ShopPrice: 50, ShopStock: 1, PowerUse: 1)),
    };

    /// <summary>
    /// The pieces switched off. Nothing of theirs goes into the game, and a save that still holds one turns it into an
    /// LED Light on load. Their ids stay taken, so no other piece may reuse them. To switch a piece
    /// back on, move it to <see cref="All"/> and take its assets out of any Exclude in MoodLighting.csproj.
    /// </summary>
    public static readonly IReadOnlyList<PieceKind> Off = Array.Empty<PieceKind>();

    /// <summary>The piece placed as this furniture, or null for any other. Asked for every piece of furniture, so it makes nothing.</summary>
    public static PieceKind? OfFurniture(int furniture)
    {
        for (var i = 0; i < All.Count; i++)
            if (All[i].Ids.Furniture == furniture) return All[i];

        return null;
    }

    /// <summary>The ids of the parts in a look. They are saved, so they never change.</summary>
    private const string CordId = "cord";
    private const string BodyId = "body";

    private static PieceKind Piece(int number, string part, PieceText text, string surface, int spotType, (Phrase Name, string Color)? cord, (Phrase Name, string Color)? body, string[] lights, LightPattern pattern, PieceSettings defaults)
    {
        var parts = new List<(ColorPart Part, Rgb Color)>();

        if (cord is { } c) parts.Add((new ColorPart(CordId, c.Name), Hex(c.Color)));

        if (body is { } b) parts.Add((new ColorPart(BodyId, b.Name), Hex(b.Color)));

        return new PieceKind
        {
            Title = text.Name,
            Description = text.Description,
            Part = part,
            // The game's ids are far below these, and no other mod here uses them.
            Ids = new RowIds(996000 + number, 996000 + number, 99600 + number, 100996000 + number, 100996000 + number),
            Surface = surface,
            SpotType = spotType,
            Colors = parts.Select(found => found.Part).ToList(),
            Look = new LightLook(parts.Select(found => new KeyValuePair<string, Rgb>(found.Part.Id, found.Color)), lights.Select(Hex), pattern),
            Defaults = defaults,
        };
    }

    private static Rgb Hex(string text) => Rgb.Parse(text) ?? throw new ArgumentException($"{text} is not a color", nameof(text));

    /// <summary>The key the game files a recipe under: its materials, sorted.</summary>
    public static string MaterialKey(IEnumerable<int> materials) => string.Join(",", materials.OrderBy(id => id));

    /// <param name="materials">The recipe's materials, each id once per piece.</param>
    /// <param name="settings">The numbers, level and price to write.</param>
    /// <param name="givenBack">What taking it down gives back; when left out, the settings' Return percent share of the materials.</param>
    /// <param name="colorsButton">The Toolkit's Colors button, or null when it is not in the game's tables.</param>
    public static PiecePlan Plan(PieceKind kind, IReadOnlyList<int> materials, PieceSettings settings, IReadOnlyList<int>? givenBack = null, int? colorsButton = null)
    {
        var ids = kind.Ids;
        var package = kind.Key("Package");
        var name = kind.Key("Name");
        var des = kind.Key("Des");
        var unpack = kind.Key("Unpack");
        var unpacking = kind.Key("Unpacking");

        var lines = kind.Lines;

        string Zh(string key) => lines.First(line => line.Key == key).Zh;

        var rows = new List<RowPlan>
        {
            new RowPlan(Table.Recipe, ids.Recipe, PieceKind.Stock.Recipe, new[]
            {
                new RowField("ID", ids.Recipe),
                new RowField("ShopName", package),
                new RowField("ShopName_Local", Zh(package)),
                new RowField("ProductID", new[] { ids.Item }),
                new RowField("MaterialList", materials.ToArray()),
                new RowField("perfect_item_id", materials.ToArray()),
                // The Production level that shows it at the workbench and lets it be crafted.
                new RowField("show_level", settings.CraftLevel),
                new RowField("craft_level", settings.CraftLevel),
            }),
            new RowPlan(Table.Item, ids.Item, PieceKind.Stock.Item, new[]
            {
                new RowField("ID", ids.Item),
                new RowField("ItemName", package),
                new RowField("ItemName_Local", Zh(package)),
                new RowField("TargetFurnitureID", ids.Furniture),
                new RowField("UseAction", ids.Action),
                new RowField("WebIcon", kind.WebIcon),
            }),
            new RowPlan(Table.Action, ids.Action, PieceKind.Stock.Action, new[]
            {
                new RowField("ID", ids.Action),
                new RowField("Name", unpack),
                new RowField("Name_Local", Zh(unpack)),
                new RowField("NameDoing", unpacking),
                new RowField("NameDoing_Local", Zh(unpacking)),
                new RowField("EffectConfigID", ids.Effect),
                new RowField("WebIcon", kind.WebIcon),
            }),
            new RowPlan(Table.Effect, ids.Effect, PieceKind.Stock.Effect, new[]
            {
                new RowField("ID", ids.Effect),
            }),
        };

        var furniture = new List<RowField>
        {
            new RowField("ID", ids.Furniture),
            new RowField("Name", name),
            new RowField("Name_Local", Zh(name)),
            new RowField("Des", des),
            new RowField("Des_Local", Zh(des)),
            new RowField("ResName", kind.ResName),
            new RowField("BagResName", kind.BoxPrefab),
            new RowField("ICON", kind.WebIcon),
            new RowField("SlotType", kind.SpotType),
            new RowField("FurniturePrice", settings.ShopPrice),
            // What taking it down gives back. The copied row would give the LED Light's parts.
            new RowField("RemoveGet", (givenBack ?? MaterialList.GivenBack(materials, settings.ReturnPercent)).ToArray()),
            new RowField("FurnitureFunc", colorsButton is { } button ? SwitchButtons.Append(button).ToArray() : SwitchButtons.ToArray()),
            new RowField("ActionPos", ""),
            new RowField("InstallTime", 200),
            new RowField("IsElectrical", true),
            new RowField("ElectricalType", 1),
            new RowField("PowerCost", settings.PowerUse),
            new RowField("HeatOutput", 0),
            new RowField("InCodex", true),
        };

        // Last, so the rows it points at are there before it is.
        rows.Add(new RowPlan(Table.Furniture, ids.Furniture, PieceKind.Stock.Furniture, furniture));

        return new PiecePlan(rows, lines);
    }

    /// <summary>
    /// Why the plan cannot be written, or nothing if it can. Writing is all or nothing: a piece missing its recipe
    /// is worse than no piece, and a row of the game's at one of our ids must never be replaced.
    /// </summary>
    /// <param name="recipeUsing">The id of another recipe made of these materials in any order, or null.</param>
    public static List<string> Problems(PiecePlan plan, Func<Table, int, Slot> slotAt, Func<IReadOnlyList<int>, int?> recipeUsing)
    {
        var problems = new List<string>();

        foreach (var row in plan.Rows)
        {
            if (slotAt(row.Table, row.CopyFrom) == Slot.Empty) problems.Add($"{row.Table} {row.CopyFrom}, the row to copy, is missing");

            if (slotAt(row.Table, row.Id) == Slot.Stock) problems.Add($"{row.Table} {row.Id} is already used by the game");

            if (row.Fields.FirstOrDefault(field => field.Name == "MaterialList")?.Value is int[] materials && recipeUsing(materials) is int other)
                problems.Add($"Recipe {other} already uses the same materials, so only one of the two could be crafted");
        }

        return problems;
    }
}
