using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Add to your GridTile or Building placement system
public class BuildingPreviewTrigger : MonoBehaviour
{
    [SerializeField] private BuildingPreviewSystem previewSystem;
    [SerializeField] private float hoverDelay = 0.5f;

    private BuildingData buildingData;
    private BuildingInstance buildingInstance;
    private Coroutine hoverCoroutine;
    private bool isHovering = false;

    private void OnMouseEnter()
    {
        if (buildingData == null) return;

        isHovering = true;
        if (hoverCoroutine != null)
            StopCoroutine(hoverCoroutine);
        hoverCoroutine = StartCoroutine(ShowPreviewAfterDelay());
    }

    private void OnMouseExit()
    {
        isHovering = false;
        if (hoverCoroutine != null)
        {
            StopCoroutine(hoverCoroutine);
            hoverCoroutine = null;
        }

        if (previewSystem != null)
            previewSystem.HidePreview();
    }

    private void OnMouseDown()
    {
        if (buildingData != null && previewSystem != null)
        {
            // Show preview with full details on click
            previewSystem.ShowPreview(buildingData, buildingInstance);
        }
    }

    private IEnumerator ShowPreviewAfterDelay()
    {
        yield return new WaitForSeconds(hoverDelay);

        if (isHovering && buildingData != null && previewSystem != null)
        {
            previewSystem.ShowPreview(buildingData, buildingInstance);
        }

        hoverCoroutine = null;
    }

    public void SetBuilding(BuildingData data, BuildingInstance instance = null)
    {
        buildingData = data;
        buildingInstance = instance;
    }
}