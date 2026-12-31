using MoodLighting.Core;

namespace MoodLighting.Tests;

internal static class Pieces
{
    /// <summary>The piece most tests use: a floor lamp, whose default is 3 of 20376, 4 of 20001 and 1 of 20372.</summary>
    public static readonly PieceKind Paper = Named("Paper");

    public static PieceKind Named(string part) => PieceRows.All.Single(kind => kind.Part == part);
}
