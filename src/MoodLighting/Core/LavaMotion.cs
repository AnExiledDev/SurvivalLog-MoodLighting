using System;

namespace MoodLighting.Core;

/// <summary>Where each blob in the lava lamp is, and how it stretches, at a moment. Meters from the lamp's foot.</summary>
public static class LavaMotion
{
    public static ((float X, float Y, float Z) At, (float X, float Y, float Z) Size) Blob(int number, float time)
    {
        var height = 0.5 - 0.5 * Math.Cos(time * (0.16 + 0.035 * (number % 4)) + number * 2.2);

        // The glass gets narrower towards the top.
        var room = 0.075 + (0.018 - 0.075) * height;
        var size = (0.5 + 0.6 * Hash(number + 3)) * (1 - 0.35 * height);
        var stretch = 1 + 0.35 * Math.Sin(time * 0.5 + number);
        var turn = number * 2.4 + time * 0.1;
        var wide = (float)(size / Math.Sqrt(stretch));

        return (((float)(Math.Cos(turn) * room), (float)(0.42 + height * 0.56), (float)(Math.Sin(turn) * room)), (wide, (float)(size * stretch), wide));
    }

    private static double Hash(double number)
    {
        var value = Math.Sin(number * 127.1) * 43758.5453;

        return value - Math.Floor(value);
    }
}
