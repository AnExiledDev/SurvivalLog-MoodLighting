using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using Il2CppInterop.Runtime.InteropTypes;
using MoodLighting.Core;
using Il2CppDictionary = Il2CppSystem.Collections.Generic;
using Il2CppInts = Il2CppSystem.Collections.Generic.List<int>;
using ExiledToolkit;
using ExiledToolkit.Game;
using ExiledToolkit.Lights;

namespace MoodLighting.Adapters;

/// <summary>
/// Writes the pieces' rows and text into the game's tables once they are loaded, then rebuilds the game's lookups that
/// were made from them, and lists the pieces in the shops that sell stock furniture before the disaster. It writes again
/// when the game loads a table afresh or a setting changes (see <see cref="TableWakes"/>), over its own rows where they
/// already are. The recipes carry a Production level, which the game checks itself, so nothing here unlocks them. Each
/// table write is reported to Exiled's Toolkit, so Mod Manager can tell which mod changed what.
/// </summary>
internal sealed class PieceTables
{
    private const double RetrySeconds = 1;

    // The five row tables, the shop lists, the two languages and the language pack.
    private const int Watched = 9;

    /// <summary>The pieces the last write could not add to the game's tables. Empty before the first write.</summary>
    public static IReadOnlyCollection<PieceKind> Skipped { get; private set; } = Array.Empty<PieceKind>();

    private readonly Action<string> _log;
    private readonly IntPtr[] _seen = new IntPtr[Watched];
    private readonly IntPtr[] _applied = new IntPtr[Watched];
    private HashSet<IntPtr> _ours = new();
    private IReadOnlyList<PieceSettings>? _appliedSettings;
    private readonly WakeGate _gate = new(RetrySeconds);

    public PieceTables(Action<string> log)
    {
        _log = log;
    }

    public void Tick(double now)
    {
        // With a hook missing, every second counts as a wake, since nothing else says the tables changed. Otherwise
        // this only retries while the tables are not loaded yet, and stops once a pass finds its rows in place.
        if (!_gate.IsDue(now, TableWakes.IsPolling ? (int)now : TableWakes.Count)) return;

        var config = GameSingleton.Existing<ConfigManager>();
        var text = GameText.Of(config);

        if (config == null || text == null) return;

        var tables = new Tables(config);

        if (!tables.HasRows) return;

        tables.Pointers(_seen, text);

        var settings = CurrentSettings.Current;

        // A pass that finds everything as it left it is done until the next wake.
        if (ReferenceEquals(settings, _appliedSettings) && _seen.AsSpan().SequenceEqual(_applied))
        {
            _gate.Done();

            return;
        }

        _seen.CopyTo(_applied, 0);

        var isChange = _appliedSettings != null;

        _appliedSettings = settings;
        Write(config, tables, text, settings);

        // The game keeps its list of what draws power until something tells it that changed.
        if (isChange) Step("power use", RefreshPlaced);
    }

    private static void RefreshPlaced()
    {
        var world = GameSingleton.Existing<BattleLogicWorld>();

        if (world?._AgentManager is not { } agents) return;

        agents.InvalidateHomeElecCache();
        world._PowerManager?.ForceUpdatePanel();
    }

