using MoodLighting.Core;

namespace MoodLighting.Tests;

internal static class Pieces
{
    /// <summary>The piece most tests use: a floor lamp, whose default is 5 of 20001 and 4 of 20005.</summary>
    public static readonly PieceKind Paper = Named("Paper");

    public static PieceKind Named(string part) => PieceRows.All.Single(kind => kind.Part == part);
}
