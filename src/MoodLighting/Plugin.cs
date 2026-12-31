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
public sealed class Plugin : BasePlugin
{
    internal const string Guid = "com.dev.survivallog.moodlighting";
    private const string Version = "0.1.0";

    /// <summary>Exiled's Toolkit: the Colors window, live settings and safe reads of the game.</summary>
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const string ToolkitVersion = ">=0.55.0";

    public override void Load()
    {
        _uninstallPrep = Config.Bind("Uninstall", "UninstallPrep", false,
            "Turn this on before you remove Mood Lighting, then load your save. Every package from this mod becomes Electronic Components, in your bags, in storage, on the floor and anywhere else in the save. The shops also stop selling this mod's lights. Lights you have placed or packed up are always saved as LED Lights, so they are already safe. Then save the game, quit, and remove MoodLighting.dll. LogOutput.log lists what was changed. Turning this off again does not change the packages back.\n" +
            "移除氛围灯饰模组之前请先打开此项，然后读取存档。背包、储物、地上以及存档里其他地方的本模组包裹都会变成电器元件。商店也不再出售本模组的灯饰。已摆放和已打包的灯饰本来就按 LED照明灯保存，不受影响。然后存档、退出游戏，再删除 MoodLighting.dll。改了哪些东西写在 LogOutput.log 里。再关掉此项，包裹也不会变回来。");

        _returnPercent = Config.Bind("Dismantle", "ReturnPercent", MaterialList.DefaultReturnPercent, new ConfigDescription(
            "How much of its materials a piece gives back when you take it down, as a percent of its recipe. 50 is about half, like other furniture in the game. 0 gives nothing back and 100 gives back everything. The total is rounded down, but it is always at least one item unless this is 0. A piece whose Returns list is filled in gives back that list instead.\n" +
            "拆除本模组的灯饰时返还多少材料，按配方的百分比计。50 约为一半，和普通家具一样。0 什么都不返还，100 全部返还。总数向下取整，但只要不是 0，至少返还一件。填了 Returns 清单的灯饰按清单返还。",
            new AcceptableValueRange<int>(0, 100)));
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

        var tables = new PieceTables(message => Log.LogInfo(message));
        var hooks = new PatchKit(new Harmony(Guid), Warn);

        SavePatches.Apply(hooks);
        TableWakes.Apply(hooks);
        ShopStock.Apply(hooks);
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

    /// <summary>One section of settings per piece. Every one applies live: the piece's rows are rewritten when one changes.</summary>
    private void BindSettings(PieceKind kind)
    {
        var section = kind.Section;
        var name = kind.Name;
        var chinese = kind.Title.Zh;
        var defaults = kind.Defaults;
        var listTags = new[] { "ModManager.Control=ItemCounts", $"ModManager.MaxKinds={MaterialList.MostKinds}", $"ModManager.MaxCount={MaterialList.MostOfOne}" };

        var power = Config.Bind(section, "PowerCost", defaults.PowerUse, new ConfigDescription(
            $"Power use of the {name} while turned on. The LED Light uses 2.\n" +
            $"{chinese}开启时的耗电量。LED照明灯耗电 2。",
            new AcceptableValueRange<int>(1, 50)));
        var materials = Config.Bind(section, PieceChoices.MaterialsKey, defaults.Materials, new ConfigDescription(
            $"The materials to craft the {name} Package, written as item id:count pairs split by commas. Up to {MaterialList.MostKinds} different items, up to {MaterialList.MostOfOne} of each. A list the game cannot use (an unknown item, or the same materials as another recipe) falls back to the default, and LogOutput.log says why.\n" +
            $"制作{chinese}包裹所需的材料，写成「物品id:数量」，用逗号隔开。最多 {MaterialList.MostKinds} 种物品，每种最多 {MaterialList.MostOfOne} 个。游戏用不了的清单（物品不存在，或和别的配方材料相同）会改用默认值，原因写在 LogOutput.log 里。",
            null, listTags.Append($"ModManager.Makes={kind.Ids.Item}").ToArray<object>()));
        var returns = Config.Bind(section, PieceChoices.ReturnsKey, defaults.Returns, new ConfigDescription(
            $"What you get back when you take down the {name}, written like Materials. Left blank, it gives back the share of its materials set by ReturnPercent (under Dismantle). {MaterialList.NoItems} gives nothing back. A list gives back exactly what it names, and it can name any items. Up to {MaterialList.MostKinds} different items, up to {MaterialList.MostOfOne} of each. If the list cannot be read or names an item that does not exist, the piece gives back the ReturnPercent share instead, and LogOutput.log says why.\n" +
            $"拆除{chinese}时返还的物品，写法和 Materials 一样。留空时按 Dismantle 下的 ReturnPercent 返还一部分材料。写 {MaterialList.NoItems} 什么都不返还。写清单就照清单返还，可以是任何物品。最多 {MaterialList.MostKinds} 种物品，每种最多 {MaterialList.MostOfOne} 个。清单无法读取或里面有不存在的物品时，会改按 ReturnPercent 返还，原因写在 LogOutput.log 里。",
            null, listTags.Concat(new[] { "ModManager.AutoWhenBlank", $"ModManager.ReturnsOf={PieceChoices.MaterialsKey}" }).ToArray<object>()));
        var level = Config.Bind(section, "CraftLevel", defaults.CraftLevel, new ConfigDescription(
            $"The Production level you need to craft the {name}. The recipe shows at the workbench once you reach it.\n" +
            $"制作{chinese}需要的生产等级。达到后配方就会出现在工作台。",
            new AcceptableValueRange<int>(PieceRows.LowestCraftLevel, PieceRows.TopCraftLevel)));
        var price = Config.Bind(section, "ShopPrice", defaults.ShopPrice, new ConfigDescription(
            $"What the furniture shops ask for the {name} before the disaster. The Sofa costs 20 there.\n" +
            $"灾难前家具店卖{chinese}的价格。沙发在那里卖 20。",
            new AcceptableValueRange<int>(0, 9999)));
        var stock = Config.Bind(section, "ShopStock", defaults.ShopStock, new ConfigDescription(
            $"How many of the {name} each furniture shop has for sale before the disaster. These are the shops that sell the Sofa. 0 takes them off the shelves. If a shop already has more than this, its stock drops to this number. Pieces you already bought stay yours.\n" +
            $"灾难前每家家具店有几件{chinese}出售，也就是出售沙发的那些商店。0 表示不卖。商店已有的存货比这个数多时，会减到这个数。已经买下的不受影响。",
            new AcceptableValueRange<int>(0, 20)));

        // Uninstall prep holds the stock at 0, so the shops stop listing the piece.
        PieceSettings Read() => new(
            materials.Value, level.Value, price.Value, _uninstallPrep!.Value ? 0 : stock.Value, _returnPercent!.Value, returns.Value, power.Value);

        _reads[kind] = Read;

        var watched = new ConfigEntryBase[] { power, materials, returns, level, price, stock, _uninstallPrep!, _returnPercent! };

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
    private ConfigEntry<int>? _returnPercent;
    private readonly System.Collections.Generic.Dictionary<PieceKind, System.Func<PieceSettings>> _reads = new();
}
