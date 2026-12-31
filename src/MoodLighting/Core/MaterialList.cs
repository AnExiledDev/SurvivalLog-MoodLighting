using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using ExiledToolkit.Kit;

namespace MoodLighting.Core;

/// <summary>Why a list from the settings cannot be used: a line for the log, and the reason to show the player.</summary>
public sealed record MaterialProblem(string Log, FilledPhrase Reason);

/// <summary>
/// What a light costs as the player writes it in the settings, id:count pairs ("20002:3, 20004:1"), and as a list with
/// each id once per scrap.
/// </summary>
public static class MaterialList
{
    /// <summary>The most different items one light can cost.</summary>
    public const int MostKinds = 7;

    public const int MostOfOne = 99;

    /// <summary>The materials in <paramref name="text"/>, or why it cannot be read.</summary>
    public static bool TryParse(string? text, out int[] materials, [NotNullWhen(false)] out FilledPhrase? problem)
    {
        materials = Array.Empty<int>();
        problem = null;

        var pairs = (text ?? "").Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(pair => pair.Trim()).Where(pair => pair.Length > 0).ToList();

        if (pairs.Count == 0)
        {
            problem = Texts.ListProblems.Empty.With();

            return false;
        }

        var counts = new Dictionary<int, int>();
        var order = new List<int>();

        foreach (var pair in pairs)
        {
            var parts = pair.Split(':');

            if (parts.Length != 2 || !int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) || !int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var count))
            {
                problem = Texts.ListProblems.NotAPair.With(pair);

                return false;
            }

            if (id <= 0 || count < 1 || count > MostOfOne)
            {
                problem = Texts.ListProblems.OutOfRange.With(pair, MostOfOne);

                return false;
            }

            if (!counts.ContainsKey(id)) order.Add(id);

            counts[id] = counts.TryGetValue(id, out var had) ? had + count : count;

            if (counts[id] > MostOfOne)
            {
                problem = Texts.ListProblems.TooManyOfOne.With(id, counts[id], MostOfOne);

                return false;
            }
        }

        if (order.Count > MostKinds)
        {
            problem = Texts.ListProblems.TooManyKinds.With(order.Count, MostKinds);

            return false;
        }

        materials = order.SelectMany(id => Enumerable.Repeat(id, counts[id])).ToArray();

        return true;
    }

    /// <summary>
    /// The scraps to use: the player's, or the default when theirs cannot be used, with why. Theirs cannot be used when
    /// the text cannot be read or names an item the game does not have.
    /// </summary>
    public static (int[] Materials, MaterialProblem? Problem) Choose(string? text, PieceKind kind, Func<int, bool> isItem)
    {
        var standard = Standard(kind.Defaults.Cost);

        MaterialProblem Problem(string log, FilledPhrase reason) => new($"the cost '{text}' cannot be used: {log}", reason);

        if (string.IsNullOrWhiteSpace(text)) return (standard, Problem("it lists nothing", Texts.CostNotes.Empty.With()));

        if (!TryParse(text, out var materials, out var problem)) return (standard, Problem(problem.En, Texts.CostNotes.Unreadable.With(problem)));

        if (materials.Distinct().FirstOrDefault(id => !isItem(id)) is var missing and > 0) return (standard, Problem($"the game has no item {missing}", Texts.CostNotes.NoSuchItem.With(missing)));

        return (materials, null);
    }

    /// <summary>A list the way Home Decor reads it, "20002:3, 20004:1", in the order the ids first appear.</summary>
    public static string Pairs(IEnumerable<int> pieces) => string.Join(", ", pieces.GroupBy(id => id).Select(group => group.Key.ToString(CultureInfo.InvariantCulture) + ":" + group.Count().ToString(CultureInfo.InvariantCulture)));

    /// <summary>A piece's default cost, which the mod itself writes, so one that does not parse is the mod's own mistake.</summary>
    public static int[] Standard(string text) => TryParse(text, out var materials, out var problem) ? materials : throw new ArgumentException($"the default cost '{text}' does not parse: {problem}", nameof(text));
}
