using System;
using ExiledToolkit.Lights;

namespace MoodLighting.Core;

/// <summary>
/// Paints a light's palette: a small picture with one dot for each bulb brightness, then one for each part color. The
/// model's corners point at the dots, so a new color or a twinkle only changes a few dots and never the mesh. All
/// pictures are 4 bytes a dot, red, green, blue and alpha.
/// </summary>
public static class Palette
{
    public const int Width = 64;

    /// <summary>How far a bulb's middle goes to white, and how much of its light is lost at its edges, on average.</summary>
    private const float WhiteShare = 0.24f;
    private const float FaceShare = 0.8f;

    /// <summary>Twinkle goes a little over full brightness.</summary>
    private const float MostLevel = 1.15f;

    public static int HeightOf(int dots) => Math.Max(1, (dots + Width - 1) / Width);

    /// <summary>The middle of each dot on the picture. A place between two dots blends them.</summary>
    public static float[] Uvs(float[] dots, int height)
    {
        var uvs = new float[dots.Length * 2];

        for (var i = 0; i < dots.Length; i++)
        {
            var row = MathF.Floor(dots[i] / Width);

            uvs[i * 2] = (dots[i] - row * Width + 0.5f) / Width;
            uvs[i * 2 + 1] = (row + 0.5f) / height;
        }

        return uvs;
    }

    public static byte[] Blank(LightModel model) => new byte[Width * HeightOf(model.Glows.Count + model.Parts.Count) * 4];

    /// <summary>The colors under the light: the parts, and what the bulbs look like when they are off.</summary>
    public static void Colors(LightModel model, LightLook look, byte[] into)
    {
        var at = 0;

        foreach (var glow in model.Glows)
        {
            if (glow.Alpha <= 0)
            {
                Put(into, ref at, (0, 0, 0), 0);

                continue;
            }

            var (r, g, b) = Linear(LightMotion.Color(look, model.Spread, model.Bulbs[glow.Bulb].Bulb, 0));

            Put(into, ref at, (Dull(r), Dull(g), Dull(b)), glow.Alpha);
        }

        foreach (var part in model.Parts)
        {
            var (r, g, b) = part.Id is { } id && look.Part(id) is { } color ? Linear(color) : (1f, 1f, 1f);

            Put(into, ref at, (r * part.Shade.R, g * part.Shade.G, b * part.Shade.B), part.Alpha);
        }
    }

    /// <summary>How each dot shines: metal in red, gloss in green, no shading in blue, the way the game's furniture has it.</summary>
    public static void Surface(LightModel model, byte[] into)
    {
        var at = 0;

        // Metal with no color of its own shows nothing, which is what the soft glow needs.
        foreach (var glow in model.Glows) PutPlain(into, ref at, glow.Alpha <= 0 ? 1 : 0, glow.Alpha <= 0 ? 0 : 0.6f, 1);

        foreach (var part in model.Parts) PutPlain(into, ref at, part.Metal, 1 - part.Rough, 1);
    }

    /// <summary>The light every dot gives off at a moment, as a share of <see cref="Peak"/>.</summary>
    public static void Glow(LightModel model, LightLook look, float time, byte[] into)
    {
        var peak = Peak(model, look);
        var at = 0;
        var last = -1;
        var level = 0f;
        var color = (R: 0f, G: 0f, B: 0f);

        // This runs many times a second for each moving piece. An index loop makes no garbage, and foreach over the list would.
        for (var i = 0; i < model.Glows.Count; i++)
        {
            var glow = model.Glows[i];

            // The dots of one bulb sit side by side, so its color is worked out once.
            if (glow.Bulb != last)
            {
                last = glow.Bulb;
                (level, color) = Bulb(model, look, glow.Bulb, time);
            }

            Put(into, ref at, Lit(color, level, glow, peak), 1);
        }
    }

    /// <summary>The color that goes over a skin's picture. White leaves the picture as it is.</summary>
    public static (float R, float G, float B) SkinTint(LightModel model, LightLook look) =>
        model.Skin?.Part is { } id && look.Part(id) is { } color ? Linear(color) : (1, 1, 1);

