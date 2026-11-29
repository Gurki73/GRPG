using UnityEngine;
public enum ColorRange
{
    FullSpectrum,
    SkinColor,
    LightColor,
    RandomColor,
    EnemyNightColor,
    PlayerNightColor
}
public static class ColorManager
{
    public static readonly Color NightColor_Background = new Color(1f / 255f, 22f / 255f, 30f / 255f);
    public static readonly Color NightColor_Middleground = new Color(18f / 255f, 69f / 255f, 89f / 255f);
    public static readonly Color NightColor_Foreground = new Color(18f / 255f, 69f / 255f, 89f / 255f, 0.2f);

    public static readonly Color SunriseColor_Background = new Color(243f / 255f, 114f / 255f, 44f / 255f);
    public static readonly Color SunriseColor_Middleground = new Color(248f / 255f, 150f / 255f, 30f / 255f);
    public static readonly Color SunriseColor_Foreground = new Color(248f / 255f, 150f / 255f, 30f / 255f, 0.2f);

    public static readonly Color DaylightColor_Background = Color.white;
    public static readonly Color DaylightColor_Middleground = Color.white;
    public static readonly Color DaylightColor_Foreground = Color.white; // Since it's white, no need to lighten

    public static readonly Color SunsetColor_Background = new Color(124f / 255f, 31f / 255f, 62f / 255f);
    public static readonly Color SunsetColor_Middleground = new Color(170f / 255f, 31f / 255f, 77f / 255f);
    public static readonly Color SunsetColor_Foreground = new Color(170f / 255f, 31f / 255f, 77f / 255f, 0.2f);

    public static readonly Color EveningColor_Background = new Color(12f / 255f, 24f / 255f, 33f / 255f);
    public static readonly Color EveningColor_Middleground = new Color(27f / 255f, 42f / 255f, 65f / 255f);
    public static readonly Color EveningColor_Foreground = new Color(27f / 255f, 42f / 255f, 65f / 255f, 0.2f);

    public static readonly Color NightColor_Player = new Color(12f / 255f, 24f / 255f, 33f / 255f);
    public static readonly Color NightColor_Enemy = new Color(27f / 255f, 42f / 255f, 65f / 255f);

    public static Color GetRandomColor(ColorRange colorRange)
    {
        switch (colorRange)
        {
            case ColorRange.FullSpectrum:
                return Random.ColorHSV();
            case ColorRange.SkinColor:
                return new Color(Random.Range(0.8f, 1f), Random.Range(0.5f, 0.9f), Random.Range(0.3f, 0.7f));
            case ColorRange.LightColor:
                return new Color(Random.Range(0.7f, 1f), Random.Range(0.7f, 1f), Random.Range(0.7f, 1f));
            case ColorRange.PlayerNightColor:
                return new Color(Random.Range(0.7f, 1f), Random.Range(0.7f, 1f), Random.Range(0.7f, 1f));
            case ColorRange.EnemyNightColor:
                return new Color(Random.Range(0.7f, 1f), Random.Range(0.7f, 1f), Random.Range(0.7f, 1f));
            case ColorRange.RandomColor:
            default:
                return new Color(Random.value, Random.value, Random.value);
        }
    }
}