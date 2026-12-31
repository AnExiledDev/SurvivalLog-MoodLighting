using System;
using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Game;
using ExiledToolkit.Lights;
using GameCore.HotUpdate.Battle.Logic;
using GameCore.HotUpdate.Battle.Show;
using MoodLighting.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MoodLighting.Adapters;

/// <summary>
/// Lights the pieces in the world and gives each its colors. The game says when a piece's power changes, which it also
/// does when one is put down or loaded, and hands on the number that stands for its colors (see <see cref="LookBook"/>).
/// Between those, only a piece whose pattern moves is drawn again.
/// </summary>
internal static class PieceRigs
{
    /// <summary>Seconds between two pictures of a moving pattern.</summary>
    private const float Beat = 1f / 30f;

    private static readonly Dictionary<IntPtr, Rig> Rigs = new();
    private static Action<string> _log = _ => { };
    private static bool _hasFailed;
    private static RoomLight _room = RoomLight.Default;

    /// <param name="log">For a hook that fails while the game runs; one that cannot be placed is logged by <paramref name="hooks"/>.</param>
    public static void Apply(PatchKit hooks, Action<string> log)
    {
        _log = log;

        hooks.Patch(typeof(PieceRigs), typeof(AgentModel), "OnFurnitureIsPoweredChanged", postfix: nameof(AfterPower), consequence: "the lights may stay dark");
        hooks.Patch(typeof(PieceRigs), typeof(AgentModel), "OnDestroy", prefix: nameof(BeforeDestroy), consequence: "a light may show the state of one that was there before");
        hooks.Patch(typeof(PieceRigs), typeof(Furniture), "SetDyeSlot", prefix: nameof(KeepColors), consequence: "the lights may go back to their default colors");
    }

    /// <summary>The settings for the light the pieces throw on the room. Changes every placed piece at once.</summary>
    public static void SetRoom(RoomLight room)
    {
        _room = room;

        foreach (var rig in Rigs.Values)
            if (!rig.IsGone) rig.Redraw();
    }

    /// <summary>The colors of a placed piece. Null when it is not one of ours.</summary>
    public static LightLook? LookOf(long instanceId) =>
        FurnitureOf(instanceId) is { } furniture && PieceRows.OfFurniture(furniture.AgentConfigId) is { } kind ? LookOf(furniture, kind) : null;

    /// <summary>Gives a placed piece new colors, which it keeps when it is packed or saved.</summary>
    public static void SetLook(long instanceId, LightLook look)
    {
        if (FurnitureOf(instanceId) is not { } furniture || PieceRows.OfFurniture(furniture.AgentConfigId) == null) return;

        SetNumber(furniture, SavePatches.Looks.Keep(look));
    }

    private static LightLook LookOf(Furniture furniture, PieceKind kind) => SavePatches.Looks.Of(furniture.DyeSlot) ?? kind.Look;

    private static Furniture? FurnitureOf(long instanceId) => GameSingleton.Existing<BattleLogicWorld>()?._AgentManager?.GetAgent(instanceId)?.TryCast<Furniture>();

    /// <summary>
    /// The game sets a piece's dye when it is put down or loaded, and turns any number above 8 into no dye. Ours are
    /// far above, so for our pieces the number is set here and the step that would set it is skipped.
    /// </summary>
    private static bool KeepColors(Furniture __instance, int __0)
    {
        try
        {
            if (__instance == null || PieceRows.OfFurniture(__instance.AgentConfigId) == null) return true;

            SetNumber(__instance, SavePatches.Looks.Of(__0) == null ? 0 : __0);

            return false;
        }
        catch (Exception ex)
        {
            Fail(ex);

            return true;
        }
    }

    private static void SetNumber(Furniture furniture, int number)
    {
        furniture._DyeSlot_k__BackingField = number;

        var id = furniture.InstanceId;

        foreach (var rig in Rigs.Values)
            if (rig.InstanceId == id && !rig.IsGone) rig.SetLook(LookOf(furniture, rig.Kind));
    }

