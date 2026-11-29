using System.Collections.Generic;
using UnityEngine;

public class HarbourScheduler : MonoBehaviour
{
    public static HarbourScheduler Instance { get; private set; }

    [Header("Prefabs")]
    public GameObject fisherboatPrefab;
    public GameObject cruiserPrefab;
    public GameObject yachtPrefab;
    public GameObject fishmongerPrefab;

    [Header("Rendering")]
    public Material tintedMaterial;
    public string sortingLayerName = "Player";
    public int sortingOrderOffset = 2;

    private readonly List<HarbourView> harbours = new();
    private readonly List<GameObject> active = new();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        TimeManager.OnDayTimeChanged += OnDayTimeChanged;
        TimeManager.OnDayChanged += Refresh;
    }

    private void OnDisable()
    {
        TimeManager.OnDayTimeChanged -= OnDayTimeChanged;
        TimeManager.OnDayChanged -= Refresh;
    }

    public void Register(HarbourView h)
    {
        if (h != null && !harbours.Contains(h)) harbours.Add(h);
    }

    public void Unregister(HarbourView h) => harbours.Remove(h);

    private void OnDayTimeChanged(DayTime _) => Refresh();
    private void OnDayChanged() => Refresh();

    private void Refresh()
    {
        ClearAll();

        DayTime t = TimeManager.GetDayTime();
        string day = TimeManager.GetCurrentDayIndexWeekName();

        // Fishmonger only morning / sunrise
        if (t == DayTime.Morning || t == DayTime.Sunrise)
            SpawnAll(fishmongerPrefab, h => h.fishmongerSpawnPoint);

        // Fisherboats on Wednesday morning
        if (day == "Wednesday" && t == DayTime.Morning)
            SpawnAll(fisherboatPrefab, h => h.fisherboatSpawnPoint);

        // Cruiser on Monday morning
        if (day == "Monday" && t == DayTime.Morning)
            SpawnAll(cruiserPrefab, h => h.shipSpawnPoint);

        // Yacht on Friday evening
        if (day == "Friday" && t == DayTime.Evening)
            SpawnAll(yachtPrefab, h => h.shipSpawnPoint);
    }

    private void SpawnAll(GameObject prefab, System.Func<HarbourView, Transform> anchor)
    {
        if (prefab == null) return;
        foreach (var h in harbours)
        {
            Transform t = anchor(h);
            if (t == null) continue;

            var go = Instantiate(prefab, t.position, Quaternion.identity, t);
            go.name = $"{prefab.name}@{h.name}";

            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>())
            {
                if (tintedMaterial != null) sr.sharedMaterial = tintedMaterial;
                sr.sortingLayerName = sortingLayerName;
                int baseRow = h.Data != null ? h.Data.gridPosition.y : 0;
                sr.sortingOrder = -Mathf.Max(0, baseRow) * 100 + sortingOrderOffset;
            }
            active.Add(go);
        }
    }

    private void ClearAll()
    {
        foreach (var g in active) if (g != null) Destroy(g);
        active.Clear();
    }
}
