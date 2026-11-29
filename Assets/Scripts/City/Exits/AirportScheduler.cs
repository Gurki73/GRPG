using System.Collections.Generic;
using UnityEngine;

public class AirportScheduler : MonoBehaviour
{
    public static AirportScheduler Instance { get; private set; }

    public GameObject[] planePrefabs;
    [Range(0f, 1f)] public float spawnChance = 0.6f;
    public Material tintedMaterial;
    public string sortingLayerName = "Player";
    public int sortingOrderOffset = 2;

    private readonly List<AirportView> airports = new();
    private readonly List<GameObject> active = new();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Register(AirportView a)
    {
        if (a != null && !airports.Contains(a)) { airports.Add(a); TrySpawn(a); }
    }

    private void TrySpawn(AirportView a)
    {
        if (planePrefabs == null || planePrefabs.Length == 0) return;
        if (Random.value > spawnChance) return;
        if (a.planeSpawnPoint == null) return;

        var prefab = planePrefabs[Random.Range(0, planePrefabs.Length)];
        var go = Instantiate(prefab, a.planeSpawnPoint.position, Quaternion.identity, a.planeSpawnPoint);
        foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>())
        {
            if (tintedMaterial != null) sr.sharedMaterial = tintedMaterial;
            sr.sortingLayerName = sortingLayerName;
            int baseRow = a.Data != null ? a.Data.gridPosition.y : 0;
            sr.sortingOrder = -Mathf.Max(0, baseRow) * 100 + sortingOrderOffset;
        }
        active.Add(go);
    }
}
