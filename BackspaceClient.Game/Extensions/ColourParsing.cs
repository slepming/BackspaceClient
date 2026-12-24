#nullable enable

using System.Reflection;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;

namespace BackspaceClient.Game.Extensions;

/// <summary>
/// Colour for each of the color names
/// </summary>
public static class AvatarColors
{
    public static ColourInfo Mint => ColourInfo.GradientHorizontal(Colour4.FromHex("#059669"), Colour4.FromHex("#10b981"));
    public static ColourInfo Sky => ColourInfo.GradientHorizontal(Colour4.FromHex("#3b82f6"), Colour4.FromHex("#6366f1"));
    public static ColourInfo Lavender => ColourInfo.GradientHorizontal(Colour4.FromHex("#a78bfa"), Colour4.FromHex("#c084fc"));
    public static ColourInfo Coral => ColourInfo.GradientHorizontal(Colour4.FromHex("#f97316"), Colour4.FromHex("#ef4444"));
    public static ColourInfo Rose => ColourInfo.GradientHorizontal(Colour4.FromHex("#f43f5e"), Colour4.FromHex("#ec4899"));
    public static ColourInfo Teal => ColourInfo.GradientHorizontal(Colour4.FromHex("#14b8a6"), Colour4.FromHex("#06b6d4"));
    public static ColourInfo Amber => ColourInfo.GradientHorizontal(Colour4.FromHex("#f59e0b"), Colour4.FromHex("#eab308"));
}

public static class ColourParsing
{
    public static ColourInfo Parse(string name)
    {
        var color_name = char.ToUpper(name[0]) + name[1..];
        var clr = typeof(AvatarColors).GetProperty(color_name, BindingFlags.Static | BindingFlags.Public)?.GetValue(null);

        return clr == null ? Colour4.White : (ColourInfo)clr;
    }
}
