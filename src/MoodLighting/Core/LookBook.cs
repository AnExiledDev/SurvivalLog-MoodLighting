using System.Collections.Generic;
using ExiledToolkit.Lights;

namespace MoodLighting.Core;

/// <summary>
/// Gives each look the player picks a number. A piece carries the number in the game's dye field, which the game already
/// hands on when furniture is packed, put down again or taken on a trip. The game's dyes are 1 to 8, so these start far
/// above. The numbers only last until the game closes; a save holds the look itself.
/// </summary>
public sealed class LookBook
{
    public const int First = 100000;

    private readonly List<LightLook> _looks = new();
    private readonly Dictionary<string, int> _ids = new();

    /// <summary>The number of this look. The same look gets the same number.</summary>
    public int Keep(LightLook look)
    {
        if (_ids.TryGetValue(look.Text, out var known)) return known;

        var id = First + _looks.Count;

        _looks.Add(look);
        _ids[look.Text] = id;

        return id;
    }

    /// <summary>The look with this number, or null for a piece that has its default colors.</summary>
    public LightLook? Of(int id) => id >= First && id - First < _looks.Count ? _looks[id - First] : null;
}
