using System;
using System.Collections.Generic;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using MoodLighting.Core;
using ExiledToolkit.Game;
using Il2CppReturns = Il2CppSystem.Collections.Generic.List<GameCore.HotUpdate.BasketScheduledReturn>;
using Il2CppStock = Il2CppSystem.Collections.Generic.Dictionary<int, int>;

namespace MoodLighting.Adapters;

/// <summary>
/// Turns everything of the pieces in <see cref="PieceRows.Off"/> in a loaded save into the stock piece it copies, on
/// every load, whether or not Uninstall prep is on. The game has no rows for those pieces, so it would drop their
/// packages, recipes and shop entries as unknown. This covers the packages wherever the save keeps them (see
/// <see cref="UninstallPrep.Saved"/>), the neighbour basket returns, the furniture waiting to move in at the beacon,
/// the unlocked recipes and the pre-disaster purchase record. Placed and packed pieces are handled in
/// <see cref="SavePatches"/>.
/// It also takes every light's recipe and shop stock out of a save from before the lights were decorations, since nothing
/// makes or sells them now.
/// It runs in a prefix on NeighborBasketReturnManager.LoadGame. BattleLogicWorld.Initialize calls it on every load,
/// before the recipes, the purchase record and the items are read from the save, so the whole save can be changed
/// there. The target was checked in GameAssembly.dll: no relative jump or call in its first 14 bytes.
/// </summary>
internal static class OffPieces
{
    private const string IfMissed = "an older save may keep recipes and shop stock of lights that are decorations now";

    private static PatchKit? _hooks;

    internal static Action<string> Log = _ => { };

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;

        hooks.Patch(typeof(OffPieces), typeof(NeighborBasketReturnManager), "LoadGame", prefix: nameof(OnLoad), consequence: IfMissed);
    }

    private static void OnLoad(GameSaveData __0)
    {
        try
        {
            if (__0?._CurSave_k__BackingField is not { } save) return;

            var packages = UninstallPrep.Saved(save, PieceRows.Off) + BasketReturns(save._BasketPendingReturns_k__BackingField, PieceRows.Off);
            var moving = BeaconQueue(save, PieceRows.Off);
            var recipes = Recipes(save);
            var shops = UninstallPrep.ShopEntries(save, PieceRows.All);
            var bought = Ledger(save._PreDisasterFurniturePurchaseRecords_k__BackingField);

            if (packages + moving + recipes + shops + bought > 0)
                Log($"Cleaned up an older save: {recipes} recipes and {shops} shop entries of lights removed, {packages} packages, {moving} pieces waiting at the beacon and {bought} purchase records turned into stock ones.");
        }
        catch (Exception ex)
        {
            _hooks?.Fail("turning old furniture into stock pieces", ex);
        }
    }

    internal static int BasketReturns(Il2CppReturns? returns, IReadOnlyList<PieceKind> kinds)
    {
        var count = 0;

        if (returns == null) return 0;

        foreach (var pending in returns)
        {
            var items = pending?._SentItemConfigIds_k__BackingField;

            if (items == null) continue;

            for (var i = 0; i < items.Count; i++)
            {
                if (Uninstall.StockItem(items[i], kinds) is not int stock) continue;

                items[i] = stock;
                count++;
            }
        }

        return count;
    }

    internal static int BeaconQueue(SaveChildData save, IReadOnlyList<PieceKind> kinds)
    {
        var count = 0;

        if (save._BeaconMoveInQueue_k__BackingField is not { } queue) return 0;

        foreach (var waiting in queue)
        {
            if (waiting == null || Uninstall.StockFurniture(waiting._FurnitureConfigId_k__BackingField, kinds) is not int stock) continue;

            waiting._FurnitureConfigId_k__BackingField = stock;
            count++;
        }

        return count;
    }

    private static int Recipes(SaveChildData save)
    {
        var unlocked = save._CraftUnlockedProductionIds_k__BackingField;

        if (unlocked == null) return 0;

        var count = 0;

        foreach (var recipe in Uninstall.RecipesOf(PieceRows.All))
            while (unlocked.Remove(recipe)) count++;

        return count;
    }

    private static int Ledger(Il2CppStock? records)
    {
        if (records == null) return 0;

        var pairs = new List<KeyValuePair<int, int>>();

        foreach (var pair in records) pairs.Add(new KeyValuePair<int, int>(pair.Key, pair.Value));

        var moves = Uninstall.LedgerMoves(pairs, PieceRows.Off);

        foreach (var (from, to, count) in moves)
        {
            records.Remove(from);
            records[to] = (records.ContainsKey(to) ? records[to] : 0) + count;
        }

        return moves.Count;
    }
}
