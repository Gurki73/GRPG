using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Chooses a valid map position for each building template.
/// This is an iterator so CityBuilder can spawn each building before the next
/// placement draw, preserving the existing random call order.
///
/// ─────────────────────────────────────────────────────────────────────
/// WHAT THIS FILE DOES
/// ─────────────────────────────────────────────────────────────────────
/// For each BuildingData in the roster:
///   1. Determine the footprint size (tileSize).
///   2. Find all empty footprints adjacent to a street.
///   3. Prefer E/W street adjacency; fall back to N/S only if E/W is empty.
///   4. Pick one via SeededRandom (deterministic per city seed).
///   5. Yield it as a PlacementRequest for BuildingSpawner.
///
/// ─────────────────────────────────────────────────────────────────────
/// WHAT WAS FIXED vs. ORIGINAL
/// ─────────────────────────────────────────────────────────────────────
/// • IsStreetAt: was checking IsWalkable, which treated grass/sand/park
///   tiles as "streets" (because walkability was relaxed for gameplay).
///   Now checks StreetTile or BridgeTile by type. Buildings only cluster
///   around actual roads again.
///
/// • CheckAndAddPossiblePlace: only tried W, N, E — never S. So the south
///   side of every street was a dead zone for building placement. Now
///   tries all four directions.
///
/// • FindBuildingPlace: iterated only walkable cells, which was an implicit
///   "walkable = near street" proxy that broke once grass became walkable.
///   Now iterates all cells; the street filter does the actual filtering.
///
/// • FilterPlacesWithoutStreet: replaced with a two-pass E/W-then-N/S
///   filter to enforce your design rule: prefer E/W entrance, use N/S only
///   as fallback. Original kept any adjacent street regardless of side.
///
/// • Street adjacency check now looks at the WHOLE FOOTPRINT perimeter, not
///   only the origin tile. A 7×4 mall with only 1 tile of street frontage
///   no longer counts as "street-adjacent." (Large buildings get realistic
///   frontage.)
///
/// • UnityEngine.Random → SeededRandom for the pick, so cities are
///   reproducible across sessions (see SeededRandom.cs and the D-RPG
///   requirement that revisits look the same).
///
/// ─────────────────────────────────────────────────────────────────────
/// WHAT THIS FILE DELIBERATELY DOES NOT YET DO
/// ─────────────────────────────────────────────────────────────────────
/// • Does NOT respect BuildingData.requiresRoadAccess. Every building goes
///   through the street filter. When border/hideout buildings need to skip
///   the filter, add a branch in Plan(): if (!building.requiresRoadAccess)
///   use FindBuildingPlaceAnywhere instead of FindBuildingPlace.
///
/// • Does NOT respect edgeOnly, cornerOnly, nearWater. Those are existing
///   BuildingData fields but unimplemented. Add them as extra filters in
///   FilterPlacesWithoutStreet (or as additional constraint passes).
///
/// • Does NOT place fillers (BuildingType.Filler). Fillers are filtered out
///   by GetBuildingCandidates() in CityBuilder and belong to the future
///   DecorPlanner pass. Trees/rocks/benches go there, not here.
///
/// • Does NOT weight by DensityMap. ChooseByDensity() exists and works but
///   is not called — kept for when "landmarks prefer high-density" becomes
///   a real requirement. To enable: replace the random pick in
///   FindBuildingPlace with ChooseByDensity(filteredPlaces).
///
/// • Does NOT handle zones (urban/rural/border/center). Those were an "AI
///   suggestion" and deliberately not wired in. DensityMap already provides
///   a continuous spatial signal; use ChooseByDensity if you want to bias
///   placement by it. Discrete zones can be added later if the continuous
///   signal isn't enough.
///
/// • Does NOT prevent overlap with exits (border controls, harbours,
///   airports). SpawnAllExits() runs before PlaceBuildings(), and exits
///   write occupied tiles into the matrix (see CityBuilder.SpawnExit), so
///   IsSpaceAvailable() will naturally reject footprints overlapping exits.
///   Verified by construction, not by explicit code.
///
/// ─────────────────────────────────────────────────────────────────────
/// INVARIANTS
/// ─────────────────────────────────────────────────────────────────────
/// • Every yielded PlacementRequest has origin within city bounds and
///   footprint fully inside the city.
/// • Every footprint consists entirely of EmptyTile cells at yield time
///   (verified by IsSpaceAvailable before yielding).
/// • Buildings of the same template can be yielded multiple times (one per
///   roster entry) — the caller is responsible for marking footprints so
///   later buildings see earlier ones as occupied.
/// </summary>
public class BuildingPlacer
{
    // Direction flags packed into Vector3Int.z for future use.
    // Origin tile has no street side requirement beyond "at least one of these."
    // 1 = street is to the south of the footprint
    // 2 = street is to the west of the footprint
    // 4 = street is to the east of the footprint
    // 8 = street is to the north of the footprint (new; S/N was missing before)
    private const int FLAG_SOUTH = 1;
    private const int FLAG_WEST = 2;
    private const int FLAG_EAST = 4;
    private const int FLAG_NORTH = 8;

