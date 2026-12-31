using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using MoodLighting.Core;
using Il2CppItemSaves = Il2CppSystem.Collections.Generic.List<GameCore.HotUpdate.ItemSave>;
using Il2CppStock = Il2CppSystem.Collections.Generic.Dictionary<int, int>;
using ExiledToolkit.Game;

namespace MoodLighting.Adapters;

/// <summary>
/// While the Uninstall prep setting is on, turns everything of the mod's in the loaded run into what a game without
/// the mod knows (see <see cref="Uninstall"/>): the piece packages in bags, storage and on the floor of the place the
/// player is in, the same in every other place the save holds, in the
/// neighbour's basket and waiting at the beacon, and the pre-disaster purchase record. Only saves from before the lights
/// were decorations hold any of these. Nothing it changes is undone when the setting goes off again: the packages stay
/// stock ones.
/// It sweeps right before every save, in a prefix on BattleLogicWorld.SaveGame: every save of the run (a manual save,
/// the day's autosave, quitting to the menu) goes through it before the live world is copied into the save. It also
/// sweeps once when the setting is turned on and once after each load, so the player sees the change in game. The
/// load is hooked in AgentManager.DeduplicateAgentSavesForLoad, which runs on every load and every trip. Both targets
/// were checked in GameAssembly.dll: no relative jump or call in their first 14 bytes.
/// </summary>
internal static class UninstallPrep
{
    private const string IfMissed = "uninstall prep may miss piece packages; turn the setting on and save again before removing the mod";

    private static readonly HashSet<long> Touched = new();
    private static readonly List<KeyValuePair<int, int>> Records = new();
    private static readonly SweepRequest Request = new();

    private static volatile bool _isOn;
    private static PatchKit? _hooks;

    internal static Action<string> Log = _ => { };

    public static bool IsOn => _isOn;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;

