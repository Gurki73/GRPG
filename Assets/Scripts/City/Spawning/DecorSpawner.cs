
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DecorSpawner : MonoBehaviour
{
    [Header("Material")]
    public Material decorMaterial;

    [Header("Rendering")]
    [SerializeField] private string sortingLayerName = "Player";
    [SerializeField] private int sortingOrderOffset = 1;

    [Header("Visual Scaling")]
    [Tooltip("Global multiplier for all spawned decor sprites. 1 = native scale.")]
    [Min(0.001f)]
    public float globalVisualScale = 0.25f;

    public void SpawnAll(
        IReadOnlyList<DecorRequest> requests,
        Tilemap tilemap,
        GameObject decorParent,
        Material material,
        int cityRows)
    {
        if (requests == null || requests.Count == 0)
            return;

        if (tilemap == null)
        {
            Debug.LogError("[DecorSpawner] Tilemap is not assigned.");
            return;
        }

        if (decorParent == null)
        {
            Debug.LogError("[DecorSpawner] Decor parent is not assigned.");
            return;
        }

        // Explicitly supplied material takes priority.
        // Otherwise use the Inspector-assigned day/night material.
        Material activeMaterial = material != null
            ? material
            : decorMaterial;

        foreach (DecorRequest request in requests)
        {
            if (request.prefab == null && request.sprite == null)
            {
                Debug.LogWarning(
                    $"[DecorSpawner] Skipping '{request.label}' because it has no prefab or sprite.");
                continue;
            }

            Vector3 position = request.positionAtCellCorner
                ? tilemap.CellToWorld(request.origin)
                : GetFootprintCenter(tilemap, request.origin, request.size);

            GameObject instance;

            if (request.prefab != null)
            {
                instance = Instantiate(
                    request.prefab,
                    position,
                    Quaternion.identity,
                    decorParent.transform);
            }
            else
            {
                instance = new GameObject(
                    string.IsNullOrEmpty(request.label)
                        ? "Decor"
                        : request.label);

                instance.transform.SetParent(
                    decorParent.transform, false);

                instance.transform.position = position;

                SpriteRenderer sr =
                    instance.AddComponent<SpriteRenderer>();

                sr.sprite = request.sprite;
            }

            instance.name = string.IsNullOrEmpty(request.label)
                ? "Decor"
                : request.label;

            // Apply global scaling while preserving prefab-authored scale.
            Vector3 requestScale = request.visualScaleMultiplier != Vector3.zero
                ? request.visualScaleMultiplier
                : Vector3.one;
            Vector3 globalScale = Vector3.one * Mathf.Max(0.001f, globalVisualScale);
            instance.transform.localScale =
                Vector3.Scale(Vector3.Scale(instance.transform.localScale, globalScale), requestScale);

            // Apply material and sorting to every SpriteRenderer,
            // including renderers nested inside prefabs.
            foreach (SpriteRenderer sr in
                     instance.GetComponentsInChildren<SpriteRenderer>())
            {
                if (activeMaterial != null)
                    sr.sharedMaterial = activeMaterial;

                sr.sortingLayerName = sortingLayerName;

                sr.sortingOrder =
                    -Mathf.Max(0, request.origin.y) * 100
                    + sortingOrderOffset;
            }
        }
    }

    private static Vector3 GetFootprintCenter(
        Tilemap tilemap,
        Vector3Int origin,
        Vector2Int size)
    {
        int width = Mathf.Max(1, size.x);
        int height = Mathf.Max(1, size.y);

        Vector3 min = tilemap.GetCellCenterWorld(origin);

        Vector3 max = tilemap.GetCellCenterWorld(
            new Vector3Int(
                origin.x + width - 1,
                origin.y + height - 1,
                origin.z));

        return (min + max) * 0.5f;
    }
}