    private void Write(ConfigManager config, Tables tables, GameText text, IReadOnlyList<PieceSettings> settings)
    {
        var views = new Dictionary<Table, ITableView>
        {
            [Table.Item] = new TableView<Config_Item>(tables.Items!, () => new Config_Item()),
            [Table.Furniture] = new TableView<Config_Furniture>(tables.Furniture!, () => new Config_Furniture()),
            [Table.Recipe] = new TableView<Config_ProductionList>(tables.Recipes!, () => new Config_ProductionList()),
            [Table.Action] = new TableView<Config_Action>(tables.Actions!, () => new Config_Action()),
            [Table.Effect] = new TableView<Config_Effect>(tables.Effects!, () => new Config_Effect()),
        };

        // Our rows from the last write, where they still are: a table loaded afresh has none of them.
        var before = _ours;

        _ours = new HashSet<IntPtr>();

        // Without its button, a piece still works in its default colors.
        var hasColors = false;

        Step("Colors button", () => hasColors = FurnitureColors.WriteButton(config));

        foreach (var kind in PieceRows.All)
        foreach (var (table, id) in RowsOf(kind))
            views[table].Keep(id, before, _ours);

        var skippedKinds = new List<PieceKind>();
        var written = new List<(PieceKind Kind, PieceSettings Settings, int[] Materials)>();
        var items = tables.Items!;
        var recipes = tables.Recipes!;
        var choices = PieceChoices.Of(settings, items.ContainsKey, list => RecipeUsing(recipes, list));

        for (var i = 0; i < PieceRows.All.Count; i++)
        {
            var kind = PieceRows.All[i];
            var wanted = settings[i];
            var (_, materials, problem, back, returnsProblem, _, _) = choices[i];

            if (problem != null) _log($"{kind.Name}: {problem.Log}, so it takes its default materials");

            if (returnsProblem != null) _log($"{kind.Name}: {returnsProblem.Log}, so taking it down gives back {wanted.ReturnPercent}% of its materials");

            var plan = PieceRows.Plan(kind, materials, wanted, back, hasColors ? FurnitureColors.ButtonId : null);
            var problems = PieceRows.Problems(plan, (table, id) => views[table].SlotAt(id, _ours), list => RecipeUsing(recipes, list));

            if (problems.Count > 0)
            {
                foreach (var reason in problems) _log($"cannot add the {kind.Name}: {reason}");

                _log($"any {kind.Name} in a save loads as the LED Light it is saved as, and stays that way once you save");
                skippedKinds.Add(kind);

                continue;
            }

            WriteLines(text, plan.Lines);

            var refused = new List<string>();

            foreach (var row in plan.Rows) refused.AddRange(views[row.Table].Write(row, _ours));

            foreach (var reason in refused) _log($"{kind.Name} field not set: {reason}");

            written.Add((kind, wanted, materials));
        }

        Skipped = skippedKinds;

        if (written.Count == 0) return;

        // The recipe lookup is built once from the recipe table, and the "where to get it" lookups rebuild themselves
        // when this one is empty.
        config.InitProductionListMap();
        config._furnitureToPackageItems = null;

        Step("shop lists", () => AddToShops(tables.Shops, written.Select(done => (done.Kind, done.Settings.ShopStock)).ToList()));
        ShopStock.Restock(written.Select(done => (done.Kind.Ids.Furniture, done.Settings.ShopStock)).ToList());

        foreach (var (kind, wanted, materials) in written)
        {
            var ids = kind.Ids;

            _log($"{kind.Name} added: item {ids.Item}, furniture {ids.Furniture}, recipe {ids.Recipe}, power {wanted.PowerUse}, Production level {wanted.CraftLevel}, materials {MaterialText(materials)}, price {wanted.ShopPrice}, stock {wanted.ShopStock}");
        }
    }

    /// <summary>Lists each piece in the shops that sell furniture before the disaster, with its stock, or takes it off when its stock is 0.</summary>
    private void AddToShops(Il2CppDictionary.Dictionary<int, Config_ShopFurniture>? shops, IReadOnlyList<(PieceKind Kind, int Stock)> wanted)
    {
        if (shops == null || shops.Count == 0) return;

        foreach (var id in PieceRows.Shops)
        {
            if (!shops.ContainsKey(id))
            {
                _log($"shop {id} is missing, so it does not sell the pieces");

                continue;
            }

            var shop = shops[id];
            var here = wanted.Select(pair => (pair.Kind.Ids.Furniture, pair.Stock)).ToList();
            var ours = here.Select(pair => pair.Furniture).ToArray();

            if (Unlocks.Shop(ToArray(shop.ItemIdList), ToArray(shop.ItemCountList), ours, here) is { } lists)
            {
                shop.ItemIdList = RowFields.ToList(lists.Ids);
                shop.ItemCountList = RowFields.ToList(lists.Counts);
            }

            // A piece with no stock is not listed. An empty list here takes back what was reported before.
            var stocked = Unlocks.Stocked(here);

            Claims.AddedTo(Plugin.Guid, nameof(Config_ShopFurniture), id, nameof(Config_ShopFurniture.ItemIdList), stocked.Select(piece => piece.Id));
            Claims.AddedTo(Plugin.Guid, nameof(Config_ShopFurniture), id, nameof(Config_ShopFurniture.ItemCountList), stocked.Select(piece => piece.Count));
        }
    }

    private void Step(string what, Action step)
    {
        try
        {
            step();
        }
        catch (Exception ex)
        {
            _log($"the pieces' {what} could not be changed: {ex}");
        }
    }

    private int? RecipeUsing(Il2CppDictionary.Dictionary<int, Config_ProductionList> recipes, IReadOnlyList<int> materials) => RecipeUsing(recipes, materials, recipe => _ours.Contains(recipe.Pointer));

    /// <summary>The id of a recipe other than ours made of these materials in any order, or null.</summary>
    internal static int? RecipeUsing(Il2CppDictionary.Dictionary<int, Config_ProductionList> recipes, IReadOnlyList<int> materials, Func<Config_ProductionList, bool> isOurs)
    {
        var key = PieceRows.MaterialKey(materials);

        foreach (var pair in recipes)
        {
            var recipe = pair.Value;

            if (recipe == null || isOurs(recipe) || recipe.MaterialList == null || recipe.MaterialList.Count != materials.Count) continue;

            if (PieceRows.MaterialKey(ToArray(recipe.MaterialList)) == key) return pair.Key;
        }

        return null;
    }

    /// <summary>Writes each line into the English, Chinese and pack tables, and the one the game shows.</summary>
    private static void WriteLines(GameText text, IEnumerable<Text> lines)
    {
        foreach (var line in lines) text.Write(line.Key, line.Line);
    }

