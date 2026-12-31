using System;
using System.Collections.Generic;
using System.Linq;
using HomeDecor.Core;

namespace MoodLighting.Core;

/// <summary>The lights as Home Decor takes them: where each one goes, what it costs, its power use and its buttons.</summary>
public static class Guests
{
    /// <param name="settings">Each light's settings, in the order of <paramref name="choices"/>.</param>
    /// <param name="buttons">The buttons each light gets after Turn On and Turn Off.</param>
    public static IReadOnlyList<GuestPiece> Of(IReadOnlyList<PieceChoice> choices, IReadOnlyList<PieceSettings> settings, int[] buttons) =>
        choices.Select((choice, i) => Guest(choice, settings[i].PowerUse, buttons)).ToList();

    private static GuestPiece Guest(PieceChoice choice, int power, int[] buttons)
    {
        var kind = choice.Kind;

        return new GuestPiece(kind.Ids.Furniture, "MoodLighting_" + kind.Part, kind.ResName, kind.WebIcon, kind.Title, null, DecorTab.Lights, SpotOf(kind.Surface), MaterialList.Pairs(choice.Cost))
        {
            Description = kind.Description,
            Buttons = buttons,
            PowerUse = power,
        };
    }

    private static DecorSpot SpotOf(string surface) => surface switch
    {
        "wall" => DecorSpot.Wall,
        "ceiling" => DecorSpot.Ceiling,
        "floor" => DecorSpot.Floor,
        "floor+top" => DecorSpot.Top,
        _ => throw new ArgumentException($"no spot for {surface}", nameof(surface)),
    };
}
