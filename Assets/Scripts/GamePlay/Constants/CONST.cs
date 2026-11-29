using UnityEngine;

public static class CONST
{
    public const float PATH_TOP_Y = 0.35f;
    public const float PATH_HEIGHT = 1.0f;
    public const float TASKBAR_HEIGHT = 0.15f;
    public static float ScreenHeight => Camera.main.orthographicSize * 2.0f;

    public static float GetTaskbarHeight()
    {
        return TASKBAR_HEIGHT * ScreenHeight;
    }

    public static float GetBackground_Height_AsFraction(bool includeTaskBar, bool isSplitScreen, bool bottomWanted)
    {
        return GetBackground_Height(includeTaskBar, isSplitScreen, bottomWanted) / ScreenHeight;

    }
    public static float GetBackground_Height(bool includeTaskBar, bool isSplitScreen, bool bottomWanted)
    {
        float task = GetTaskbarHeight();
        if (bottomWanted)
        {
            float bottom = ScreenHeight - GetBackground_Height(includeTaskBar, isSplitScreen, false) - (2.0f * PATH_HEIGHT);
            return includeTaskBar ? bottom - task : bottom;
        }
        if (isSplitScreen) return (ScreenHeight * PATH_TOP_Y) - (0.5f * PATH_HEIGHT);
        if (includeTaskBar) return ScreenHeight - PATH_HEIGHT - task;
        return ScreenHeight - PATH_HEIGHT;
    }
    public static float GetBackground_Y(bool includeTaskBar, bool isSplitscreen, bool bottomWanted)
    {
        float top = GetBackground_Height(includeTaskBar, isSplitscreen, false);
        float task = GetTaskbarHeight();
        float bottom = GetBackground_Height(includeTaskBar, isSplitscreen, true);

        return bottomWanted ? 0.5f * top : top + PATH_HEIGHT + (0.5f * bottom);
    }
}


