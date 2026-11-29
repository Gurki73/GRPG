using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
public abstract class MapElement
{
    public int Freedom;
    public bool IsWalkable;
    public bool IsEmpty;
    public bool IsBuilding;
    public bool IsOccupied;

    // Connection flags
    public bool ConnectNorth;
    public bool ConnectSouth;
    public bool ConnectEast;
    public bool ConnectWest;

    public virtual bool IsEmergencyShelter => false;

    public int GetDegreeOfFreedom()
    {
        int freedom = 0;

        if (ConnectEast) freedom++;
        if (ConnectWest) freedom++;
        if (ConnectNorth) freedom++;
        if (ConnectSouth) freedom++;

        return freedom;
    }

    public bool ContainsDirection(Direction direction)
    {
        if (direction == Direction.West && ConnectWest) return true;
        if (direction == Direction.North && ConnectNorth) return true;
        if (direction == Direction.East && ConnectEast) return true;
        if (direction == Direction.South && ConnectSouth) return true;

        return false;
    }

    public List<Direction> GetTrueDirections()
    {
        List<Direction> trueDirections = new List<Direction>();

        if (ConnectEast) trueDirections.Add(Direction.East);
        if (ConnectWest) trueDirections.Add(Direction.West);
        if (ConnectNorth) trueDirections.Add(Direction.North);
        if (ConnectSouth) trueDirections.Add(Direction.South);

        return trueDirections;
    }

    public virtual void ReduceFreedom(Direction cancel)
    {
        switch (cancel)
        {
            case Direction.North:
                ConnectNorth = false;
                break;
            case Direction.East:
                ConnectEast = false;
                break;
            case Direction.West:
                ConnectWest = false;
                break;
            case Direction.South:
                ConnectSouth = false;
                break;
        }
    }

    public int GetDefaultFreedom()
    {
        return Freedom;
    }

    public void AsStreet()
    {
        IsWalkable = true;
        IsEmpty = false;
        IsBuilding = false;
        IsOccupied = true;
        Freedom = GetDegreeOfFreedom();
    }
}

public class StreetBuildingTile : MapElement
{
    public bool West;
    public bool North;
    public bool East;
    public bool South;
    public new int Freedom = 3;
    public new bool IsWalkable = false;
    public new bool IsBuilding = true;
    public new bool IsOccupied = false;
    public new bool IsEmpty = false;

    public StreetBuildingTile(bool west, bool north, bool east, bool south)
    {
        West = west;
        North = north;
        East = east;
        South = south;
    }

}
public class BuildingTile : MapElement
{
    public bool West;
    public bool North;
    public bool East;
    public bool South;
    public new int Freedom = 3;
    public new bool IsWalkable = false;
    public new bool IsBuilding = true;
    public new bool IsOccupied = false;
    public new bool IsEmpty = false;

    public BuildingTile(bool west, bool north, bool east, bool south)
    {
        West = west;
        North = north;
        East = east;
        South = south;
    }

}

public class OccupiedBuildingTile : BuildingTile
{
    public OccupiedBuildingTile(bool west, bool north, bool east, bool south) : base(west, north, east, south)
    {
        IsOccupied = true;
    }
}

public class TestTile : MapElement
{

}
public class SandTile : MapElement
{

}
public class WetBeachTile : SandTile
{

}
public class AirportTile : OccupiedBuildingTile
{
    public AirportTile() : base(false, false, false, false)
    {
    }
}
public class HabourTile : OccupiedBuildingTile
{
    public HabourTile() : base(false, false, false, false)
    {
    }
}

public class OceanTile : MapElement
{

}

public class RiverTile : MapElement
{

}

public class PondTile : MapElement
{

}

public class FrozenPondTile : PondTile
{

}

public class StreetTile : MapElement
{
    public StreetTile()
    {
        ConnectEast = false;
        ConnectNorth = false;
        ConnectSouth = false;
        ConnectWest = false;
        AsStreet();
    }
}

public class BridgeTile : StreetTile
{
    public override bool IsEmergencyShelter => true;
}

public class BorderControlTile : OccupiedBuildingTile
{
    public BorderControlTile() : base(false, false, false, false)
    {
    }
}

//     S T R A I G H T S
public class Street_NS : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_NS(int p)
    {
        parent = p;
        ConnectEast = false;
        ConnectNorth = true;
        ConnectSouth = true;
        ConnectWest = false;
        AsStreet();
    }
}
public class Street_WE : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_WE(int p)
    {
        parent = p;
        ConnectEast = true;
        ConnectNorth = false;
        ConnectSouth = false;
        ConnectWest = true;
        AsStreet();
    }
}

