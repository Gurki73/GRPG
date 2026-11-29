using UnityEngine;

public class BorderControlView : MonoBehaviour
{
    [Header("Layout")]
    [SerializeField] private Transform mirrorRoot;

    [Header("Flag")]
    [SerializeField] private SpriteRenderer flagRenderer;

    [Header("Barrier")]
    [Tooltip("Red/white barrier + stop sign. Hidden for cultural (visa-free) cities.")]
    [SerializeField] private GameObject barrierRoot;

    public void Initialize(ExitLocationData data, Location cityLocation)
    {
        bool mirror = data != null &&
            (data.direction == ExitDirection.East || data.direction == ExitDirection.West);

        if (mirrorRoot != null)
        {
            var s = mirrorRoot.localScale;
            s.x = Mathf.Abs(s.x) * (mirror ? -1f : 1f);
            mirrorRoot.localScale = s;
        }

        Sprite flag = data?.neighbour != null ? data.neighbour.Flag : null;
        bool showBarrier = cityLocation != null && cityLocation.theme != Theme.Cultural;

        RenderBorderCrossing(flag, showBarrier);
    }

    /// <summary>
    /// Swaps the flag sprite and toggles the barrier sprite.
    /// Called once at spawn, can be re-called later.
    /// </summary>
    public void RenderBorderCrossing(Sprite flag, bool showBarrier = false)
    {
        if (flagRenderer != null) flagRenderer.sprite = flag;
        SetBarrierVisible(showBarrier);
    }

    public void SetBarrierVisible(bool visible)
    {
        if (barrierRoot != null) barrierRoot.SetActive(visible);
    }
}