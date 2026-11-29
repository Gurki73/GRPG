using System.Text;

public class CityGenerationStats
{
    // Grid (filled by CityGenerator)
    public int Rows;
    public int Cols;
    public int TotalGridCells => Rows * Cols;

    // Cell census (filled by CityMap.FillCellStats)
    public int CellEmptyLand = -1;
    public int CellBuilding = -1;
    public int CellStreet = -1;
    public int CellWater = -1;
    public int CellSand = -1;
    public int CellSpecialExit = -1;
    public int CellBorderCross = -1;
    public int CellOther = -1;

    // Derived
    public int ValidBuildingCells => (CellEmptyLand < 0 || CellBuilding < 0)
        ? -1
        : CellEmptyLand + CellBuilding;
    public int EmptyValidLand => (CellEmptyLand < 0) ? -1 : CellEmptyLand;

    // Object census (filled by CityBuilder.EmitObjectStats)
    public int BuildingObjects = -1;
    public int BuiltCells = -1;
    public int FillerObjects = -1;   // honest: 0 when not wired
    public int DecorObjects = -1;
    public int ExitObjects = -1;

    // Generation meta (filled by CityGenerator)
    public int Attempts;
    public int Seed;
    public string LocationId = "?";

    public string ToLogLine()
    {
        var sb = new StringBuilder(384);
        sb.Append("[city-stats] ")
          .Append("loc=").Append(LocationId).Append(' ')
          .Append("seed=").Append(Seed).Append(' ')
          .Append("attempts=").Append(Attempts).Append(' ')
          .Append("rows=").Append(Rows).Append(' ')
          .Append("cols=").Append(Cols).Append(' ')
          .Append("cells=").Append(TotalGridCells).Append(' ')
          .Append("emptyLand=").Append(Fmt(CellEmptyLand)).Append(' ')
          .Append("emptyValidLand=").Append(Fmt(EmptyValidLand)).Append(' ')
          .Append("buildingCells=").Append(Fmt(CellBuilding)).Append(' ')
          .Append("validCells=").Append(Fmt(ValidBuildingCells)).Append(' ')
          .Append("streetCells=").Append(Fmt(CellStreet)).Append(' ')
          .Append("waterCells=").Append(Fmt(CellWater)).Append(' ')
          .Append("sandCells=").Append(Fmt(CellSand)).Append(' ')
          .Append("specialCells=").Append(Fmt(CellSpecialExit)).Append(' ')
          .Append("borderCells=").Append(Fmt(CellBorderCross)).Append(' ')
          .Append("otherCells=").Append(Fmt(CellOther)).Append(' ')
          .Append("buildObjs=").Append(Fmt(BuildingObjects)).Append(' ')
          .Append("builtCells=").Append(Fmt(BuiltCells)).Append(' ')
          .Append("fillerObjs=").Append(Fmt(FillerObjects)).Append(' ')
          .Append("decorObjs=").Append(Fmt(DecorObjects)).Append(' ')
          .Append("exits=").Append(Fmt(ExitObjects));
        return sb.ToString();
    }

    private static string Fmt(int v) => v < 0 ? "n/a" : v.ToString();
}