        hooks.Patch(typeof(UninstallPrep), typeof(BattleLogicWorld), "SaveGame", prefix: nameof(BeforeSave), consequence: IfMissed);
        hooks.Patch(typeof(UninstallPrep), typeof(AgentManager), "DeduplicateAgentSavesForLoad", prefix: nameof(OnLoad), consequence: IfMissed);
    }

    /// <summary>Turns the sweep on or off. Safe from any thread.</summary>
    public static void Set(bool isOn)
    {
        _isOn = isOn;

        if (isOn) Request.Ask();
    }

    /// <summary>
    /// Called every frame on the main thread. Returns at its first line unless a sweep was asked for, and runs the
    /// sweep once a run is loaded.
    /// </summary>
    public static void Tick()
    {
        if (!Request.IsAsked) return;

        var world = GameSingleton.Existing<BattleLogicWorld>();

        if (!Request.Take(_isOn, world?._ItemManager != null) || world == null) return;

        Sweep(world, GameSingleton.Existing<GameSaveManager>()?._gameSave_k__BackingField?._CurSave_k__BackingField);
    }

    private static void OnLoad()
    {
        if (_isOn) Request.Ask();
    }

    private static void BeforeSave(BattleLogicWorld __instance, GameSaveData __0)
    {
        try
        {
            if (_isOn && __instance?._ItemManager != null) Sweep(__instance, __0?._CurSave_k__BackingField);
        }
        catch (Exception ex)
        {
            _hooks?.Fail("turning the piece packages into stock ones before the save", ex);
        }
    }

    private static void Sweep(BattleLogicWorld world, SaveChildData? save)
    {
        var packages = Packages(world._ItemManager);
        var bought = Ledger(world._DataCollectionManager);
        var recipes = Recipes(world._ToolTableManager);
        var saved = save == null ? 0 : Saved(save, PieceRows.All) + OffPieces.BeaconQueue(save, PieceRows.All);

        // The save is given the live list of basket returns when it is written.
        saved += OffPieces.BasketReturns(world._NeighborBasketReturnManager?.pendingReturns, PieceRows.All);

        if (packages + bought + saved + recipes > 0)
            Log($"Uninstall prep: {packages} piece packages here and {saved} saved elsewhere turned into stock ones, {bought} purchase records moved to stock pieces, {recipes} piece recipes taken off the unlocked list. Save the game, then remove MoodLighting.dll.");
    }

    /// <summary>Takes the pieces' recipes off the run's list of unlocked recipes, which a game without the mod does not know.</summary>
    private static int Recipes(ToolTableManager? tool)
    {
        var unlocked = tool?._CraftUnlockedProductionIds_k__BackingField;

        if (unlocked == null) return 0;

        var count = 0;

        foreach (var recipe in Uninstall.RecipesOf(PieceRows.All))
            while (unlocked.Remove(recipe)) count++;

        return count;
    }

    /// <summary>The piece packages in the place loaded now, wherever they lie. Each bag's weight is kept right.</summary>
    private static int Packages(ItemManager items)
    {
        var cache = items._Cache_k__BackingField;

        if (cache == null) return 0;

        var count = 0;

        Touched.Clear();

        foreach (var item in cache.Values)
        {
            if (item == null || Uninstall.StockItem(item._ItemConfigId_k__BackingField, PieceRows.All) is not int stock) continue;

            var before = items.GetItemActualWeight(item);

            item._ItemConfigId_k__BackingField = stock;

            var delta = items.GetItemActualWeight(item) - before;
            var owner = item._ownerId;

            if (delta != 0) items.UpdateOwnerBagWeight(owner, delta, stock, item._ItemCount_k__BackingField);

            Touched.Add(owner);
            count++;
        }

        foreach (var owner in Touched)
            if (owner > 0) items.SyncSingleBag(owner);

        Touched.Clear();

        return count;
    }

    /// <summary>The pieces bought before the disaster, recorded again as stock pieces.</summary>
    private static int Ledger(DataCollectionManager? data)
    {
        var records = data?.GetPreDisasterFurniturePurchaseRecords();

        if (data == null || records == null) return 0;

        Records.Clear();

        foreach (var pair in records) Records.Add(new KeyValuePair<int, int>(pair.Key, pair.Value));

        var moves = Uninstall.LedgerMoves(Records, PieceRows.All);

        foreach (var (from, to, count) in moves)
        {
            data.RemovePreDisasterFurniturePurchase(from, count);
            data.RecordPreDisasterFurniturePurchase(to, count);
        }

        Records.Clear();

        return moves.Count;
    }

    /// <summary>
    /// The save's copy of every place: the packages held by each thing saved there, the packages lying on the ground in the other game modes (DropItemManager.SaveGame keeps
    /// those as they were), and the packages in the trunk, the door boxes and the drawer. The place loaded now is written over from the live game when it is saved, which the sweep above
    /// has already changed.
    /// </summary>
    internal static int Saved(SaveChildData save, IReadOnlyList<PieceKind> kinds)
    {
        var count = 0;

        if (save._LeadingRole_k__BackingField is { } player) count += Agent(player, kinds);

        if (save._ChapterAgentMap_k__BackingField is { } chapters)
            foreach (var chapter in chapters.Values)
            {
                if (chapter == null) continue;

                foreach (var agent in chapter)
                    if (agent != null) count += Agent(agent, kinds);
            }

        if (save._DropItemSaveList_k__BackingField is { } drops)
            foreach (var drop in drops)
                if (drop != null) count += Items(drop._ItemList_k__BackingField, kinds);

        // The vehicle trunk, the two door boxes and the workbench drawer.
        count += Items(save._VehicleTrunkItems_k__BackingField, kinds) + Items(save._DoorBoxItems_k__BackingField, kinds) + Items(save._DoorBoxItems2_k__BackingField, kinds) + Items(save._WorkbenchDrawerItems_k__BackingField, kinds);

        return count;
    }

    /// <summary>Takes the pieces out of every shop's stock in the save, and returns how many entries went.</summary>
    internal static int ShopEntries(SaveChildData save, IReadOnlyList<PieceKind> kinds)
    {
        var count = 0;

        if (save._LeadingRole_k__BackingField is { } player) count += RemoveFrom(player._BuildShopStockDict_k__BackingField, kinds);

        if (save._ChapterAgentMap_k__BackingField is { } chapters)
            foreach (var chapter in chapters.Values)
            {
                if (chapter == null) continue;

                foreach (var agent in chapter)
                    if (agent != null) count += RemoveFrom(agent._BuildShopStockDict_k__BackingField, kinds);
            }

        if (save._BuildShopStockSnapshot_k__BackingField is { } snapshots)
            foreach (var stock in snapshots.Values)
                count += RemoveFrom(stock, kinds);

        return count;
    }

    private static int Agent(AgentSave agent, IReadOnlyList<PieceKind> kinds)
    {
        return Items(agent._ItemList_k__BackingField, kinds) + Items(agent._ShredderTrayItems_k__BackingField, kinds) + Items(agent._CompressorTrayItems_k__BackingField, kinds);
    }

    private static int Items(Il2CppItemSaves? list, IReadOnlyList<PieceKind> kinds)
    {
        if (list == null) return 0;

        var count = 0;

        foreach (var item in list)
        {
            if (item == null || Uninstall.StockItem(item._ItemConfigId_k__BackingField, kinds) is not int stock) continue;

            item._ItemConfigId_k__BackingField = stock;
            count++;
        }

        return count;
    }

    private static int RemoveFrom(Il2CppStock? stock, IReadOnlyList<PieceKind> kinds) =>
        stock == null ? 0 : kinds.Count(kind => stock.Remove(kind.Ids.Furniture));
}
