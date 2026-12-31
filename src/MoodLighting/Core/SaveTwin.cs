using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Lights;

namespace MoodLighting.Core;

/// <summary>
/// A piece is saved as the game's LED Light, so a save still loads after the mod is removed (the game cannot create a
/// furniture whose id it does not know). The furniture's save has a name field the game only uses for the player, so
/// the piece writes a marker there: which piece it is, which ids it swapped, and its colors. On load with the mod
/// present all of it turns back. Without the mod the marker is ignored and the player has an LED Light.
/// </summary>
public static class SaveTwin
{
    /// <summary>What every piece's marker starts with.</summary>
    public const string MarkerStart = "MoodLighting.Piece";

    private const char Placed = 'a';
    private const char Packed = 'b';

    /// <summary>Between the swapped ids and the colors.</summary>
    private const char BeforeLook = '|';

    /// <summary>The fields of one furniture save the swap reads and writes.</summary>
    public struct Fields
    {
        public int AgentConfigId;
        public bool IsBagFurniture;
        public int BagFurnitureConfigId;

        /// <summary>The dye numbers, which hold a piece's look while the game runs (see <see cref="LookBook"/>).</summary>
        public int LookId;
        public int BagLookId;

        public string? Name;
    }

    /// <summary>Swaps a piece's ids for the LED Light's and marks them. False when there was nothing of ours to swap.</summary>
    public static bool ToStock(ref Fields save, IReadOnlyList<PieceKind> kinds, LookBook looks)
    {
        if (!string.IsNullOrEmpty(save.Name)) return false;

        foreach (var kind in kinds)
        {
            var swapped = "";
            var look = 0;

            if (save.AgentConfigId == kind.Ids.Furniture)
            {
                save.AgentConfigId = PieceKind.Stock.Furniture;
                swapped += Placed;
                look = save.LookId;
                save.LookId = 0;
            }

            if (save.IsBagFurniture && save.BagFurnitureConfigId == kind.Ids.Furniture)
            {
                save.BagFurnitureConfigId = PieceKind.Stock.Furniture;
                swapped += Packed;
                look = save.BagLookId;
                save.BagLookId = 0;
            }

            if (swapped.Length == 0) continue;

            save.Name = kind.SaveMarker + swapped + (looks.Of(look) is { } colors ? BeforeLook + colors.Text : "");

            return true;
        }

        return false;
    }

    /// <summary>Turns marked stock ids back into the piece's and clears the marker. False when the save is not a marked piece.</summary>
    public static bool FromStock(ref Fields save, IReadOnlyList<PieceKind> kinds, LookBook looks)
    {
        if (save.Name == null) return false;

        foreach (var kind in kinds)
        {
            if (!save.Name.StartsWith(kind.SaveMarker, StringComparison.Ordinal)) continue;

            var marks = save.Name.Substring(kind.SaveMarker.Length).Split(BeforeLook, 2);
            var look = marks.Length > 1 && LightLook.Parse(marks[1]) is { } colors ? looks.Keep(colors.On(kind.Look)) : 0;

            if (marks[0].Contains(Placed) && save.AgentConfigId == PieceKind.Stock.Furniture)
            {
                save.AgentConfigId = kind.Ids.Furniture;
                save.LookId = look;
            }

            if (marks[0].Contains(Packed) && save.IsBagFurniture && save.BagFurnitureConfigId == PieceKind.Stock.Furniture)
            {
                save.BagFurnitureConfigId = kind.Ids.Furniture;
                save.BagLookId = look;
            }

            save.Name = null;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Leaves a switched-off piece as the stock piece it was saved as: its marker goes, and any id of its still in the
    /// save becomes the stock one. Other pieces are left alone. False when the save holds none of these pieces.
    /// </summary>
    public static bool Retire(ref Fields save, IReadOnlyList<PieceKind> off)
    {
        var changed = false;

        foreach (var kind in off)
        {
            if (save.AgentConfigId == kind.Ids.Furniture)
            {
                save.AgentConfigId = PieceKind.Stock.Furniture;
                changed = true;
            }

            if (save.IsBagFurniture && save.BagFurnitureConfigId == kind.Ids.Furniture)
            {
                save.BagFurnitureConfigId = PieceKind.Stock.Furniture;
                changed = true;
            }

            if (save.Name != null && save.Name.StartsWith(kind.SaveMarker, StringComparison.Ordinal))
            {
                save.Name = null;
                changed = true;
            }
        }

        return changed;
    }

    /// <summary>
    /// The pieces a save may turn back into: all but <paramref name="skipped"/>, the ones whose rows could not be added.
    /// Those stay the stock pieces they were saved as, because the game cannot create a furniture it has no row for.
    /// </summary>
    public static IReadOnlyList<PieceKind> Loadable(IReadOnlyList<PieceKind> kinds, IReadOnlyCollection<PieceKind> skipped) =>
        skipped.Count == 0 ? kinds : kinds.Where(kind => !skipped.Contains(kind)).ToList();
}