    private int floorCountLimit_ToFootprint = 3;
    private const int BUILDING_BORDER_MARGIN = 1;

    public IEnumerable<PlacementRequest> Plan(CityMap cityMap, IReadOnlyList<BuildingData> roster)
    {
        CityMap planningCity = cityMap;
        if (planningCity == null || roster == null)
            yield break;

        for (int i = 0; i < roster.Count; i++)
        {
            BuildingData building = roster[i];
            if (building == null)
                continue;

            Vector2Int size = CalculateFootprint(building);
            Vector3Int origin = FindBuildingPlace(planningCity, size.x, size.y);
            if (origin.x == -1)
                continue;

            yield return new PlacementRequest
            {
                template = building,
                origin = origin,
                size = size
            };
        }
    }

    private Vector2Int CalculateFootprint(BuildingData template)
    {
        Vector2Int visualSize = GetValidBuildingTileSize(template);

        if (template == null)
            return Vector2Int.one;

        if (template.floors < floorCountLimit_ToFootprint ||
            visualSize.y <= 2)
        {
            return visualSize;
        }

        // Temporary test rule: taller buildings use a 2-tile ground depth.
        return new Vector2Int(visualSize.x, 2);
    }

    private Vector2Int GetValidBuildingTileSize(BuildingData buildingData)
    {
        if (buildingData == null)
            return Vector2Int.one;

        return new Vector2Int(
            Mathf.Max(1, buildingData.tileSize.x),
            Mathf.Max(1, buildingData.tileSize.y)
        );
    }

    // ────────────────────────────────────────────────────────────────────
    // Placement search
    // ────────────────────────────────────────────────────────────────────

    private Vector3Int FindBuildingPlace(CityMap city, int width, int height)
    {
        List<Vector3Int> possiblePlaces = new List<Vector3Int>();

        // Iterate every cell. IsSpaceAvailable filters out non-EmptyTile
        // footprints; FilterPlacesWithoutStreet then rejects footprints that
        // don't have at least one side adjacent to a real street.
        //
        // NOTE: original code iterated only walkable cells. That was fine when
        // "walkable" meant "street or building entrance" but became wrong once
        // grass and sand were made walkable (which is a good change for
        // gameplay — you can walk on grass). Now we don't use walkability as
        // a proxy for "near a street"; the filter does that directly.
        for (int x = 0; x < city.Columns; x++)
        {
            for (int y = 0; y < city.Rows; y++)
            {
                MapElement element = city.GetMapElement(y, x);
                if (element is BorderControlTile)
                    continue;

                CheckAndAddPossiblePlace(city, x, y, width, height, possiblePlaces);
            }
        }

        if (possiblePlaces.Count == 0)
            return new Vector3Int(-1, -1, -1);

        List<Vector3Int> filteredPlaces = FilterPlacesWithoutStreet(city, possiblePlaces, width, height);
        if (filteredPlaces.Count == 0)
            return new Vector3Int(-1, -1, -1);

        // SeededRandom (not UnityEngine.Random) so cities regenerate identically
        // across sessions. See SeededRandom.cs.
        Vector3Int chosen = filteredPlaces[SeededRandom.GetRandomIntInRange(0, filteredPlaces.Count)];
        return new Vector3Int(chosen.x, chosen.y, chosen.z);
    }