    /// <summary>The game sends this to every model, so ours are picked out by the id.</summary>
    private static void AfterPower(AgentModel __instance, long __0, bool __1)
    {
        try
        {
            if (__instance.logicInstanceId != __0) return;

            RigOf(__instance)?.SetPower(__1);
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    // The game may use the model again for another piece, so it goes back to dark.
    private static void BeforeDestroy(AgentModel __instance) => RigOf(__instance, makes: false)?.SetPower(false);

    private static void Fail(Exception ex)
    {
        if (!_hasFailed) _log("a light could not follow the game: " + ex);

        _hasFailed = true;
    }

    /// <summary>What lights up on the piece this model shows, or null for any other furniture, person or pet.</summary>
    private static Rig? RigOf(AgentModel? model, bool makes = true)
    {
        try
        {
            if (model == null || PieceRows.OfFurniture(model.configId) is not { } kind) return null;

            var body = model.Obj;

            if (body == null) return null;

            if (!Rigs.TryGetValue(body.Pointer, out var rig) || rig.IsGone)
            {
                // The piece looks like the stock one when its own model could not be built, and there is nothing to light.
                var ours = makes ? body.transform.Find(PieceModel.ModelName) : null;

                if (ours == null) return null;

                rig?.Free();
                Rigs[body.Pointer] = rig = new Rig(ours, kind);
            }

            rig.InstanceId = model.logicInstanceId;

            if (makes && FurnitureOf(rig.InstanceId) is { } furniture) rig.SetLook(LookOf(furniture, kind));

            return rig;
        }
        catch (Exception ex)
        {
            Fail(ex);

            return null;
        }
    }

    /// <summary>
    /// Called every frame on the main thread. Returns at once when there is no piece, and passes over one that is still,
    /// off or out of sight. A twinkle changes between the game's events, so this has to run while one does.
    /// </summary>
    public static void Animate()
    {
        if (Rigs.Count == 0) return;

        var now = Time.time;
        List<IntPtr>? gone = null;

        foreach (var pair in Rigs)
        {
            if (pair.Value.IsGone) (gone ??= new List<IntPtr>()).Add(pair.Key);
            else pair.Value.Step(now);
        }

        if (gone == null) return;

        foreach (var key in gone)
        {
            Rigs[key].Free();
            Rigs.Remove(key);
        }
    }

    /// <summary>One piece in the world: its own small palette, its light, and the blobs of a lava lamp.</summary>
    private sealed class Rig
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private readonly Transform _body;
        private readonly LightModel _model;
        private readonly MeshRenderer[] _painted;
        private readonly MeshRenderer? _skin;
        private readonly Transform[] _blobs;
        private readonly Light? _light;
        private readonly MaterialPropertyBlock _block = new();
        private readonly Texture2D _colors;
        private readonly Texture2D _glow;
        private readonly byte[] _bytes;
        private LightLook _look;
        private bool _isOn;
        private bool _isDrawn;
        private float _next;

        public Rig(Transform body, PieceKind kind)
        {
            _body = body;
            Kind = kind;
            _look = kind.Look;
            _model = PieceModel.ModelOf(kind);

            var renderers = body.GetComponentsInChildren<MeshRenderer>(true).ToArray();

            _skin = Array.Find(renderers, renderer => renderer.name == nameof(MeshKind.Skin));
            _painted = renderers.Where(renderer => renderer.name != nameof(MeshKind.Skin)).ToArray();
            _blobs = Enumerable.Range(0, _model.Movers).Select(i => body.Find(PieceModel.MoverName + i)).ToArray();
            _light = body.Find(PieceModel.LightName) is { } light && light != null ? light.GetComponent<Light>() : null;
            _bytes = Palette.Blank(_model);
            _colors = PieceModel.NewPalette(kind.Part + "_Own", _model, linear: false);
            _glow = PieceModel.NewPalette(kind.Part + "_Glow", _model, linear: false);
            PaintColors();
        }

        public PieceKind Kind { get; }

        public long InstanceId { get; set; }

        // Unity's == null asks the game every frame; a zero cached pointer gives the same answer without the call.
        public bool IsGone => _body is null || _body.WasCollected || _body.m_CachedPtr == IntPtr.Zero;

        public void SetPower(bool isOn)
        {
            if (_isOn == isOn && _isDrawn) return;

            _isOn = isOn;
            Redraw();
        }

        public void SetLook(LightLook look)
        {
            if (_look.Text == look.Text) return;

            _look = look;
            PaintColors();
            Redraw();
        }

        public void Redraw() => Draw(Time.time);

        public void Step(float now)
        {
            if (!_isOn || now < _next || (_blobs.Length == 0 && !LightMotion.IsMoving(_look))) return;

            _next = now + Beat;

            foreach (var renderer in _painted)
                if (renderer.isVisible)
                {
                    Draw(now);

                    return;
                }
        }

        /// <summary>The palettes belong to this piece alone, and nothing else would clear them away.</summary>
        public void Free()
        {
            Object.Destroy(_colors);
            Object.Destroy(_glow);
        }

        private void PaintColors()
        {
            Palette.Colors(_model, _look, _bytes);
            PieceModel.Fill(_colors, _bytes);

            if (_skin == null || _model.Skin?.Part == null) return;

            var (r, g, b) = Palette.SkinTint(_model, _look);

            _skin.GetPropertyBlock(_block);
            _block.SetVector(BaseColor, new Vector4(r, g, b, 1f));
            _skin.SetPropertyBlock(_block);
        }

        private void Draw(float now)
        {
            _isDrawn = true;

            var peak = 0f;

            if (_isOn)
            {
                peak = Palette.Peak(_model, _look);
                Palette.Glow(_model, _look, now, _bytes);
                PieceModel.Fill(_glow, _bytes);
            }

            foreach (var renderer in _painted)
            {
                renderer.GetPropertyBlock(_block);
                _block.SetTexture(BaseMap, _colors);
                _block.SetTexture(EmissionMap, _glow);
                _block.SetVector(EmissionColor, new Vector4(peak, peak, peak, 1f));
                renderer.SetPropertyBlock(_block);
            }

            if (_skin != null && _model.Skin?.Glow != null)
            {
                var (r, g, b) = _isOn ? Palette.SkinGlow(_model, _look, now) : (0f, 0f, 0f);

                _skin.GetPropertyBlock(_block);
                _block.SetVector(EmissionColor, new Vector4(r, g, b, 1f));
                _skin.SetPropertyBlock(_block);
            }

            for (var i = 0; i < _blobs.Length; i++)
            {
                var (at, size) = LavaMotion.Blob(i, now);

                _blobs[i].localPosition = new Vector3(at.X, at.Y, at.Z);
                _blobs[i].localScale = new Vector3(size.X, size.Y, size.Z);
            }

            LightRoom(now);
        }

        private void LightRoom(float now)
        {
            if (_light == null) return;

            var (r, g, b, level) = Palette.Room(_model, _look, now);
            var strength = _isOn && _look.LightsRoom ? _room.Intensity(_model.Power, level) : 0f;

            // A light that is off costs nothing.
            _light.enabled = strength > 0.01f;

            if (!_light.enabled) return;

            // The light's color is stored like a picked color, so the light is turned back into one.
            _light.color = new Color(r, g, b).gamma;
            _light.intensity = strength;
            _light.range = _room.Range;
        }
    }
}
