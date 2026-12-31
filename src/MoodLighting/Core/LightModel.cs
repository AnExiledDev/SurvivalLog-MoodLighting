using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using ExiledToolkit.Lights;

namespace MoodLighting.Core;

/// <summary>What one mesh of a light is made of.</summary>
public enum MeshKind
{
    /// <summary>Cords, frames and bulbs.</summary>
    Solid,

    /// <summary>Glass and the soft glow around a bulb, both see-through.</summary>
    Clear,

    /// <summary>A part with its own picture: bark, photos, the moon, paper.</summary>
    Skin,

    /// <summary>One blob of the lava lamp, drawn once for each blob.</summary>
    Mover,
}

/// <summary>One mesh of a light. Every corner has a place on the palette or, on a skin, on its picture.</summary>
public sealed record LightMesh(MeshKind Kind, float[] Positions, float[] Normals, float[] Uvs, int[] Triangles)
{
    public int VertexCount => Positions.Length / 3;
}

/// <summary>One color of the piece that does not light up.</summary>
/// <param name="Id">The part the player colors, or null for a fixed color.</param>
/// <param name="Shade">The fixed color, or how much of the part's color shows, in linear light.</param>
public sealed record PartPaint(string? Id, (float R, float G, float B) Shade, float Metal, float Rough, float Alpha);

/// <summary>One brightness of one bulb. Alpha is 1 for a bulb, less for lit glass, and 0 for the soft glow around it.</summary>
public readonly record struct GlowPaint(int Bulb, float Gain, float Hot, float Alpha);

/// <summary>The picture on a skin mesh, the part whose color goes over it and, when it lights up, the bulb behind it.</summary>
public sealed record SkinPaint(string Picture, string? Part, GlowPaint? Glow);

/// <summary>
/// A light's model, read from the .lightmesh file in the DLL. The file is gzipped: a line of JSON, padded to 4 bytes,
/// then each mesh as positions, normals (a byte an axis), places on the palette, and triangles.
/// </summary>
public sealed class LightModel
{
    private LightModel(string name, IReadOnlyList<LightMesh> meshes, IReadOnlyList<GlowPaint> glows, IReadOnlyList<PartPaint> parts, IReadOnlyList<(Bulb Bulb, float Power)> bulbs, LightSpread spread, SkinPaint? skin, (float X, float Y, float Z) lamp, float power, int movers)
    {
        Name = name;
        Meshes = meshes;
        Glows = glows;
        Parts = parts;
        Bulbs = bulbs;
        Spread = spread;
        Skin = skin;
        Lamp = lamp;
        Power = power;
        Movers = movers;
    }

    public string Name { get; }

    public IReadOnlyList<LightMesh> Meshes { get; }

    public IReadOnlyList<GlowPaint> Glows { get; }

    public IReadOnlyList<PartPaint> Parts { get; }

    public IReadOnlyList<(Bulb Bulb, float Power)> Bulbs { get; }

    public LightSpread Spread { get; }

    public SkinPaint? Skin { get; }

    /// <summary>Where the light that lights the room sits.</summary>
    public (float X, float Y, float Z) Lamp { get; }

    /// <summary>How strong that light is next to the others.</summary>
    public float Power { get; }

    /// <summary>How many times the mover mesh is drawn.</summary>
    public int Movers { get; }

    public int TriangleCount => Meshes.Sum(mesh => mesh.Triangles.Length / 3 * (mesh.Kind == MeshKind.Mover ? Movers : 1));

    public static LightModel Read(byte[] file)
    {
        using var packed = new GZipStream(new MemoryStream(file), CompressionMode.Decompress);
        using var open = new MemoryStream();

        packed.CopyTo(open);

        var bytes = open.ToArray();
        var line = Array.IndexOf(bytes, (byte)'\n');

        if (line < 0) throw new InvalidDataException("the model has no head");

        using var json = JsonDocument.Parse(Encoding.UTF8.GetString(bytes, 0, line));
        var head = json.RootElement;
        var glows = head.GetProperty("glows").EnumerateArray().Select(glow => new GlowPaint(glow[0].GetInt32(), glow[1].GetSingle(), glow[2].GetSingle(), glow[3].GetSingle())).ToArray();
        var parts = head.GetProperty("parts").EnumerateArray().Select(Part).ToArray();
        var bulbs = head.GetProperty("bulbs").EnumerateArray().Select(bulb => (new Bulb(bulb[0].GetInt32(), bulb[1].GetSingle(), bulb[2].GetInt32()), bulb[3].GetSingle())).ToArray();
        var at = (line + 4) / 4 * 4;
        var height = Palette.HeightOf(glows.Length + parts.Length);
        var meshes = head.GetProperty("meshes").EnumerateArray().Select(mesh => ReadMesh(bytes, ref at, mesh, height)).ToList();

        if (at != bytes.Length) throw new InvalidDataException($"the model has {bytes.Length - at} bytes left over");

        var lamp = head.GetProperty("lamp");

        return new LightModel(
            head.GetProperty("name").GetString() ?? "",
            meshes,
            glows,
            parts,
            bulbs,
            new LightSpread(head.GetProperty("blends").GetBoolean(), head.GetProperty("repeat").GetSingle()),
            SkinOf(head),
            (lamp[0].GetSingle(), lamp[1].GetSingle(), lamp[2].GetSingle()),
            head.GetProperty("power").GetSingle(),
            head.GetProperty("movers").GetInt32());
    }

