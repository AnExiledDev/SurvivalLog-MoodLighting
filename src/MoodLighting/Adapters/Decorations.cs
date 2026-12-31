using System;
using System.Collections.Generic;
using ExiledToolkit.Lights;
using HomeDecor.Core;
using MoodLighting.Core;
using PieceChoices = MoodLighting.Core.PieceChoices;
using PieceSettings = MoodLighting.Core.PieceSettings;

namespace MoodLighting.Adapters;

/// <summary>
/// Puts the lights on Home Decor's Decorate screen, under its Lights tab. Home Decor writes their furniture rows, takes the
/// scraps, places them and takes them back. The models, icons, colors and saves stay this mod's.
/// </summary>
internal static class Decorations
{
    private const string Mod = "Mood Lighting";

    /// <summary>Gives Home Decor every light with these settings, in place of the ones it had. Main thread only.</summary>
    /// <param name="hasColors">Whether the game has the Colors button. A row naming a button the game lacks breaks its whole menu.</param>
    public static void Put(IReadOnlyList<PieceSettings> settings, bool hasColors, Action<string> log)
    {
        var buttons = hasColors ? new[] { FurnitureColors.ButtonId } : Array.Empty<int>();
        var choices = PieceChoices.Of(settings, GameItems.IsItem());

        foreach (var choice in choices)
            if (choice.Problem != null) log($"{choice.Kind.Name}: {choice.Problem.Log}, so it takes its default cost");

        GuestPieces.Put(Mod, Guests.Of(choices, settings, buttons));
    }
}
