using UnityEngine;

public class SeaMapData : MonoBehaviour
{
    public Location Sea;
    public bool FormatIsLandscape;

    private int rows = 40;
    private int cols = 30;

    [HideInInspector] private int[,] SeaGrid;
    [HideInInspector] private Location[,] LocationGrid;

    public void Start()
    {
        int r = FormatIsLandscape ? rows : cols;
        int c = FormatIsLandscape ? cols : rows;

        SeaGrid = new int[c, r];
        LocationGrid = new Location[c, r];

        for (int x = 0; x < c; x++)
        {
            for (int y = 0; y < r; y++)
            {
                SeaGrid[x, y] = 0;
                LocationGrid[x, y] = null;
            }
        }
    }

    public (bool, Location) GetSeaCell(int row, int col)
    {
        if (row >= 0 && row < SeaGrid.GetLength(1) && col >= 0 && col < SeaGrid.GetLength(0))
        {
            bool isWalkable = SeaGrid[col, row] > 0;
            Location loc = LocationGrid[col, row];
            return (isWalkable, loc);
        }
        else
        {
            return (false, null);
        }
    }
}