    /// <summary>The box around everything but the soft glow, which spreads past the piece. The lava stays inside its glass.</summary>
    public ((float X, float Y, float Z) Min, (float X, float Y, float Z) Max) Bounds()
    {
        var min = (X: float.MaxValue, Y: float.MaxValue, Z: float.MaxValue);
        var max = (X: float.MinValue, Y: float.MinValue, Z: float.MinValue);

        foreach (var mesh in Meshes.Where(mesh => mesh.Kind is MeshKind.Solid or MeshKind.Skin))
            for (var i = 0; i < mesh.Positions.Length; i += 3)
            {
                var (x, y, z) = (mesh.Positions[i], mesh.Positions[i + 1], mesh.Positions[i + 2]);

                min = (Math.Min(min.X, x), Math.Min(min.Y, y), Math.Min(min.Z, z));
                max = (Math.Max(max.X, x), Math.Max(max.Y, y), Math.Max(max.Z, z));
            }

        return (min, max);
    }

    private static PartPaint Part(JsonElement part)
    {
        var color = part.GetProperty("c").GetString() ?? "";
        var (id, shade) = color.StartsWith('#') ? (null, Palette.Linear(Rgb.Parse(color) ?? throw new InvalidDataException($"{color} is not a color"))) : Shaded(color);

        return new PartPaint(id, shade, part.GetProperty("m").GetSingle(), part.GetProperty("r").GetSingle(), part.GetProperty("a").GetSingle());
    }

    // "body" is the part's own color, and "body:0.5,0.5,0.5" half of it.
    private static (string? Id, (float, float, float) Shade) Shaded(string color)
    {
        var at = color.IndexOf(':');

        if (at < 0) return (color, (1f, 1f, 1f));

        var shade = color[(at + 1)..].Split(',').Select(part => float.Parse(part, System.Globalization.CultureInfo.InvariantCulture)).ToArray();

        return (color[..at], (shade[0], shade[1], shade[2]));
    }

    private static SkinPaint? SkinOf(JsonElement head)
    {
        if (head.GetProperty("skin").GetString() is not { } picture) return null;

        var glow = head.GetProperty("skinGlow");

        return new SkinPaint($"Skin_{picture}.png", head.TryGetProperty("skinPart", out var part) ? part.GetString() : null, glow.ValueKind == JsonValueKind.Null ? null : new GlowPaint(glow.GetProperty("bulb").GetInt32(), glow.GetProperty("gain").GetSingle(), glow.GetProperty("hot").GetSingle(), 1));
    }

    private static LightMesh ReadMesh(byte[] bytes, ref int at, JsonElement head, int height)
    {
        var kind = Enum.Parse<MeshKind>(head.GetProperty("kind").GetString() ?? "", ignoreCase: true);
        var count = head.GetProperty("v").GetInt32();
        var positions = Take<float>(bytes, ref at, count * 3);
        var small = Take<sbyte>(bytes, ref at, count * 4);
        var normals = new float[count * 3];

        for (var i = 0; i < count; i++)
        for (var axis = 0; axis < 3; axis++)
            normals[i * 3 + axis] = small[i * 4 + axis] / 127f;

        var uvs = kind == MeshKind.Skin ? Take<float>(bytes, ref at, count * 2) : Palette.Uvs(Take<float>(bytes, ref at, count), height);

        return new LightMesh(kind, positions, normals, uvs, Take<int>(bytes, ref at, head.GetProperty("i").GetInt32()));
    }

    private static T[] Take<T>(byte[] bytes, ref int at, int count) where T : struct
    {
        var size = count * Marshal.SizeOf<T>();
        var values = MemoryMarshal.Cast<byte, T>(bytes.AsSpan(at, size)).ToArray();

        at += size;

        return values;
    }
}