    private static string MaterialText(IEnumerable<int> materials) => string.Join(", ", materials.GroupBy(id => id).Select(group => $"{group.Key}:{group.Count()}"));

    private static IEnumerable<(Table Table, int Id)> RowsOf(PieceKind kind)
    {
        yield return (Table.Item, kind.Ids.Item);
        yield return (Table.Furniture, kind.Ids.Furniture);
        yield return (Table.Recipe, kind.Ids.Recipe);
        yield return (Table.Action, kind.Ids.Action);
        yield return (Table.Effect, kind.Ids.Effect);
    }

    private static int[] ToArray(Il2CppInts? list)
    {
        if (list == null) return Array.Empty<int>();

        var values = new int[list.Count];

        for (var i = 0; i < values.Length; i++) values[i] = list[i];

        return values;
    }

    /// <summary>The tables the mod writes, read from the game once a check.</summary>
    private sealed class Tables
    {
        public Tables(ConfigManager config)
        {
            Items = config._Config_Item_Dict;
            Furniture = config._Config_Furniture_Dict;
            Recipes = config._Config_ProductionList_Dict;
            Actions = config._Config_Action_Dict;
            Effects = config._Config_Effect_Dict;
            Shops = config._Config_ShopFurniture_Dict;
        }

        public Il2CppDictionary.Dictionary<int, Config_Item>? Items { get; }
        public Il2CppDictionary.Dictionary<int, Config_Furniture>? Furniture { get; }
        public Il2CppDictionary.Dictionary<int, Config_ProductionList>? Recipes { get; }
        public Il2CppDictionary.Dictionary<int, Config_Action>? Actions { get; }
        public Il2CppDictionary.Dictionary<int, Config_Effect>? Effects { get; }
        public Il2CppDictionary.Dictionary<int, Config_ShopFurniture>? Shops { get; }

        /// <summary>Whether all five row tables are loaded. The others are optional: without one, its step is skipped.</summary>
        public bool HasRows => IsLoaded(Items) && IsLoaded(Furniture) && IsLoaded(Recipes) && IsLoaded(Actions) && IsLoaded(Effects);

        public void Pointers(IntPtr[] into, GameText text)
        {
            var (english, chinese, pack) = text.Pointers;

            into[0] = Pointer(Items);
            into[1] = Pointer(Furniture);
            into[2] = Pointer(Recipes);
            into[3] = Pointer(Actions);
            into[4] = Pointer(Effects);
            into[5] = Pointer(Shops);
            into[6] = english;
            into[7] = chinese;
            into[8] = pack;
        }

        private static bool IsLoaded<T>(Il2CppDictionary.Dictionary<int, T>? table) => table != null && table.Count > 0;

        private static IntPtr Pointer(Il2CppObjectBase? table) => table?.Pointer ?? IntPtr.Zero;
    }

    private interface ITableView
    {
        Slot SlotAt(int id, HashSet<IntPtr> ours);

        /// <summary>Carries the row at <paramref name="id"/> into <paramref name="next"/> when it was one of ours.</summary>
        void Keep(int id, HashSet<IntPtr> before, HashSet<IntPtr> next);

        /// <summary>Writes the row, over our own row at its id when there is one, and returns the fields that could not be set.</summary>
        List<string> Write(RowPlan plan, HashSet<IntPtr> ours);
    }

    private sealed class TableView<T> : ITableView where T : Il2CppObjectBase
    {
        private readonly Il2CppDictionary.Dictionary<int, T> _table;
        private readonly Func<T> _make;

        public TableView(Il2CppDictionary.Dictionary<int, T> table, Func<T> make)
        {
            _table = table;
            _make = make;
        }

        public Slot SlotAt(int id, HashSet<IntPtr> ours)
        {
            if (!_table.ContainsKey(id)) return Slot.Empty;

            return ours.Contains(_table[id].Pointer) ? Slot.Ours : Slot.Stock;
        }

        public void Keep(int id, HashSet<IntPtr> before, HashSet<IntPtr> next)
        {
            if (_table.ContainsKey(id) && _table[id] is { } row && before.Contains(row.Pointer)) next.Add(row.Pointer);
        }

        public List<string> Write(RowPlan plan, HashSet<IntPtr> ours)
        {
            // Writing over our own row keeps every reference the game already holds to it up to date.
            var row = SlotAt(plan.Id, ours) == Slot.Ours ? _table[plan.Id] : _make();

            RowFields.CopyAll(_table[plan.CopyFrom], row);

            var refused = plan.Fields.Select(field => RowFields.Set(row, field.Name, field.Value)).OfType<string>().ToList();

            _table[plan.Id] = row;
            ours.Add(row.Pointer);
            Claims.AddedRows(Plugin.Guid, typeof(T).Name, new[] { plan.Id });

            return refused;
        }
    }
}