    /// <summary>The light a skin gives off, as a color to put on its picture.</summary>
    public static (float R, float G, float B) SkinGlow(LightModel model, LightLook look, float time)
    {
        if (model.Skin?.Glow is not { } glow) return (0, 0, 0);

        var (level, color) = Bulb(model, look, glow.Bulb, time);

        return Lit(color, level, glow, 1);
    }

    /// <summary>The brightest any dot of the piece can get with this look.</summary>
    public static float Peak(LightModel model, LightLook look)
    {
        var most = 0f;

        for (var i = 0; i < model.Glows.Count; i++)
        {
            var glow = model.Glows[i];

            most = Math.Max(most, glow.Gain * model.Bulbs[glow.Bulb].Power * Shown(glow));
        }

        return Math.Max(0.001f, most * MostLevel * look.Brightness / 100);
    }

    /// <summary>What the piece throws on the room: the middle of its bulbs' colors and of their brightness.</summary>
    public static (float R, float G, float B, float Level) Room(LightModel model, LightLook look, float time)
    {
        var (r, g, b, level) = (0f, 0f, 0f, 0f);

        for (var i = 0; i < model.Bulbs.Count; i++)
        {
            var (one, color) = Bulb(model, look, i, time);

            r += color.R * one;
            g += color.G * one;
            b += color.B * one;
            level += one / Math.Max(0.001f, model.Bulbs[i].Power);
        }

        var most = Math.Max(0.0001f, Math.Max(r, Math.Max(g, b)));

        return (r / most, g / most, b / most, model.Bulbs.Count == 0 ? 0 : level / model.Bulbs.Count);
    }

    public static (float R, float G, float B) Linear(Rgb color) => Linear((color.R / 255f, color.G / 255f, color.B / 255f));

    /// <summary>A stored color as light, which can be added and multiplied.</summary>
    private static (float R, float G, float B) Linear((float R, float G, float B) color) => (Linear(color.R), Linear(color.G), Linear(color.B));

    private static float Linear(float stored) => stored <= 0.04045f ? stored / 12.92f : MathF.Pow((stored + 0.055f) / 1.055f, 2.4f);

    /// <summary>Light as it is stored in a color picture.</summary>
    public static byte Stored(float light) => light <= 0 ? (byte)0 : light >= 1 ? (byte)255 : (byte)(StoredShare(light) * 255 + 0.5f);

    private static float StoredShare(float light) => light <= 0.0031308f ? light * 12.92f : 1.055f * MathF.Pow(light, 1 / 2.4f) - 0.055f;

    private static (float Level, (float R, float G, float B) Color) Bulb(LightModel model, LightLook look, int index, float time)
    {
        var (bulb, power) = model.Bulbs[index];

        return (LightMotion.Level(look, model.Spread, bulb, time) * power, Linear(LightMotion.Color(look, model.Spread, bulb, time)));
    }

    private static (float R, float G, float B) Lit((float R, float G, float B) color, float level, GlowPaint glow, float peak)
    {
        var white = glow.Hot * WhiteShare;
        var light = level * glow.Gain * Shown(glow) / peak;

        return ((color.R + (1 - color.R) * white) * light, (color.G + (1 - color.G) * white) * light, (color.B + (1 - color.B) * white) * light);
    }

    // Lit glass shows as much of its light as it does of itself. The soft glow is light and nothing else.
    private static float Shown(GlowPaint glow) => glow.Alpha > 0 ? FaceShare * glow.Alpha : 1;

    // A bulb that is off is a paler and darker version of its color.
    private static float Dull(float light) => (light + (0.75f - light) * 0.25f) * 0.75f;

    private static void Put(byte[] into, ref int at, (float R, float G, float B) light, float alpha)
    {
        into[at++] = Stored(light.R);
        into[at++] = Stored(light.G);
        into[at++] = Stored(light.B);
        into[at++] = Plain(alpha);
    }

    private static void PutPlain(byte[] into, ref int at, float r, float g, float b)
    {
        into[at++] = Plain(r);
        into[at++] = Plain(g);
        into[at++] = Plain(b);
        into[at++] = 255;
    }

    private static byte Plain(float share) => (byte)(Math.Clamp(share, 0f, 1f) * 255 + 0.5f);
}
