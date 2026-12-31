using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.HotUpdate;
using ExiledToolkit.Game;
using MoodLighting.Core;

namespace MoodLighting.Adapters;

/// <summary>
/// The Mod Manager's question about the lights' Cost lists. The Mod Manager finds this class by its name, so neither mod
/// needs the other. Each answer comes from the settings as they stand and the game's item table. Before the game's
/// tables are loaded, every item counts as known.
/// </summary>
public static class ModManagerAnswers
{
    /// <summary>Each light's settings as the config holds them now, in the order of <see cref="PieceRows.All"/>.</summary>
    internal static Func<IReadOnlyList<PieceSettings>>? Settings { get; set; }

    public static string Problem(string section, string key)
    {
        var settings = Settings?.Invoke() ?? PieceRows.All.Select(kind => kind.Defaults).ToList();

        return PieceChoices.Problem(PieceChoices.Of(settings, GameItems.IsItem()), section, key, GameLanguage.IsChinese());
    }
}

internal static class GameItems
{
    /// <summary>Tells whether the game has an item. Before its tables are loaded, every item counts as known.</summary>
    public static Func<int, bool> IsItem() => GameSingleton.Existing<ConfigManager>()?._Config_Item_Dict is { Count: > 0 } items ? items.ContainsKey : _ => true;
}
