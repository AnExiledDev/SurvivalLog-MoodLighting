using System;
using System.Collections.Generic;
using System.Linq;

namespace MoodLighting.Core;

/// <summary>What one light costs, from its settings, and why the player's list could not be used.</summary>
public sealed record PieceChoice(PieceKind Kind, int[] Cost, MaterialProblem? Problem);

/// <summary>
/// Settles what every light costs, in the order of <see cref="PieceRows.All"/>, for the decoration screen and for the
/// Mod Manager's questions alike, so both say the same.
/// </summary>
public static class PieceChoices
{
    /// <summary>The setting. Its name is new in 0.2.0: <c>Materials</c>, the old one, still holds a workbench recipe in old config files.</summary>
    public const string CostKey = "Cost";

    /// <param name="settings">Each light's settings, in the order of <see cref="PieceRows.All"/>.</param>
    public static IReadOnlyList<PieceChoice> Of(IReadOnlyList<PieceSettings> settings, Func<int, bool> isItem) => PieceRows.All.Select((kind, i) =>
    {
        var (cost, problem) = MaterialList.Choose(settings[i].Cost, kind, isItem);

        return new PieceChoice(kind, cost, problem);
    }).ToList();

    /// <summary>Why the light cannot use the list in this setting, in the player's language, or "" when it can.</summary>
    public static string Problem(IReadOnlyList<PieceChoice> choices, string section, string key, bool isChinese) =>
        key == CostKey ? choices.FirstOrDefault(choice => choice.Kind.Section == section)?.Problem?.Reason.Pick(isChinese) ?? "" : "";
}
