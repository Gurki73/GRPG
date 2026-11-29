using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class BiomFillerProvider
{
    // Cache so we only hit the Resources loader once per session.
    private static BiomFillerDefinition[] _allFillers;
    private static BiomFillerDefinition[] AllFillers
    {
        get
        {
            if (_allFillers == null)
                _allFillers = Resources.LoadAll<BiomFillerDefinition>("BiomFiller");
            return _allFillers;
        }
    }

    /// <summary>
    /// Returns up to <paramref name="count"/> filler definitions for the biome.
    /// treeRatio: 0 = only rocks, 1 = only trees. Rarity biases the pick.
    /// </summary>
    /// <param name="biome">Terrain biome. Sewer/Cave return empty.</param>
    /// <param name="count">How many fillers to return.</param>
    /// <param name="treeRatio">0..1 ratio of trees vs rocks.</param>
    public static List<BiomFillerDefinition> GetFillers(Terrain biome, int count, float treeRatio)
    {
        var result = new List<BiomFillerDefinition>(Mathf.Max(0, count));

        if (count <= 0)
        {
            Debug.Log($"[roster-biome] biome={biome} requested=0 selected=0 reason=non-positive-count");
            return result;
        }
        if (biome == Terrain.Sewer || biome == Terrain.Cave)
        {
            Debug.Log($"[roster-biome] biome={biome} requested={count} selected=0 reason=unsupported-city-biome");
            return result; // cities never spawn here
        }

        // Split the requested count by ratio.
        // treeRatio 0 -> all rocks; 1 -> all trees; 0.5 -> half/half.
        treeRatio = Mathf.Clamp01(treeRatio);
        int treeCount = Mathf.RoundToInt(count * treeRatio);
        int rockCount = count - treeCount;
        int requestedTreeCount = treeCount;
        int requestedRockCount = rockCount;

        // Build pools once, filtered by biome and type.
        var treePool = BuildPool(biome, BiomFillerType.Tree);
        var rockPool = BuildPool(biome, BiomFillerType.Rock);

        if (treePool.Count == 0)
        {
            treeCount = 0;
            rockCount = count;
        }
        else if (rockPool.Count == 0)
        {
            treeCount = count;
            rockCount = 0;
        }

        PickWeightedWithoutReplacement(treePool, treeCount, result);
        PickWeightedWithoutReplacement(rockPool, rockCount, result);

        LogFillerSelection(
            biome, count, requestedTreeCount, requestedRockCount,
            treeCount, rockCount, treePool, rockPool, result, "roster-biome");

        return result;
    }

    /// <summary>
    /// Returns biome-compatible rocks and trees small enough for a safety island.
    /// </summary>
    public static List<BiomFillerDefinition> GetSafetyIslandFillers(Terrain biome)
    {
        var result = new List<BiomFillerDefinition>();
        if (biome == Terrain.Sewer || biome == Terrain.Cave)
        {
            Debug.Log($"[roster-biome-safety] biome={biome} selected=0 reason=unsupported-city-biome");
            return result;
        }

        foreach (BiomFillerDefinition filler in AllFillers)
        {
            if (filler == null || filler.sprite == null || !filler.IsAllowedIn(biome))
                continue;

            bool isSmallRock =
                filler.type == BiomFillerType.Rock &&
                filler.footprint == Vector2Int.one;
            bool isSmallTree =
                filler.type == BiomFillerType.Tree &&
                filler.footprint.x == 1 &&
                (filler.footprint.y == 1 || filler.footprint.y == 2);

            if (isSmallRock || isSmallTree)
                result.Add(filler);
        }

        LogFillerSelection(
            biome,
            result.Count,
            0,
            0,
            0,
            0,
            result.FindAll(filler => filler.type == BiomFillerType.Tree),
            result.FindAll(filler => filler.type == BiomFillerType.Rock),
            result,
            "roster-biome-safety");

        return result;
    }

    private static void LogFillerSelection(
        Terrain biome,
        int requestedCount,
        int requestedTreeCount,
        int requestedRockCount,
        int assignedTreeCount,
        int assignedRockCount,
        List<BiomFillerDefinition> treePool,
        List<BiomFillerDefinition> rockPool,
        List<BiomFillerDefinition> selected,
        string logTag)
    {
        StringBuilder log = new StringBuilder();
        log.AppendLine(
            $"[{logTag}] biome={biome} requested={requestedCount} " +
            $"requestedTrees={requestedTreeCount} requestedRocks={requestedRockCount} " +
            $"assignedTrees={assignedTreeCount} assignedRocks={assignedRockCount} " +
            $"treePool={treePool.Count} rockPool={rockPool.Count} selected={selected.Count}");
        log.AppendLine("  definitions:");

        foreach (BiomFillerDefinition filler in AllFillers)
        {
            if (filler == null)
            {
                log.AppendLine("    <null> result=invalid-data");
                continue;
            }

            bool biomeMatch = filler.IsAllowedIn(biome);
            bool hasSprite = filler.sprite != null;
            bool inPool = filler.type == BiomFillerType.Tree
                ? treePool.Contains(filler)
                : rockPool.Contains(filler);
            string result = !biomeMatch
                ? "excluded:biome-not-allowed"
                : !hasSprite
                    ? "excluded:missing-sprite"
                    : inPool
                        ? "eligible"
                        : "excluded:type-or-footprint";

            log.AppendLine(
                $"    asset={filler.name} type={filler.type} " +
                $"allowedBiomes=[{FormatBiomes(filler.allowedBiomes)}] " +
                $"biomeMatch={biomeMatch} sprite={(hasSprite ? "ok" : "missing")} " +
                $"footprint={filler.footprint.x}x{filler.footprint.y} rarity={filler.rarity} " +
                $"result={result}");
        }

        log.AppendLine("  selected:");
        foreach (BiomFillerDefinition filler in selected)
        {
            if (filler != null)
                log.AppendLine($"    asset={filler.name} type={filler.type}");
        }

        Debug.Log(log.ToString());
    }

    private static string FormatBiomes(Terrain[] biomes)
    {
        if (biomes == null || biomes.Length == 0)
            return "<none>";

        StringBuilder result = new StringBuilder();
        for (int i = 0; i < biomes.Length; i++)
        {
            if (i > 0)
                result.Append(",");
            result.Append(biomes[i]);
        }
        return result.ToString();
    }

    private static List<BiomFillerDefinition> BuildPool(Terrain biome, BiomFillerType type)
    {
        var pool = new List<BiomFillerDefinition>();
        foreach (var f in AllFillers)
        {
            if (f != null &&
                f.sprite != null &&
                f.type == type &&
                f.IsAllowedIn(biome))
                pool.Add(f);
        }
        return pool;
    }

    /// <summary>
    /// Picks <paramref name="amount"/> distinct entries, weighted by rarity.
    /// If the pool is smaller than requested, it fills as many as it can.
    /// If the pool is exhausted but more items are needed, picks repeat
    /// (from the original pool) weighted — this keeps output size == requested.
    /// </summary>
    private static void PickWeightedWithoutReplacement(
        List<BiomFillerDefinition> source, int amount, List<BiomFillerDefinition> output)
    {
        if (amount <= 0 || source.Count == 0) return;

        // Work on a copy so we can remove picks.
        var remaining = new List<BiomFillerDefinition>(source);

        int picks = Mathf.Min(amount, remaining.Count);
        for (int i = 0; i < picks; i++)
        {
            int idx = WeightedIndex(remaining);
            output.Add(remaining[idx]);
            remaining.RemoveAt(idx);
        }

        // If we still need more (pool smaller than requested), repeat from source.
        for (int i = picks; i < amount; i++)
            output.Add(source[WeightedIndex(source)]);
    }

    private static int WeightedIndex(List<BiomFillerDefinition> list)
    {
        int total = 0;
        for (int i = 0; i < list.Count; i++)
            total += Mathf.Max(1, list[i].rarity);

        int roll = Random.Range(0, total);
        for (int i = 0; i < list.Count; i++)
        {
            roll -= Mathf.Max(1, list[i].rarity);
            if (roll < 0) return i;
        }
        return list.Count - 1; // fallback
    }
}
