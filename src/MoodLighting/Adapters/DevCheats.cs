using System.ComponentModel;
using System.Linq;
using GameCore.HotUpdate;
using MoodLighting.Core;
using ExiledToolkit.Game;

namespace MoodLighting.Adapters;

/// <summary>
/// Test buttons for Cheat Menu's Mod tests tab. Cheat Menu finds this class by its name, so neither mod needs the other.
/// Each method is one button: its DisplayName is the label and its Description the help, as "English\nChinese". What
/// it returns is shown in Cheat Menu's log.
/// </summary>
public static class DevCheats
{
    private const string NotInGame = "load a save first";

    [DisplayName("Show pieces\n查看灯饰")]
    [Description("Shows each light this mod adds as the game has it now: its power use and what it costs in scraps.\n显示本模组每件灯饰在游戏里的当前数值：耗电，以及需要多少废料。")]
    public static string ShowPieces()
    {
        var furniture = GameSingleton.Existing<ConfigManager>()?._Config_Furniture_Dict;

        if (furniture == null || furniture.Count == 0) return NotInGame;

        var lines = PieceChoices.Of(CurrentSettings.Current, GameItems.IsItem()).Select(choice =>
        {
            var id = choice.Kind.Ids.Furniture;

            return furniture.ContainsKey(id)
                ? $"{choice.Kind.Name}: furniture {id}, power {furniture[id].PowerCost}, cost {MaterialList.Pairs(choice.Cost)}"
                : $"{choice.Kind.Name}: not in the game's tables yet (furniture {id})";
        });

        return string.Join("\n", lines);
    }
}
