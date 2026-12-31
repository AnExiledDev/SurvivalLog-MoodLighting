using System;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using ExiledToolkit.Lights;
using HarmonyLib;
using MoodLighting.Adapters;
using MoodLighting.Core;

namespace MoodLighting;

[BepInPlugin(Guid, "Mood Lighting", Version)]
[BepInDependency(ToolkitGuid, ToolkitVersion)]
[BepInDependency(HomeDecorGuid, HomeDecorVersion)]
public sealed class Plugin : BasePlugin
{
    internal const string Guid = "com.dev.survivallog.moodlighting";
    private const string Version = "0.2.0";

    /// <summary>Exiled's Toolkit: the Colors window, live settings and safe reads of the game.</summary>
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const string ToolkitVersion = ">=0.55.0";

    /// <summary>Home Decor: its Decorate screen is where the lights are placed.</summary>
    private const string HomeDecorGuid = "com.dev.survivallog.homedecor";
    private const string HomeDecorVersion = ">=0.5.1";

    public override void Load()
    {
        _uninstallPrep = Config.Bind("Uninstall", "UninstallPrep", false,
            "Turn this on before you remove Mood Lighting, then load your save. Every package from this mod becomes Electronic Components, in your bags, in storage, on the floor and anywhere else in the save. Lights you have placed or packed up are always saved as LED Lights, so they are already safe. Then save the game, quit, and remove MoodLighting.dll. LogOutput.log lists what was changed. Turning this off again does not change the packages back.\n" +
            "移除氛围灯饰模组之前请先打开此项，然后读取存档。背包、储物、地上以及存档里其他地方的本模组包裹都会变成电器元件。已摆放和已打包的灯饰本来就按 LED照明灯保存，不受影响。然后存档、退出游戏，再删除 MoodLighting.dll。改了哪些东西写在 LogOutput.log 里。再关掉此项，包裹也不会变回来。");

        BindRoomLight();

        foreach (var kind in PieceRows.All) BindSettings(kind);

        FurnitureColors.Register(new FurnitureColorSet(Guid, id => PieceRows.OfFurniture(id) is { } kind ? ColorKinds[kind] : null, PieceRigs.LookOf, PieceRigs.SetLook));

        // The Mod Manager asks right after it writes a value, before the live watch has copied it over, so read the
        // config itself.
        ModManagerAnswers.Settings = () => PieceRows.All.Select(kind => _reads[kind]()).ToList();
        LiveSettings.Watch(_uninstallPrep, isOn =>
        {
            UninstallPrep.Set(isOn);
            if (isOn) Log.LogInfo("Uninstall prep is on: load a save to turn the mod's packages into Electronic Components");
        });

        // Floor Plan reads Home Decor's list once, right after every mod has loaded, so the lights go on it now.
        // A clash with another mod's piece throws here. The hooks below still have to load, or placed lights lose their colors
        // at the next save.
        try
        {
            Decorations.Put(CurrentSettings.Current, hasColors: false, message => Log.LogWarning(message));
        }
        catch (Exception ex)
        {
            Log.LogError($"the lights could not go on Home Decor's Decorate screen: {ex}");
        }

        var tables = new PieceTables(message => Log.LogInfo(message));
        var hooks = new PatchKit(new Harmony(Guid), Warn);

        SavePatches.Apply(hooks);
        TableWakes.Apply(hooks);
        UninstallPrep.Apply(hooks);
        OffPieces.Apply(hooks);
        PieceModel.Apply(hooks, message => Log.LogInfo(message));
        PieceRigs.Apply(hooks, message => Log.LogError(message));

        PieceTicker.Log = message => Log.LogError(message);
        UninstallPrep.Log = message => Log.LogInfo(message);
        OffPieces.Log = message => Log.LogInfo(message);

        var iconPlaced = false;

        PieceTicker.Check = now =>
        {
            // The icons' folder is only known once the game runs.
            if (!iconPlaced)
            {
                iconPlaced = true;
                PieceIcon.Place();
            }

            PieceIcon.Report(message => Log.LogInfo(message));
            PieceRigs.Animate();
            tables.Tick(now);
            UninstallPrep.Tick();
        };
        AddComponent<PieceTicker>();
        Log.LogInfo($"Mood Lighting {Version} loaded");
    }

