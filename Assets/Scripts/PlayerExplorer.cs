using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerExplorer : MonoBehaviour, IInputHandler, IPlayerController
{
    #region Variables
    [Header("Feet Alignment")]
    [Tooltip("Half a grid cell, in the same units as Grid.cellSize. " +
         "Grid is CellSize=100 so -50. Tune ±5 by eye if needed.")]
    [SerializeField] private float feetOffsetY = -50f;
    public Vector3 FeetPosition => transform.position + new Vector3(0f, feetOffsetY, 0f);

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 10f;
    [SerializeField] private float runSpeed = 25f;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float deceleration = 20f;

    [Header("TileGrid Settings")]
    [SerializeField] private Grid tileGrid;
    [SerializeField] private bool snapToGrid = false;

    [Header("City Movement Bounds")]
    [SerializeField] private CityBuilder cityBuilder;
    [SerializeField] private bool blockCityWaterAndMapEdges = true;
    [SerializeField] private bool runOnlyOnStreetTiles = true;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private Color movingColor = Color.yellow;

    [Header("Building Preview")]
    [SerializeField] private BuildingPreview buildingPreviewUI;

    [Header("SFX")]
    [SerializeField] private AudioClip rattleClip;
    [SerializeField] private AudioClip footstepClip;          // <-- new

    [Header("Wading (shallow ocean)")]
    [SerializeField] private GameObject feetLeft;
    [SerializeField] private GameObject feetRight;
    [SerializeField] private GameObject trousers;
    [SerializeField] private AudioClip wadingFootstepClip;
    [SerializeField] private float wadingFootstepIntervalShallow = 0.65f;
    [SerializeField] private float wadingFootstepIntervalDeep = 0.85f;
    [SerializeField] private float wadingFootstepPitchShallow = 0.85f;
    [SerializeField] private float wadingFootstepPitchDeep = 0.70f;
    [SerializeField] private float wadingFootstepVolume = 0.85f;
    [Tooltip("Walking speed × this while ankle-deep.")]
    [SerializeField, Range(0.1f, 1f)] private float wadingSpeedMultiplierShallow = 0.65f;
    [Tooltip("Walking speed × this while knee-deep.")]
    [SerializeField, Range(0.1f, 1f)] private float wadingSpeedMultiplierDeep = 0.40f;

    [Header("Footsteps")]
    [SerializeField] private float footstepIntervalWalk = 0.40f;   // matches PlayerController
    [SerializeField] private float footstepIntervalRun = 0.22f;   // matches PlayerController
    [SerializeField] private float footstepPitchWalk = 0.75f;
    [SerializeField] private float footstepPitchRun = 1.0f;
    [SerializeField] private float footstepVolume = 4.00f;

    private float footstepTimer = 0f;

    private enum WadingStage { Dry, Ankle, Knee }
    private WadingStage currentWadingStage = WadingStage.Dry;
    private float wadingFootstepTimer = 0f;

    // State
    private bool gridInitialized = false;
    private Vector2 currentVelocity;
    private Vector2 targetVelocity;
    private bool isRunning = false;
    private bool isMoving = false;
    private float currentSpeedMultiplier = 1f;

    /// <summary>
    /// Multiplier applied to both walk and run speeds. Affects movement only.
    /// Kept public for save-state / buff systems that already call the methods below.
    /// </summary>
    public float runSpeedMultiplier = 2.4f;

    // Input - controlled by InputController
    private float currentHorizontalInput;
    private float currentVerticalInput;
    private bool inputEnabled = true;

    // TileGrid position tracking
    private Vector3Int currentGridPosition;
    private Vector3Int lastGridPosition;

    [Header("Building Interaction")]
    [SerializeField] private bool logNearbyBuilding = true;

    private BuildingInteractionInfo nearbyBuildingInfo;
    private bool wasNearBuilding = false;

    // Events
    public System.Action<Vector3Int> OnTileChanged;
    public System.Action<BuildingInteractionInfo> OnNearbyBuildingChanged;

    [Header("Depth Sorting")]
    [SerializeField] private int baseOrder = 1;   // one order in front of a building on the same row
    [SerializeField] private int orderPerRow = 100;   // same spacing as buildings

    #endregion

    #region Unity Lifecycle

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (cityBuilder == null)
            cityBuilder = FindObjectOfType<CityBuilder>();

        if (tileGrid == null)
            tileGrid = ResolveGrid();

        UpdateGridPosition();
    }

    void Start()
    {
        if (cityBuilder == null) cityBuilder = FindObjectOfType<CityBuilder>();
        if (tileGrid == null) tileGrid = ResolveGrid();
        if (spriteRenderer != null) spriteRenderer.color = defaultColor;
        if (!gridInitialized) UpdateGridPosition();
        UpdateWadingStage();
        ApplyWadingStage(currentWadingStage);

        if (!CanOccupyWorldPosition(transform.position))
        {
            Debug.Log("[PlayerExplorer] Boot position not walkable — snapping to nearest street tile.");
            TrySnapToWalkableTile();
        }

        lastGridPosition = currentGridPosition;
        currentSpeedMultiplier = 1f;
        UpdateNearbyBuildingInfo();

        InputController inputController = FindObjectOfType<InputController>();
        if (inputController != null)
        {
            inputController.RegisterPlayer(this);
            Debug.Log($"PlayerExplorer registered with InputController: {gameObject.name}");
        }

        // Notify any subscriber that already hooked OnDepthSortChanged in its own Start().
        OnDepthSortChanged?.Invoke(GetDepthSortOrder());
    }

    void OnEnable()
    {
        InputController inputController = FindObjectOfType<InputController>();
        if (inputController != null && !ReferenceEquals(inputController.GetPlayerController(), this))
        {
            inputController.SetPlayerController(gameObject);
            Debug.Log($"PlayerExplorer enabled and set as controller: {gameObject.name}");
        }
    }

    // Accessors kept for any existing adapters
    public float WalkSpeedForAdapter => walkSpeed;
    public float RunSpeedForAdapter => runSpeed;
    public SpriteRenderer SpriteRendererForAdapter => spriteRenderer;

    public PlayerController.PlayerState GetPlayerState()
    {
        if (isMoving)
        {
            if (currentVelocity.magnitude > runSpeed * 0.7f)
                return PlayerController.PlayerState.Running;
            return PlayerController.PlayerState.Walking;
        }
        return PlayerController.PlayerState.Waiting;
    }

    void FixedUpdate()
    {
        if (!inputEnabled) return;
        if (StateManager.IsPaused) return;

        UpdateWadingStage();
        UpdateSpeedMultiplier();

        Vector2 inputVector = new Vector2(currentHorizontalInput, currentVerticalInput).normalized;

        if (inputVector.magnitude > 0.01f)
        {
            Vector3 intendedPosition = transform.position + (Vector3)(inputVector * runSpeed * Time.fixedDeltaTime);
            bool canRunHere = !runOnlyOnStreetTiles || IsStreetWorldPosition(
                intendedPosition + new Vector3(0f, feetOffsetY, 0f));

            float currentWalkSpeed = walkSpeed * currentSpeedMultiplier * runSpeedMultiplier;
            float currentRunSpeed = runSpeed * currentSpeedMultiplier * runSpeedMultiplier;

            // Wading: slower than walking, and you can't run in water.
            float currentTargetSpeed;
            switch (currentWadingStage)
            {
                case WadingStage.Knee:
                    currentTargetSpeed = currentWalkSpeed * wadingSpeedMultiplierDeep;
                    break;
                case WadingStage.Ankle:
                    currentTargetSpeed = currentWalkSpeed * wadingSpeedMultiplierShallow;
                    break;
                default:
                    currentTargetSpeed = isRunning && canRunHere ? currentRunSpeed : currentWalkSpeed;
                    break;
            }

            targetVelocity = inputVector * currentTargetSpeed;
            isMoving = true;
        }
        else
        {
            targetVelocity = Vector2.zero;
            isMoving = false;
        }

        float smoothTime = isMoving ? acceleration : deceleration;
        currentVelocity = Vector2.Lerp(currentVelocity, targetVelocity, smoothTime * Time.fixedDeltaTime);

        ApplyConstrainedMovement(currentVelocity * Time.fixedDeltaTime);
        UpdateWadingStage();
        UpdateVisuals();
        TryPlayFootstep();
        TryPlayWadingFootstep();
        UpdateGridPosition();

        if (currentGridPosition != lastGridPosition)
        {
            OnTileChanged?.Invoke(currentGridPosition);
            lastGridPosition = currentGridPosition;
            OnDepthSortChanged?.Invoke(GetDepthSortOrder());
        }

        UpdateNearbyBuildingInfo();
    }
    public System.Action<int> OnDepthSortChanged;

    void Update()
    {
        if (StateManager.IsPaused) return;

        isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }

    #endregion

    #region Public Methods (IPlayerController)

    public void Move(float horizontal, float vertical, bool jump)
    {
        if (StateManager.IsPaused) return;
        if (!inputEnabled) return;

        currentHorizontalInput = horizontal;
        currentVerticalInput = vertical;

        if (jump)
        {
            HandleActionButton();
        }
    }

    private void HandleActionButton()
    {
        EnterBuilding();
    }

    public int GetDepthSortOrder()
    {
        if (!gridInitialized)
            return baseOrder;

        // Rows increase toward the background, so reverse only the row term.
        // Keep baseOrder positive so the player stays ahead on the same row.
        return -currentGridPosition.y * orderPerRow + baseOrder;
    }


    private void EnterBuilding()
    {
        BuildingInteractionInfo buildingInfo = GetNearbyBuildingInfo();

        // Case 1: no nearby interaction → no rattle
        if (buildingInfo == null)
        {
            Debug.Log("[PlayerExplorer] Enter pressed — no nearby building. Ignoring.");
            return;
        }

        nearbyBuildingInfo = buildingInfo;

        // Case 2: HOD missing → rattle (misconfig, but there IS a door)
        if (buildingPreviewUI == null)
        {
            PlayRattleSFX();
            Debug.LogWarning("[PlayerExplorer] Enter pressed at a building but buildingPreviewUI (HOD) is not assigned.");
            return;
        }
        buildingPreviewUI.gameObject.SetActive(true);
        buildingPreviewUI.Show(buildingInfo);

        // Case 3: HOD denies entry (closed by time, or charm unmet)
        if (!buildingPreviewUI.CanEnter(buildingInfo))
        {
            PlayRattleSFX();
            Debug.Log($"[PlayerExplorer] Enter denied for '{buildingInfo.BuildingName}' " +
                      $"(id={buildingInfo.BuildingId}) — HOD hint is off (closed or charm not met).");
            return;
        }

        // Case 4: allowed → hand off
        Debug.Log($"[PlayerExplorer] Enter allowed for '{buildingInfo.BuildingName}' — " +
                  $"handing off to WorldStageManager (next step).");

        // TODO next step:
        // WorldStageManager.Instance.EnterBuilding(nearbyBuildingInfo);
    }

    private void PlayRattleSFX()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX(rattleClip);
        else
            Debug.Log("[PlayerExplorer] *rattle* (AudioManager missing)");
    }

    public void ResetPlayerPosition()
    {
        StartCoroutine(ResetPositionRoutine());
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
        if (!enabled)
        {
            currentHorizontalInput = 0;
            currentVerticalInput = 0;
            targetVelocity = Vector2.zero;
            currentVelocity = Vector2.zero;
        }
    }

    public void SetRunSpeedMultiplier(float multiplier)
    {
        runSpeedMultiplier = multiplier;
    }

    public float GetRunSpeedMultiplier()
    {
        return runSpeedMultiplier;
    }

    public void TeleportToGridPosition(Vector3Int gridPosition)
    {
        Grid activeGrid = ResolveGrid();
        if (activeGrid != null)
        {
            tileGrid = activeGrid;
            Vector3 feetWorldPosition = activeGrid.GetCellCenterWorld(gridPosition);
            Vector3 playerWorldPosition = feetWorldPosition - new Vector3(0f, feetOffsetY, 0f);
            if (CanOccupyWorldPosition(playerWorldPosition))
            {
                transform.position = playerWorldPosition;
                UpdateGridPosition();
            }
        }
    }

    public Vector3Int GetCurrentGridPosition()
    {
        return currentGridPosition;
    }

    #endregion

    #region Private Methods

    private void UpdateWadingStage()
    {
        WadingStage newStage = ComputeWadingStage();

        if (newStage != currentWadingStage)
        {
            currentWadingStage = newStage;
            ApplyWadingStage(newStage);
            wadingFootstepTimer = 0f;
        }
    }

    private void TryPlayWadingFootstep()
    {
        if (currentWadingStage != WadingStage.Dry && isMoving)
        {
            if (currentVelocity.sqrMagnitude < 0.01f)
            {
                wadingFootstepTimer = 0f;
                return;
            }

            bool deep = currentWadingStage == WadingStage.Knee;
            float interval = deep ? wadingFootstepIntervalDeep : wadingFootstepIntervalShallow;
            float pitch = deep ? wadingFootstepPitchDeep : wadingFootstepPitchShallow;

            wadingFootstepTimer += Time.fixedDeltaTime;
            if (wadingFootstepTimer >= interval)
            {
                wadingFootstepTimer = 0f;
                if (wadingFootstepClip != null && AudioManager.Instance != null)
                    AudioManager.Instance.PlaySFX(wadingFootstepClip, wadingFootstepVolume, pitch);
            }
        }
        else
        {
            wadingFootstepTimer = 0f;
        }
    }

    private WadingStage ComputeWadingStage()
    {
        if (cityBuilder == null)
            cityBuilder = FindObjectOfType<CityBuilder>();
        if (cityBuilder == null || tileGrid == null)
            return WadingStage.Dry;

        if (!(cityBuilder.GetMapElementAtWorldPosition(FeetPosition) is OceanTile))
            return WadingStage.Dry;

        Vector3Int cell = tileGrid.WorldToCell(FeetPosition);
        return cityBuilder.IsOceanAdjacentToLand(cell.x, cell.y)
            ? WadingStage.Ankle
            : WadingStage.Knee;
    }

    private void ApplyWadingStage(WadingStage stage)
    {
        bool hideFeet = stage == WadingStage.Ankle || stage == WadingStage.Knee;
        bool hideTrouser = stage == WadingStage.Knee;

        if (feetLeft != null) feetLeft.SetActive(!hideFeet);
        if (feetRight != null) feetRight.SetActive(!hideFeet);
        if (trousers != null) trousers.SetActive(!hideTrouser);
    }

    private void UpdateSpeedMultiplier()
    {
        if (cityBuilder == null)
        {
            currentSpeedMultiplier = 1f;
            return;
        }

        currentSpeedMultiplier = cityBuilder.GetTileSpeedMultiplier(FeetPosition);
    }

    private Grid ResolveGrid()
    {
        if (cityBuilder != null && cityBuilder.tilemap != null)
        {
            if (cityBuilder.tilemap.layoutGrid != null)
                return cityBuilder.tilemap.layoutGrid;

            return cityBuilder.tilemap.GetComponentInParent<Grid>();
        }

        if (tileGrid != null)
            return tileGrid;

        return FindObjectOfType<Grid>();
    }

    private void UpdateGridPosition()
    {
        Grid activeGrid = ResolveGrid();
        if (activeGrid == null) return;

        tileGrid = activeGrid;
        Vector3Int newPosition = activeGrid.WorldToCell(FeetPosition);
        if (snapToGrid && !isMoving)
        {
            Vector3 feetWorldPosition = activeGrid.GetCellCenterWorld(newPosition);
            transform.position = feetWorldPosition - new Vector3(0f, feetOffsetY, 0f);
        }

        currentGridPosition = newPosition;
        gridInitialized = true;
    }

    private void ApplyConstrainedMovement(Vector2 movement)
    {
        if (movement.sqrMagnitude <= 0f)
            return;

        Vector3 startPosition = transform.position;

        if (!Mathf.Approximately(movement.x, 0f))
        {
            Vector3 nextPosition = startPosition + new Vector3(movement.x, 0f, 0f);
            if (CanOccupyWorldPosition(nextPosition))
            {
                transform.position = nextPosition;
            }
            else
            {
                currentVelocity.x = 0f;
            }
        }

        if (!Mathf.Approximately(movement.y, 0f))
        {
            Vector3 nextPosition = transform.position + new Vector3(0f, movement.y, 0f);
            if (CanOccupyWorldPosition(nextPosition))
            {
                transform.position = nextPosition;
            }
            else
            {
                currentVelocity.y = 0f;
            }
        }
    }

    private bool CanOccupyWorldPosition(Vector3 worldPosition)
    {
        if (!blockCityWaterAndMapEdges)
            return true;

        if (cityBuilder == null)
            cityBuilder = FindObjectOfType<CityBuilder>();

        if (cityBuilder == null)
            return true;

        // Feet determine which map cell the player stands on. Let the player
        // wade through ocean while preserving the normal water and edge rules.
        Vector3 feetWorldPosition = worldPosition + new Vector3(0f, feetOffsetY, 0f);
        if (cityBuilder.GetMapElementAtWorldPosition(feetWorldPosition) is OceanTile)
            return true;

        return cityBuilder.CanPlayerOccupyWorldPosition(feetWorldPosition);
    }

    private bool IsStreetWorldPosition(Vector3 worldPosition)
    {
        if (cityBuilder == null)
            cityBuilder = FindObjectOfType<CityBuilder>();

        return cityBuilder != null && cityBuilder.IsStreetWorldPosition(worldPosition);
    }

    private void UpdateNearbyBuildingInfo()
    {
        if (cityBuilder == null)
            cityBuilder = FindObjectOfType<CityBuilder>();

        BuildingInteractionInfo previousBuilding = nearbyBuildingInfo;

        BuildingInteractionInfo currentBuilding = GetNearbyBuildingInfo();

        nearbyBuildingInfo = currentBuilding;
        bool isNearBuildingNow = nearbyBuildingInfo != null;

        if (buildingPreviewUI != null)
        {
            if (isNearBuildingNow && !wasNearBuilding)
            {
                // in UpdateNearbyBuildingInfo(), before Show:
                if (!buildingPreviewUI.gameObject.activeSelf)
                    buildingPreviewUI.gameObject.SetActive(true);
                buildingPreviewUI.Show(nearbyBuildingInfo);
                Debug.Log("[PlayerExplorer] Building preview UI enabled (nearby building)");
            }
            else if (!isNearBuildingNow && wasNearBuilding)
            {
                buildingPreviewUI.Hide();
                buildingPreviewUI.gameObject.SetActive(false);
                Debug.Log("[PlayerExplorer] Building preview UI disabled (no longer adjacent)");
            }
            else if (isNearBuildingNow && wasNearBuilding && previousBuilding != nearbyBuildingInfo)
            {
                buildingPreviewUI.Show(nearbyBuildingInfo);
                Debug.Log($"[PlayerExplorer] Building preview UI updated for: {nearbyBuildingInfo.BuildingName}");
            }
        }

        if (previousBuilding != nearbyBuildingInfo)
        {
            OnNearbyBuildingChanged?.Invoke(nearbyBuildingInfo);

            if (logNearbyBuilding)
            {
                if (isNearBuildingNow && previousBuilding == null)
                {
                    Debug.Log($"[PlayerExplorer] Player adjacent to building: {nearbyBuildingInfo.BuildingName} (ID: {nearbyBuildingInfo.BuildingId})");
                }
                else if (!isNearBuildingNow && previousBuilding != null)
                {
                    Debug.Log($"[PlayerExplorer] Player no longer adjacent to building at {currentGridPosition}");
                }
            }
        }

        wasNearBuilding = isNearBuildingNow;
    }

    private BuildingInteractionInfo GetNearbyBuildingInfo()
    {
        if (cityBuilder == null)
            return null;

        // Exit and bridge interaction cells can be walkable, so allow an
        // interaction registered on the player's own cell as well.
        BuildingInteractionInfo currentCellBuilding = cityBuilder.GetBuildingAtCell(currentGridPosition);
        if (currentCellBuilding != null)
            return currentCellBuilding;

        Vector3Int[] adjacentOffsets =
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0),
            new Vector3Int(0, -1, 0)
        };

        foreach (Vector3Int offset in adjacentOffsets)
        {
            Vector3Int adjacentCell = currentGridPosition + offset;
            BuildingInteractionInfo buildingInfo = cityBuilder.GetBuildingAtCell(adjacentCell);
            if (buildingInfo != null)
                return buildingInfo;
        }

        return null;
    }

    /// <summary>
    /// Movement tint + left/right mirroring.
    /// Mirrors by absolute X so it can't flip-flop on consecutive frames.
    /// </summary>
    private void UpdateVisuals()
    {
        if (spriteRenderer == null) return;

        // Color tint
        if (isMoving)
            spriteRenderer.color = Color.Lerp(spriteRenderer.color, movingColor, Time.deltaTime * 5f);
        else
            spriteRenderer.color = Color.Lerp(spriteRenderer.color, defaultColor, Time.deltaTime * 5f);

        // Horizontal mirroring: ( -|x| , |y| , |z| ) when moving left, ( |x| , |y| , |z| ) when moving right.
        if (Mathf.Abs(currentVelocity.x) > 0.1f)
        {
            Vector3 scale = transform.localScale;
            float absX = Mathf.Abs(scale.x);
            scale.x = currentVelocity.x < 0f ? -absX : absX;
            transform.localScale = scale;
        }
    }

    private IEnumerator ResetPositionRoutine()
    {
        inputEnabled = false;
        currentVelocity = Vector2.zero;
        targetVelocity = Vector2.zero;

        float fadeTime = 0.2f;
        float elapsed = 0;
        Color startColor = spriteRenderer.color;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        transform.position = Vector3.zero;
        UpdateGridPosition();

        elapsed = 0;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeTime);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        spriteRenderer.color = startColor;
        inputEnabled = true;
    }

    #endregion

    #region Optional: Grid Interaction Helpers

    public bool IsAdjacentTo(Vector3Int targetPosition)
    {
        return Mathf.Abs(currentGridPosition.x - targetPosition.x) + Mathf.Abs(currentGridPosition.y - targetPosition.y) == 1;
    }

    public Vector3Int GetDirectionTo(Vector3Int targetPosition)
    {
        return new Vector3Int(
            Mathf.Clamp(targetPosition.x - currentGridPosition.x, -1, 1),
            Mathf.Clamp(targetPosition.y - currentGridPosition.y, -1, 1),
            0
        );
    }

    public float GetCurrentSpeed()
    {
        return currentVelocity.magnitude;
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    #endregion

    private void TryPlayFootstep()
    {
        if (footstepClip == null)
        {
            Debug.LogWarning("[PlayerExplorer] Footstep skipped: footstepClip not assigned.");
            return;
        }

        if (currentWadingStage != WadingStage.Dry)
        {
            footstepTimer = 0f;
            return;
        }

        if (!isMoving)
        {
            footstepTimer = 0f;
            return; // expected — no log, this is normal idle
        }

        if (currentVelocity.sqrMagnitude < 0.01f)
        {
            footstepTimer = 0f;
            return; // expected — deceleration tail, no log
        }

        bool runningNow = currentVelocity.magnitude > (runSpeed * 0.7f);
        float interval = runningNow ? footstepIntervalRun : footstepIntervalWalk;
        float pitch = runningNow ? footstepPitchRun : footstepPitchWalk;

        footstepTimer += Time.fixedDeltaTime;
        if (footstepTimer < interval) return;

        footstepTimer = 0f;

        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("[PlayerExplorer] Footstep skipped: AudioManager.Instance is null.");
            return;
        }

        AudioManager.Instance.PlaySFX(footstepClip, footstepVolume, pitch);
    }

    public bool TrySnapToWalkableTile(float maxRadiusCells = 20f)
    {
        Grid g = ResolveGrid();
        if (g == null || cityBuilder == null) return false;

        Vector3Int origin = g.WorldToCell(FeetPosition);
        int maxR = Mathf.CeilToInt(maxRadiusCells);

        for (int r = 0; r <= maxR; r++)
        {
            for (int dx = -r; dx <= r; dx++)
                for (int dy = -r; dy <= r; dy++)
                {
                    if (Mathf.Abs(dx) != r && Mathf.Abs(dy) != r) continue; // ring only
                    Vector3Int cell = new Vector3Int(origin.x + dx, origin.y + dy, origin.z);
                    Vector3 world = g.GetCellCenterWorld(cell);
                    if (cityBuilder.CanPlayerOccupyWorldPosition(world))
                    {
                        // snap feet onto this cell
                        transform.position = world - new Vector3(0f, feetOffsetY, 0f);
                        UpdateGridPosition();
                        return true;
                    }
                }
        }

        Debug.LogError($"[PlayerExplorer] No walkable tile within {maxR} cells of {origin}");
        return false;
    }
}
