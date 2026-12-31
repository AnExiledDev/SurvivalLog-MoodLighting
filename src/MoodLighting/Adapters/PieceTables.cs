using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using Il2CppInterop.Runtime.InteropTypes;
using MoodLighting.Core;
using Il2CppDictionary = Il2CppSystem.Collections.Generic;
using ExiledToolkit;
using ExiledToolkit.Game;
using ExiledToolkit.Lights;

namespace MoodLighting.Adapters;

/// <summary>
/// Writes the rows and text of the lights' old packages into the game's tables once they are loaded, and gives Home Decor
/// the lights again with the settings as they are now. It runs again when the game loads a table afresh or a setting
/// changes (see <see cref="TableWakes"/>), over its own rows where they already are. Each table write is reported to
/// Exiled's Toolkit, so Mod Manager can tell which mod changed what.
/// </summary>
internal sealed class PieceTables
{
    private const double RetrySeconds = 1;

    /// <summary>How long to wait for Home Decor to write a new power use before giving up.</summary>
    private const double PowerSeconds = 5;

    // The three row tables, the two languages and the language pack.
    private const int Watched = 6;

    private readonly Action<string> _log;
    private readonly IntPtr[] _seen = new IntPtr[Watched];
    private readonly IntPtr[] _applied = new IntPtr[Watched];
    private HashSet<IntPtr> _ours = new();
    private IReadOnlyList<PieceSettings>? _appliedSettings;
    private readonly WakeGate _gate = new(RetrySeconds);
    private double? _powerUntil;

    public PieceTables(Action<string> log)
    {
        _log = log;
    }

    public void Tick(double now)
    {
        if (_powerUntil is { } until) SettlePower(now, until);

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

        if (isChange) _powerUntil = now + PowerSeconds;
    }

    /// <summary>
    /// The game keeps its list of what draws power until something tells it that changed. Home Decor writes the new
    /// numbers on its own next pass, so this waits until they are in the table.
    /// </summary>
    private void SettlePower(double now, double until)
    {
        var furniture = GameSingleton.Existing<ConfigManager>()?._Config_Furniture_Dict;
        var isWritten = furniture != null && PieceRows.All.All(kind => furniture.ContainsKey(kind.Ids.Furniture) && furniture[kind.Ids.Furniture].PowerCost == CurrentSettings.Of(kind).PowerUse);

        if (!isWritten && now < until) return;

        _powerUntil = null;
        Step("power use", RefreshPlaced);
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
            [Table.Action] = new TableView<Config_Action>(tables.Actions!, () => new Config_Action()),
            [Table.Effect] = new TableView<Config_Effect>(tables.Effects!, () => new Config_Effect()),
        };

        // Our rows from the last write, where they still are: a table loaded afresh has none of them.
        var before = _ours;

        _ours = new HashSet<IntPtr>();

        // Without its button, a piece still works in its default colors.
        var hasColors = false;

        Step("Colors button", () => hasColors = FurnitureColors.WriteButton(config));
        Step("place on the decoration screen", () => Decorations.Put(settings, hasColors, _log));

        foreach (var kind in PieceRows.All)
        foreach (var (table, id) in RowsOf(kind))
            views[table].Keep(id, before, _ours);

        var written = 0;

        foreach (var kind in PieceRows.All)
        {
            var plan = PieceRows.Plan(kind);
            var problems = PieceRows.Problems(plan, (table, id) => views[table].SlotAt(id, _ours));

            if (problems.Count > 0)
            {
                foreach (var reason in problems) _log($"cannot add the {kind.Name} Package: {reason}");

                continue;
            }

            foreach (var line in plan.Lines) text.Write(line.Key, line.Line);

            foreach (var row in plan.Rows)
            foreach (var reason in views[row.Table].Write(row, _ours))
                _log($"{kind.Name} Package field not set: {reason}");

            written++;
        }

        // The "where to get it" lookups rebuild themselves when this one is empty.
        config._furnitureToPackageItems = null;
        _log($"{written} packages from older saves can be unpacked");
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

    private static IEnumerable<(Table Table, int Id)> RowsOf(PieceKind kind)
    {
        yield return (Table.Item, kind.Ids.Item);
        yield return (Table.Action, kind.Ids.Action);
        yield return (Table.Effect, kind.Ids.Effect);
    }

    /// <summary>The tables the mod writes, read from the game once a check.</summary>
    private sealed class Tables
    {
        public Tables(ConfigManager config)
        {
            Items = config._Config_Item_Dict;
            Actions = config._Config_Action_Dict;
            Effects = config._Config_Effect_Dict;
        }

        public Il2CppDictionary.Dictionary<int, Config_Item>? Items { get; }
        public Il2CppDictionary.Dictionary<int, Config_Action>? Actions { get; }
        public Il2CppDictionary.Dictionary<int, Config_Effect>? Effects { get; }

        /// <summary>Whether all three row tables are loaded.</summary>
        public bool HasRows => IsLoaded(Items) && IsLoaded(Actions) && IsLoaded(Effects);

        public void Pointers(IntPtr[] into, GameText text)
        {
            var (english, chinese, pack) = text.Pointers;

            into[0] = Pointer(Items);
            into[1] = Pointer(Actions);
            into[2] = Pointer(Effects);
            into[3] = english;
            into[4] = chinese;
            into[5] = pack;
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
