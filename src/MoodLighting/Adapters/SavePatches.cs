using System;
using System.Linq;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using ExiledToolkit.Game;
using HarmonyLib;
using MoodLighting.Core;
using Il2CppAgentSaves = Il2CppSystem.Collections.Generic.List<GameCore.HotUpdate.AgentSave>;

namespace MoodLighting.Adapters;

/// <summary>
/// Saves each piece as an LED Light and turns it back on load (see <see cref="SaveTwin"/>). The furniture and
/// packed-furniture saves are hooked after they write their ids; the load is hooked where the game gathers a chapter's
/// saves before creating them; moving furniture between chapters clones a save without its name, so the clone gets the
/// marker back. AgentManager.SaveGame keeps the chapter's list from the last load when no agent is alive at all, and
/// that list holds the pieces as loaded, so they are turned back into LED Lights there. A piece in PieceRows.Off
/// stays an LED Light, and loses its marker. Home Decor hooks the same methods for its decorations. The saves here run
/// before its hooks, so a light already carries this mod's marker when Home Decor looks at it. The load runs after them,
/// because Home Decor writes the lights' furniture rows in its own load hook. Every target was checked in
/// GameAssembly.dll: no relative jump or call in its first 14 bytes.
/// </summary>
internal static class SavePatches
{
    private const string IfMissed = "lights may not save as LED Lights";

    /// <summary>The colors of every piece in the world, by the number the piece carries.</summary>
    internal static readonly LookBook Looks = new();

    private static PatchKit? _hooks;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;

        hooks.Patch(typeof(SavePatches), typeof(Furniture), "SaveGame", null, Priority.First, postfix: nameof(SaveAsStock), consequence: IfMissed);
        hooks.Patch(typeof(SavePatches), typeof(BagFurniture), "SaveGame", null, Priority.First, postfix: nameof(SaveAsStock), consequence: IfMissed);
        hooks.Patch(typeof(SavePatches), typeof(AgentManager), "DeduplicateAgentSavesForLoad", null, Priority.Last, prefix: nameof(LoadAsOurs), consequence: IfMissed);
        hooks.Patch(typeof(SavePatches), typeof(GameSaveManager), "CloneAgentSave", postfix: nameof(KeepMarkerOnClone), consequence: IfMissed);
        hooks.Patch(typeof(SavePatches), typeof(AgentManager), "SaveGame", new[] { typeof(SaveChildData), typeof(int) }, Priority.First, postfix: nameof(ChapterAsStock), consequence: IfMissed);
    }

    /// <summary>Every piece of furniture in the world comes through here on each save, so any other is skipped first.</summary>
    private static void SaveAsStock(AgentSave __0)
    {
        try
        {
            if (__0 == null || !PieceRows.HasPiece(__0.AgentConfigId, __0.IsBagFurniture, __0.BagFurnitureConfigId)) return;

            var fields = Read(__0);

            if (SaveTwin.ToStock(ref fields, PieceRows.All, Looks)) Write(__0, fields);
        }
        catch (Exception ex)
        {
            _hooks?.Fail("saving a piece as an LED Light", ex);
        }
    }

    /// <summary>
    /// After a normal save every entry is a fresh one that is already an LED Light, so nothing changes. When SaveGame
    /// kept the list from the last load instead, its pieces become LED Lights here.
    /// </summary>
    private static void ChapterAsStock(SaveChildData __0, int __1)
    {
        try
        {
            Il2CppAgentSaves? list = null;

            if (__0?._ChapterAgentMap_k__BackingField?.TryGetValue(__1, out list) != true || list == null) return;

            for (var i = 0; i < list.Count; i++)
                if (list[i] is { } save) SaveAsStock(save);
        }
        catch (Exception ex)
        {
            _hooks?.Fail("saving a piece as an LED Light", ex);
        }
    }

    private static void LoadAsOurs(Il2CppAgentSaves __0)
    {
        try
        {
            if (__0 == null) return;

            var kinds = PieceRows.All.Where(HasRow).ToList();

            for (var i = 0; i < __0.Count; i++)
            {
                var save = __0[i];

                if (save == null) continue;

                var fields = Read(save);
                var retired = SaveTwin.Retire(ref fields, PieceRows.Off);

                if (SaveTwin.FromStock(ref fields, kinds, Looks) || retired) Write(save, fields);
            }
        }
        catch (Exception ex)
        {
            _hooks?.Fail("loading an LED Light back as our piece", ex);
        }
    }

    /// <summary>
    /// Whether Home Decor's row for this light is in the game's table. Without it the game cannot create the light, so it
    /// stays the LED Light it was saved as.
    /// </summary>
    private static bool HasRow(PieceKind kind)
    {
        var furniture = GameSingleton.Existing<ConfigManager>()?._Config_Furniture_Dict;

        return furniture != null && furniture.ContainsKey(kind.Ids.Furniture) && furniture[kind.Ids.Furniture]?.ResName == kind.ResName;
    }

    private static void KeepMarkerOnClone(AgentSave __0, AgentSave __result)
    {
        try
        {
            if (__0?.Name != null && __result != null && __0.Name.StartsWith(SaveTwin.MarkerStart, StringComparison.Ordinal)) __result.Name = __0.Name;
        }
        catch (Exception ex)
        {
            _hooks?.Fail("keeping a piece through a chapter move", ex);
        }
    }

    private static SaveTwin.Fields Read(AgentSave save) => new()
    {
        AgentConfigId = save.AgentConfigId,
        IsBagFurniture = save.IsBagFurniture,
        BagFurnitureConfigId = save.BagFurnitureConfigId,
        LookId = save.FurnitureDyeSlot,
        BagLookId = save.BagFurnitureDyeSlot,
        Name = save.Name,
    };

    private static void Write(AgentSave save, SaveTwin.Fields fields)
    {
        save.AgentConfigId = fields.AgentConfigId;
        save.BagFurnitureConfigId = fields.BagFurnitureConfigId;
        save.FurnitureDyeSlot = fields.LookId;
        save.BagFurnitureDyeSlot = fields.BagLookId;
        save.Name = fields.Name;
    }
}
