using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using MoodLighting.Core;

namespace MoodLighting.Adapters;

/// <summary>
/// Puts each piece's icon where the game's web UI looks for pictures, next to the game's furniture icons. An icon is
/// written only when the file there is missing or differs, so a mod update brings its new icon.
/// </summary>
internal static class PieceIcon
{
    /// <summary>What the background writer has to say, held for the main thread: a worker never logs to the console.</summary>
    private static readonly ConcurrentQueue<string> Messages = new();

    /// <summary>Call on the main thread, since Unity gives the folder's path only there. The icons are written in the background.</summary>
    public static void Place()
    {
        var folder = Path.Combine(Application.streamingAssetsPath, "WebUI", PieceRows.WebIconFolder);

        Task.Run(() =>
        {
            foreach (var kind in PieceRows.All) Messages.Enqueue(Place(folder, kind));
        });
    }

    /// <summary>Call on the main thread: logs what the background writer has finished so far.</summary>
    public static void Report(Action<string> log)
    {
        while (Messages.TryDequeue(out var message)) log(message);
    }

    private static string Place(string folder, PieceKind kind)
    {
        try
        {
            var isNew = Write(folder, kind.IconFile, PieceModel.Resource(kind.IconFile));

            return $"the {kind.Name}'s icon is {(isNew ? "written" : "in place")}";
        }
        catch (Exception ex)
        {
            return $"the {kind.Name}'s icon could not be written, so it shows without one: {ex.Message}";
        }
    }

    /// <summary>Writes the file unless it already holds these bytes. Returns whether it wrote.</summary>
    private static bool Write(string folder, string name, byte[] bytes)
    {
        var file = Path.Combine(folder, name);

        if (File.Exists(file) && File.ReadAllBytes(file).SequenceEqual(bytes)) return false;

        Directory.CreateDirectory(folder);
        File.WriteAllBytes(file, bytes);

        return true;
    }
}