    /// <summary>A hook that could not be placed is an error, so the Mod Manager can show the mod may need an update.</summary>
    private void Warn(string message)
    {
        if (HookFailure.Is(message)) Log.LogError(message);
        else Log.LogWarning(message);
    }

    /// <summary>One section of settings per piece. Every one applies live: Home Decor gets the lights again when one changes.</summary>
    private void BindSettings(PieceKind kind)
    {
        var section = kind.Section;
        var name = kind.Name;
        var chinese = kind.Title.Zh;
        var defaults = kind.Defaults;
        object[] listTags = { "ModManager.Control=ItemCounts", $"ModManager.MaxKinds={MaterialList.MostKinds}", $"ModManager.MaxCount={MaterialList.MostOfOne}" };

        var power = Config.Bind(section, "PowerCost", defaults.PowerUse, new ConfigDescription(
            $"Power use of the {name} while turned on. The LED Light uses 2.\n" +
            $"{chinese}开启时的耗电量。LED照明灯耗电 2。",
            new AcceptableValueRange<int>(1, 50)));
        var cost = Config.Bind(section, PieceChoices.CostKey, defaults.Cost, new ConfigDescription(
            $"What it costs to put up the {name} from the Decorate screen, written as item id:count pairs split by commas. Up to {MaterialList.MostKinds} different items, up to {MaterialList.MostOfOne} of each. If the list cannot be read or names an item that does not exist, the light goes back to its default cost, and LogOutput.log says why.\n" +
            $"在装饰界面摆放{chinese}要花什么，写成「物品id:数量」，用逗号隔开。最多 {MaterialList.MostKinds} 种物品，每种最多 {MaterialList.MostOfOne} 个。清单无法读取或里面有不存在的物品时，会改用默认花费，原因写在 LogOutput.log 里。",
            null, listTags));

        PieceSettings Read() => new(cost.Value, power.Value);

        _reads[kind] = Read;

        var watched = new ConfigEntryBase[] { power, cost };

        LiveSettings.Watch(() =>
        {
            CurrentSettings.Set(kind, Read());
            TableWakes.Wake();
        }, watched);
    }

    /// <summary>The light the pieces throw on the room, for all of them at once.</summary>
    private void BindRoomLight()
    {
        var isOn = Config.Bind("Lights", "LightTheRoom", true,
            "Whether this mod's lights light up the room around them. Turned off, the bulbs still glow, but the walls and floor stay dark. Turn it off if a home with many lights runs slowly. The Colors window has the same switch for one light at a time.\n" +
            "本模组的灯饰是否照亮周围的房间。关掉后灯泡仍会发光，但墙和地板不会被照亮。灯很多、游戏变卡时可以关掉。「颜色」窗口里也有同样的开关，只管那一盏灯。");
        var strength = Config.Bind("Lights", "RoomLightStrength", 100, new ConfigDescription(
            "How strongly this mod's lights light up the room, as a percent. The glow of the bulbs stays the same.\n" +
            "本模组的灯饰照亮房间的强度，按百分比计。灯泡本身的亮度不变。",
            new AcceptableValueRange<int>(10, 300)));
        var range = Config.Bind("Lights", "RoomLightRange", 7f, new ConfigDescription(
            "How far the light of each piece reaches, in meters. A shorter reach is easier on the game when many lights are on.\n" +
            "每件灯饰能照多远，单位是米。开很多灯时，照得近一些游戏更流畅。",
            new AcceptableValueRange<float>(1f, 20f)));

        LiveSettings.Watch(() => PieceRigs.SetRoom(new RoomLight(isOn.Value, strength.Value, range.Value)), isOn, strength, range);
    }

    private static readonly System.Collections.Generic.Dictionary<PieceKind, FurnitureColorKind> ColorKinds =
        PieceRows.All.ToDictionary(kind => kind, kind => new FurnitureColorKind(kind.Title, kind.Colors, kind.Look));

    private ConfigEntry<bool>? _uninstallPrep;
    private readonly System.Collections.Generic.Dictionary<PieceKind, System.Func<PieceSettings>> _reads = new();
}
