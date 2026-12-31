namespace MoodLighting.Core;

/// <summary>The player's settings for the light every piece throws on the room.</summary>
/// <param name="IsOn">Off, the pieces only glow.</param>
/// <param name="Strength">Percent of the normal strength.</param>
/// <param name="Range">How far the light reaches, in meters.</param>
public sealed record RoomLight(bool IsOn, int Strength, float Range)
{
    public static readonly RoomLight Default = new(true, 100, 7);

    /// <summary>Brings a piece's strength in its model file to the game's scale, where a wall light is about 2.</summary>
    private const float Scale = 0.9f;

    public float Intensity(float power, float level) => IsOn ? power * level * Scale * Strength / 100 : 0;
}
