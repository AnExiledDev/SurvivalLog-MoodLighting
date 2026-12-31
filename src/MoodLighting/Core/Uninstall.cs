using System.Collections.Generic;
using System.Linq;

namespace MoodLighting.Core;

/// <summary>
/// What Uninstall prep turns the pieces' ids into, so a save made with it on loads cleanly without the mod. A game
/// without the mod drops an item it does not know when it loads, so each package becomes Electronic Components, which
/// take the same space in a bag. A shop stops selling the pieces, and the pre-disaster purchase record counts each one
/// bought as an LED Light. Placed and packed pieces need nothing here: every save already writes them as LED Lights.
/// </summary>
public static class Uninstall
{
    /// <summary>The game item one of our packages becomes, or null for any other item.</summary>
    public static int? StockItem(int itemId, IReadOnlyList<PieceKind> kinds)
    {
        for (var i = 0; i < kinds.Count; i++)
            if (kinds[i].Ids.Item == itemId) return PieceKind.UninstallItem;

        return null;
    }

    /// <summary>The game furniture one of our furniture ids becomes, or null for any other furniture.</summary>
    public static int? StockFurniture(int furnitureId, IReadOnlyList<PieceKind> kinds)
    {
        for (var i = 0; i < kinds.Count; i++)
            if (kinds[i].Ids.Furniture == furnitureId) return PieceKind.Stock.Furniture;

        return null;
    }

    /// <summary>Every recipe the pieces add.</summary>
    public static IEnumerable<int> RecipesOf(IReadOnlyList<PieceKind> kinds) => kinds.Select(kind => kind.Ids.Recipe);

    /// <summary>
    /// The moves that turn the pieces in a purchase record into stock ones: take <c>Count</c> off
    /// <c>From</c> and add it to <c>To</c>. Records of anything else stay as they are.
    /// </summary>
    public static List<(int From, int To, int Count)> LedgerMoves(IEnumerable<KeyValuePair<int, int>> records, IReadOnlyList<PieceKind> kinds)
    {
        var moves = new List<(int From, int To, int Count)>();

        foreach (var record in records)
            if (record.Value > 0 && StockFurniture(record.Key, kinds) is int stock) moves.Add((record.Key, stock, record.Value));

        return moves;
    }
}