//     C U R V E S 
public class Street_WN : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_WN(int p)
    {
        parent = p;
        ConnectEast = false;
        ConnectNorth = true;
        ConnectSouth = false;
        ConnectWest = true;
        AsStreet();
    }
}
public class Street_NE : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_NE(int p)
    {
        parent = p;
        ConnectEast = false;
        ConnectNorth = true;
        ConnectSouth = false;
        ConnectWest = true;
        AsStreet();
    }
}
public class Street_ES : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_ES(int p)
    {
        parent = p;
        ConnectEast = true;
        ConnectNorth = false;
        ConnectSouth = true;
        ConnectWest = false;
        AsStreet();
    }
}
public class Street_SW : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_SW(int p)
    {
        parent = p;
        ConnectEast = false;
        ConnectNorth = false;
        ConnectSouth = true;
        ConnectWest = true;
        AsStreet();
    }
}
//     T - S E C T I O N S
public class Street_WNE : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_WNE(int p)
    {
        parent = p;
        ConnectEast = true;
        ConnectNorth = true;
        ConnectSouth = false;
        ConnectWest = true;
        AsStreet();
    }
}
public class Street_NES : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_NES(int p)
    {
        parent = p;
        ConnectEast = true;
        ConnectNorth = true;
        ConnectSouth = true;
        ConnectWest = false;
        AsStreet();
    }
}
public class Street_ESW : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_ESW(int p)
    {
        parent = p;
        ConnectEast = true;
        ConnectNorth = false;
        ConnectSouth = true;
        ConnectWest = true;
        AsStreet();
    }
}
public class Street_SWN : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_SWN(int p)
    {
        parent = p;
        ConnectEast = false;
        ConnectNorth = true;
        ConnectSouth = true;
        ConnectWest = true;
        AsStreet();
    }
}
//     I N T E R S E C T I O N
public class Street_WNES : MapElement
{
    private int parent;
    public int GetParent() { return parent; }
    public Street_WNES(int p)
    {
        parent = p;
        ConnectEast = true;
        ConnectNorth = true;
        ConnectSouth = true;
        ConnectWest = true;
        AsStreet();
    }
}
public class Street
{
    public int parent;
    public MapPoint StartPoint { get; private set; }
    public MapPoint EndPoint { get; private set; }
    private List<Street> Branches;
    private List<int> Connections;
    private bool isReachable = false;
    private int DegreeOfFreedom = 2;

    public Street(int parent) : this(new MapPoint(), new MapPoint(), parent)
    {
    }

    public Street(MapPoint startPoint, MapPoint endPoint, int parent) : this(startPoint, parent)
    {
        EndPoint = endPoint;
    }

    public Street(MapPoint startPoint, int parent)
    {
        this.parent = parent;
        Branches = new List<Street>();
        Connections = new List<int>();
        StartPoint = startPoint;
        EndPoint = new MapPoint { x = -666, y = -666, lastDirection = Direction.None };
    }

    public void AddConnection(int streetIndex)
    {
        Connections.Add(streetIndex);
    }

    public int[] GetConnections()
    {
        return Connections.ToArray();
    }

    public bool IsConnectedTo(int index)
    {
        if (Connections == null) Connections = new List<int>();
        foreach (int i in Connections)
        {
            if (i == index) return true;
        }
        return false;
    }

    public bool CheckReachability()
    {
        return isReachable;
    }

    public void SetReachable()
    {
        isReachable = true;
    }

    public int GetDegreeOfFreedom()
    {
        return DegreeOfFreedom;
    }

    public void DecreaseDegreeOfFreedom(int malus)
    {
        DegreeOfFreedom -= malus;
    }

    public void IncreaseDegreeOfFreedom(int bonus)
    {
        DegreeOfFreedom += bonus;
    }

    public void SetEndpoint(MapPoint endPoint)
    {
        EndPoint = endPoint;
    }
    public void AddChildStreet(Street child)
    {
        Branches.Add(child);
    }
    public Street[] GetChildren()
    {
        return Branches.ToArray();
    }
}

public class Intersection : MapElement
{
    public bool West;
    public bool North;
    public bool East;
    public bool South;
    public new int Freedom = 3;
    public new bool IsWalkable = false;
    public new bool IsBuilding = true;
    public new bool IsOccupied = false;
    public new bool IsEmpty = false;
    public List<Street> Streets { get; private set; }

    public Intersection(bool west, bool north, bool east, bool south)
    {
        West = west;
        North = north;
        East = east;
        South = south;
    }
}


public class EmptyTile : MapElement
{
    public new int Freedom = -1;
    public new bool IsWalkable = false;
    public new bool IsBuilding = false;
    public new bool IsOccupied = false;
    public new bool IsEmpty = true;
}

