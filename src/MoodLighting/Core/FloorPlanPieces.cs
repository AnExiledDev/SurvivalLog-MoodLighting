using System.Collections.Generic;
using System.Linq;

namespace MoodLighting.Core;

/// <summary>
/// The pieces Floor Plan lets the player put anywhere, by furniture id. Floor Plan finds this class by its name and
/// reads it once after every mod has loaded, so neither mod needs the other. Without Floor Plan nothing reads it.
/// </summary>
public static class FloorPlanPieces
{
    public static IEnumerable<KeyValuePair<int, string>> Pieces() => PieceRows.All.Select(kind => new KeyValuePair<int, string>(kind.Ids.Furniture, kind.Surface));
}