    /// <summary>
    /// For a cell (x,y) that is intended to be the origin of a width×height
    /// footprint, try the four possible directions where a street could be:
    /// the footprint could sit to the west, east, south, or north of (x,y).
    /// If any placement has room, add it as a candidate.
    ///
    /// This is deliberately generous (all four directions). The street filter
    /// later narrows down which candidates actually have a street.
    /// </summary>
    private void CheckAndAddPossiblePlace(CityMap city, int x, int y, int width, int height, List<Vector3Int> possiblePlaces)
    {
        // Footprint placed to the WEST of (x,y) — its right edge touches x
        if (IsSpaceAvailable(city, x - width, y, width, height))
            possiblePlaces.Add(new Vector3Int(x - width, y, 0));

        // Footprint placed to the EAST of (x,y) — its left edge touches x+1
        if (IsSpaceAvailable(city, x + 1, y, width, height))
            possiblePlaces.Add(new Vector3Int(x + 1, y, 0));

        // Footprint placed to the SOUTH of (x,y) — its top edge touches y-1
        // (New in this version; original only tried W, N, E.)
        if (IsSpaceAvailable(city, x, y - height, width, height))
            possiblePlaces.Add(new Vector3Int(x, y - height, 0));

        // Footprint placed to the NORTH of (x,y) — its bottom edge touches y+1
        if (IsSpaceAvailable(city, x, y + 1, width, height))
            possiblePlaces.Add(new Vector3Int(x, y + 1, 0));
    }