public static class PondShapes
{
    public static List<int[,]> Shapes = new List<int[,]>
    {
        new int[,] // I shape
        {
            { 2,2 },
            { 1,1 },

            { 1,1 },
            { 1,1 },

            { 1,1 },
            { 2,2 }
        },
        new int[,] // I shape
        {
            { 2,1,  1,1, 1,2 },
            { 2,1,  1,1, 1,2 }
        },
        new int[,] // O shape
        {
            { 2,1, 1,2 },
            { 1,1, 1,1 },
            { 1,1, 1,1 },
            { 2,1,  1,2 }
        },
        new int[,] // T shape
        {
            { 0,0, 1,1, 0,0 },
            { 0,2, 1,1, 2,1 },
            { 1,1, 1,1, 1,1,},
            { 2,1, 1,1, 1,2 }
        },
        new int[,] // T shape
        {
            { 2,1, 0,0 },
            { 1,1, 2,0 },
            { 1,1, 1,1 },
            { 1,1, 1,1 },
            { 1,1, 2,0 },
            { 2,1, 0,0 },
        },
        new int[,] // T shape
        {
            { 2,1, 1,1, 1,2 },
            { 1,1, 1,1, 1,1 },
            { 0,2, 1,1, 2,0,},
            { 0,0, 1,1, 0,0 }
        },
        new int[,] // T shape
        {
            { 0,0, 1,2 },
            { 0,2, 1,1 },
            { 1,1, 1,1 },
            { 1,1, 1,1 },
            { 0,2, 1,1 },
            { 0,0, 1,2 },
        },
        new int[,] // L shape
        {
            { 1,1, 0,0, 0,0 },
            { 1,1, 2,0, 0,0 },
            { 1,1, 1,1, 1,1 },
            { 2,1, 1,1, 1,2 }
        },
        new int[,] // L shape
        {
            { 0,0, 0,0, 1,1 },
            { 0,0, 0,2, 1,1 },
            { 1,1, 1,1, 1,1 },
            { 2,1, 1,1, 1,2 }
        },
         new int[,] // L shape
        {
            { 2,1, 1,1, 1,2 },
            { 1,1, 1,1, 1,1 },
            { 1,1, 2,0, 0,0 },
            { 1,1, 0,0, 0,0 }
        },
        new int[,] // L shape
        {
            { 2,1, 1,1, 1,2 },
            { 1,1, 1,1, 1,1 },
            { 0,0, 0,2, 1,1 },
            { 0,0, 0,0, 1,1 }
        },
        new int[,] // L shape
        {
            { 2,1, 1,1 },
            { 1,1, 1,1 },
            { 1,1, 2,0 },
            { 1,1, 0,0 },
            { 1,1, 0,0 },
            { 2,1, 0,0 }
        },
        new int[,] // L shape
        {
            { 1,1, 1,2 },
            { 1,1, 1,1 },
            { 0,2, 1,1 },
            { 0,0, 1,1 },
            { 0,0, 1,1 },
            { 0,0, 1,2 }
        },
        new int[,] // L shape
        {
            { 2,1, 0,0 },
            { 1,1, 0,0 },
            { 1,1, 0,0 },
            { 1,1, 2,0 },
            { 1,1, 1,1 },
            { 2,1, 1,1 }
        },
        new int[,] // L shape
        {
            { 0,0, 1,2 },
            { 0,0, 1,1 },
            { 0,0, 1,1 },
            { 0,2, 1,1 },
            { 1,1, 1,1 },
            { 1,1, 1,2 }
        },
        new int[,] // S shape
        {
            { 0,0, 1,2 },
            { 0,2, 1,1 },
            { 1,1, 1,1 },
            { 1,1, 1,1 },
            { 1,1, 2,0 },
            { 2,1, 0,0 }
        },
        new int[,] // S shape
        {
            { 2,1, 1,1, 0,0 },
            { 1,1, 1,1, 2,0 },
            { 0,2, 1,1, 1,1 },
            { 0,0, 1,1, 1,2 },
        },
        new int[,] // S shape
        {
            { 2,1, 0,0 },
            { 1,1, 2,0 },
            { 1,1, 1,1 },
            { 1,1, 1,1 },
            { 0,2, 1,1 },
            { 0,0, 1,2 }
        },
        new int[,] // S shape
        {
            { 0,0, 1,1, 1,2 },
            { 0,2, 1,1, 1,1 },
            { 1,1, 1,1, 2,0 },
            { 2,1, 1,1, 0,0 },
        },
    };

    public static int[,] GetRandomPond()
    {
        return Shapes[UnityEngine.Random.Range(0, Shapes.Count)];
    }
}