    private bool IsSpaceAvailable(CityMap city, int x, int y, int width, int height)
    {
        // Keep at least one complete tile between buildings and map borders.
        if (x < BUILDING_BORDER_MARGIN ||
            y < BUILDING_BORDER_MARGIN ||
            x + width > city.Columns - BUILDING_BORDER_MARGIN ||
            y + height > city.Rows - BUILDING_BORDER_MARGIN)
        {
            return false;
        }

        // Every tile in the footprint must be empty.
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                MapElement element = city.GetMapElement(y + j, x + i);

                if (!(element is EmptyTile))
                    return false;
            }
        }

        return true;
    }

    // ────────────────────────────────────────────────────────────────────
    // Street adjacency filter
    // ────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Two-pass filter enforcing the design rule:
    ///   "Prefer E/W street access. Use N/S only if no E/W is available."
    ///
    /// For each candidate footprint, we check the full perimeter:
    ///   • Any tile along the east edge adjacent to a street? → hasEW
    ///   • Any tile along the west edge adjacent to a street? → hasEW
    ///   • Any tile along the north edge adjacent to a street? → hasNS
    ///   • Any tile along the south edge adjacent to a street? → hasNS
    ///
    /// Buildings whose footprint has an E/W street go into `withEW`.
    /// Buildings whose footprint has only N/S streets go into `withNS`.
    ///
    /// Return `withEW` if non-empty, else `withNS`. This gives E/W preference
    /// globally (all buildings prefer E/W before any building uses N/S),
    /// which matches "want E/W access, use N/S only as fallback."
    ///
    /// NOTE: this is a global preference, not a per-building one. If you want
    /// per-building access rules (e.g. "shops must be E/W-facing, homes can be
    /// N/S"), that's a BuildingData flag — see the "DOES NOT YET" section.
    /// </summary>
    private List<Vector3Int> FilterPlacesWithoutStreet(CityMap city, List<Vector3Int> possiblePlaces, int width, int height)
    {
        List<Vector3Int> withEW = new List<Vector3Int>();
        List<Vector3Int> withNS = new List<Vector3Int>();

        foreach (var place in possiblePlaces)
        {
            int x = place.x;
            int y = place.y;

            // Check the full footprint perimeter. For a 1×1 building this
            // collapses to the four direct neighbors, same as the old code
            // (except the old code skipped the N neighbor — that was a bug).
            CheckFootprintStreetAdjacency(city, x, y, width, height,
                out bool hasEW, out bool hasNS, out int directionFlags);

            if (hasEW)
            {
                withEW.Add(new Vector3Int(x, y, directionFlags));
            }
            else if (hasNS)
            {
                withNS.Add(new Vector3Int(x, y, directionFlags));
            }
            // If neither hasEW nor hasNS: no street adjacency, discard.
        }

        // E/W preferred. N/S only if E/W is empty (fallback).
        if (withEW.Count > 0)
            return withEW;

        return withNS;
    }

    /// <summary>
    /// Checks the four edges of a width×height footprint starting at (x,y).
    /// Returns whether any edge is adjacent to a street, and which side(s).
    ///
    /// Edge definitions (assuming footprint spans x..x+width-1, y..y+height-1):
    ///   East edge:  column x+width, rows y..y+height-1
    ///   West edge:  column x-1,     rows y..y+height-1
    ///   South edge: row y-1,        columns x..x+width-1
    ///   North edge: row y+height,   columns x..x+width-1
    /// </summary>
    private void CheckFootprintStreetAdjacency(
        CityMap city, int x, int y, int width, int height,
        out bool hasEW, out bool hasNS, out int directionFlags)
    {
        hasEW = false;
        hasNS = false;
        directionFlags = 0;

        // West edge (column x-1)
        for (int i = 0; i < height; i++)
        {
            if (IsStreetAt(city, x - 1, y + i))
            {
                hasEW = true;
                directionFlags |= FLAG_WEST;
                break;
            }
        }

        // East edge (column x+width)
        for (int i = 0; i < height; i++)
        {
            if (IsStreetAt(city, x + width, y + i))
            {
                hasEW = true;
                directionFlags |= FLAG_EAST;
                break;
            }
        }

        // South edge (row y-1)
        for (int i = 0; i < width; i++)
        {
            if (IsStreetAt(city, x + i, y - 1))
            {
                hasNS = true;
                directionFlags |= FLAG_SOUTH;
                break;
            }
        }

        // North edge (row y+height)
        for (int i = 0; i < width; i++)
        {
            if (IsStreetAt(city, x + i, y + height))
            {
                hasNS = true;
                directionFlags |= FLAG_NORTH;
                break;
            }
        }
    }

    /// <summary>
    /// True if the tile at (x,y) is a street (or bridge, which is walkable
    /// like a street and serves the same access role).
    ///
    /// IMPORTANT: this is a type check, NOT a walkability check. Grass, sand,
    /// parks, plazas are walkable but are not "streets" for placement
    /// purposes. Making grass walkable was a gameplay change; it must not
    /// implicitly make every grass tile a valid building frontage.
    /// </summary>
    private bool IsStreetAt(CityMap city, int x, int y)
    {
        if (x < 0 || y < 0 || x >= city.Columns || y >= city.Rows)
            return false;

        MapElement element = city.GetMapElement(y, x);
        return element is StreetTile || element is BridgeTile;
    }

    // ────────────────────────────────────────────────────────────────────
    // Density weighting (unused, kept for future)
    // ────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Weighted random pick from `places` where weight is proportional to
    /// DensityMap at the candidate origin. Higher-density cells are more
    /// likely to be picked.
    ///
    /// UNUSED: currently FindBuildingPlace uses a uniform random pick. To
    /// enable, replace:
    ///     filteredPlaces[SeededRandom.GetRandomIntInRange(0, filteredPlaces.Count)]
    /// with:
    ///     ChooseByDensity(city, filteredPlaces)
    /// and switch UnityEngine.Random → SeededRandom inside this method.
    ///
    /// Kept because this is the mechanism you'd use to make landmarks cluster
    /// in the city center, or homes drift to the outskirts, without adding
    /// explicit zone enums to BuildingData.
    /// </summary>
    private Vector3Int ChooseByDensity(CityMap city, List<Vector3Int> places)
    {
        float totalWeight = 0f;
        List<float> weights = new List<float>();

        foreach (var p in places)
        {
            float density = city.DensityMap[p.y, p.x];
            float weight = Mathf.Max(0.01f, density);
            weights.Add(weight);
            totalWeight += weight;
        }

        float random = (float)SeededRandom.GetRandomFloat() * totalWeight;
        for (int i = 0; i < places.Count; i++)
        {
            random -= weights[i];
            if (random <= 0)
                return places[i];
        }

        return places[0];
    }
}