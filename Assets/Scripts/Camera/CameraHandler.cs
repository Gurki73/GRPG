using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraHandler : MonoBehaviour
{
    public Image PanModeIndicator;
    public Image ZoomModeIndicator;

    public enum CameraInputMode { Pan, Zoom }

    private static CameraHandler _instance;
    public static CameraHandler Instance { get { return _instance; } }
    public const float CameraZ = -20f;

    // CameraHandler.cs
    public bool CanPan => isPanable;
    public bool CanZoom => isZoomable;
    public bool IsCameraInputAllowed => currentCameraModeType == CameraModeType.City || currentCameraModeType == CameraModeType.World;

    [Header("Camera Follow Settings")]
    [SerializeField] private Transform playerPosition;
    [SerializeField] private bool updateFollowTargetAtRuntime = false;

    [Header("Input Sub-Mode (R-stick)")]
    [SerializeField] private CameraInputMode inputMode = CameraInputMode.Pan;
    public CameraInputMode InputMode => inputMode;
    public event Action<CameraInputMode> OnInputModeChanged;

    public void ToggleInputMode()
    {
        inputMode = inputMode == CameraInputMode.Pan ? CameraInputMode.Zoom : CameraInputMode.Pan;
        RefreshInputModeIndicators();
        OnInputModeChanged?.Invoke(inputMode);
    }

    public void SetInputMode(CameraInputMode mode)
    {
        if (inputMode == mode) return;
        inputMode = mode;
        RefreshInputModeIndicators();
        OnInputModeChanged?.Invoke(inputMode);
    }

    private void RefreshInputModeIndicators()
    {
        if (PanModeIndicator != null)
            PanModeIndicator.gameObject.SetActive(inputMode == CameraInputMode.Pan);

        if (ZoomModeIndicator != null)
            ZoomModeIndicator.gameObject.SetActive(inputMode == CameraInputMode.Zoom);
    }

    public Transform PlayerPosition
    {
        get { return playerPosition; }
        set
        {
            if (value != null)
            {
                playerPosition = value;
                PlayerRigidbody = playerPosition.GetComponent<Rigidbody2D>();
                if (PlayerRigidbody == null)
                {
                    Debug.LogWarning($"No Rigidbody2D found on new follow target: {playerPosition.name}");
                }
                else
                {
                    Debug.Log($"Camera now following: {playerPosition.name}");
                }
            }
            else
            {
                Debug.LogWarning("Attempted to set null follow target!");
            }
        }
    }

    // Simplified enum for what you actually need
    public enum CameraModeType
    {
        World,      // Plattformer (side-scroller style)
        City,       // City navigation with full smooth follow
        Combat,     // Static combat screen with shake effects
        Locked      // Static screens (shops, restaurants, etc.)
    }

    [Header("Camera Mode Settings")]
    [SerializeField] private CameraModeType currentCameraModeType = CameraModeType.World;
    [SerializeField] private bool updateModeAtRuntime = false;

    private ICameraMode currentMode;
    private CombatCameraMode combatMode; // Reference for shake effects
    private Dictionary<CameraModeType, ICameraMode> modeCache;

    public Transform Caves;
    private Rigidbody2D PlayerRigidbody;
    private bool isFollowingPlayer = false;
    private bool isZoomable = false;
    private bool isPanable = false;
    private float Parallax_X_Midground = CityConstants.CameraParallaxSpeedMidground;

    public const string boundaryTag = "CameraBoundary";
    public const float zoomSpeed = CityConstants.CameraZoomSpeed;
    public const float minZoom = CityConstants.CameraMinZoom;
    public const float maxZoom = CityConstants.CameraMaxZoom;
    private Vector3 minBoundary;
    private Vector3 maxBoundary;
    private Vector2 mapWorldMin;
    private Vector2 mapWorldMax;
    private bool hasMapBoundaries = false;
    private Vector3 previousCameraPosition;
    public Vector3 PreviousCameraPosition { get { return previousCameraPosition; } }
    private Vector3 ScreenSize;
    private Camera mainCamera;
    public float defaultZoom = CityConstants.CameraDefaultZoom;

    // Anchor support for fixed camera positions (for City mode shops)
    private bool useAnchorConstraints = false;
    private bool anchorIsStatic = false;
    private Vector3 anchorPosition;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        mainCamera = gameObject.GetComponent<Camera>();

        modeCache = new Dictionary<CameraModeType, ICameraMode>();
    }

    private void Start()
    {
        if (playerPosition == null)
        {
            Debug.LogWarning("No follow target assigned! Trying to find GameObject with tag 'Player'...");
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerPosition = playerObj.transform;
                Debug.Log($"Auto-assigned follow target: {playerPosition.name}");
            }
            else
            {
                Debug.LogError("No follow target assigned and no GameObject with 'Player' tag found!");
                return;
            }
        }

        PlayerRigidbody = playerPosition.GetComponent<Rigidbody2D>();
        if (PlayerRigidbody == null)
        {
            Debug.LogWarning($"No rigidbody2D found on follow target: {playerPosition.name}. Camera follow might not work correctly.");
        }

        if (hasMapBoundaries)
        {
            RecalculateMapBoundaryClamp();
        }
        else
        {
            ClearBoundaries();
        }

        previousCameraPosition = transform.position;
        ScreenSize = SpriteManager.GetScreenSize();

        SetCameraMode(currentCameraModeType);
        RefreshInputModeIndicators();
    }

    public void SetAnchorConstraints(bool isStatic)
    {
        useAnchorConstraints = true;
        anchorIsStatic = isStatic;
        anchorPosition = transform.position;

        if (isStatic)
        {
            isFollowingPlayer = false;
            isPanable = false;
        }
        else
        {
            isPanable = true;
        }
    }

    public void ClearAnchorConstraints()
    {
        useAnchorConstraints = false;
    }

    private void LateUpdate()
    {
        if (updateModeAtRuntime)
        {
            SetCameraMode(currentCameraModeType);
        }

        // Handle combat shake effects
        if (currentMode is CombatCameraMode combatModeRef)
        {
            combatModeRef.UpdateShake(this);
        }

        if (useAnchorConstraints && anchorIsStatic)
        {
            transform.position = anchorPosition;
            return;
        }

        if (!isFollowingPlayer || currentMode == null || playerPosition == null) return;

        Vector3 targetPos = currentMode.GetCameraPosition(this);
        Vector3 unclamped = targetPos;
        targetPos = GetClampedPosition(targetPos);

        if (currentMode is CityCameraMode city && targetPos != unclamped)
            city.ResetVelocity();   // ← add this to CityCameraMode

        if (useAnchorConstraints && !anchorIsStatic)
        {
            targetPos = Vector3.ClampMagnitude(targetPos - anchorPosition, 5f) + anchorPosition;
        }

        transform.position = targetPos;
        Vector3 p = transform.position;
        p.z = CameraZ;
        transform.position = p;
        previousCameraPosition = transform.position;

        float deltaX = transform.position.x - previousCameraPosition.x;

        if (Caves != null)
        {
            float parallaxX = deltaX * GetParallaxMidground();
            Caves.Translate(-parallaxX, 0, 0, Space.World);
        }
    }

    public void SetCameraMode(CameraModeType modeType)
    {
        currentCameraModeType = modeType;

        if (!modeCache.ContainsKey(modeType))
        {
            ICameraMode newMode = CreateCameraMode(modeType);
            if (newMode != null)
            {
                modeCache[modeType] = newMode;
                if (newMode is CombatCameraMode combatModeRef)
                {
                    combatMode = combatModeRef;
                }
            }
            else
            {
                Debug.LogError($"Failed to create camera mode: {modeType}");
                return;
            }
        }

        currentMode = modeCache[modeType];
        ApplyModeSettings(modeType);

        Debug.Log($"Camera mode changed to: {modeType}");
    }

    private ICameraMode CreateCameraMode(CameraModeType modeType)
    {
        switch (modeType)
        {
            case CameraModeType.World:
                return new SideScrollerCameraMode();
            case CameraModeType.City:
                return new CityCameraMode();
            case CameraModeType.Combat:
                return new CombatCameraMode();
            case CameraModeType.Locked:
                return new LockedCameraMode();
            default:
                Debug.LogWarning($"Unknown camera mode: {modeType}, falling back to World mode");
                return new SideScrollerCameraMode();
        }
    }

    private void ApplyModeSettings(CameraModeType modeType)
    {
        ClearAnchorConstraints();

        switch (modeType)
        {
            case CameraModeType.World:
                isFollowingPlayer = true;
                isZoomable = false;  // World/SideScroller typically no zoom
                isPanable = false;
                break;
            case CameraModeType.City:
                isFollowingPlayer = true;
                isZoomable = true;   // City allows zoom
                isPanable = true;    // City allows pan
                break;
            case CameraModeType.Combat:
                isFollowingPlayer = false;
                isZoomable = false;
                isPanable = false;
                defaultZoom = 5f;    // Closer zoom for combat
                break;
            case CameraModeType.Locked:
                isFollowingPlayer = false;
                isZoomable = false;
                isPanable = false;
                break;
        }
    }

    // Public method to trigger combat shake
    public void ShakeCamera(float duration, float magnitude)
    {
        if (combatMode != null)
        {
            combatMode.TriggerShake(duration, magnitude);
        }
        else
        {
            // Fallback to old shake method if not in combat mode
            StartCoroutine(Shake(duration, magnitude));
        }
    }

    // Legacy shake for non-combat modes
    IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPosition = transform.localPosition;
        float elapsed = 0.0f;
        while (elapsed < duration)
        {
            float x = DynamicRandom.GetRandomFloatInRange(-1f, 1f) * magnitude;
            float y = DynamicRandom.GetRandomFloatInRange(-1f, 1f) * magnitude;
            transform.localPosition = new Vector3(transform.localPosition.x + x, transform.localPosition.y + y, originalPosition.z);

            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
    }

    // Keep all your existing methods (SetPlayerFollowing, SetCameraMovement, boundaries, manual controls, etc.)
    public void SetPlayerFollowing(bool shouldFollowPlayer)
    {
        if (!useAnchorConstraints || !anchorIsStatic)
        {
            isFollowingPlayer = shouldFollowPlayer;
        }
    }

    public void SetParallaxSpeedMidground(float speed)
    {
        Parallax_X_Midground = speed;
    }

    public void SetCameraMovement(bool isZoom, bool isPan, bool isPlayerVisible)
    {
        if (!useAnchorConstraints || !anchorIsStatic)
        {
            isFollowingPlayer = isPlayerVisible;
            isZoomable = isZoom;
            isPanable = isPan;
        }
    }

    public void ZoomAnalog(float v, bool invertY = true)
    {
        if (invertY) v = -v;   // stick-up = zoom in (smaller ortho size)
        if (Mathf.Abs(v) < 0.15f) return;

        float newZoom = mainCamera.orthographicSize + v * zoomSpeed * Time.deltaTime;
        mainCamera.orthographicSize = Mathf.Clamp(newZoom, minZoom, maxZoom);
        RecalculateMapBoundaryClamp();
        ClampCameraToBoundaries();
    }

    public float GetParallaxMidground() { return Parallax_X_Midground; }

    // Keep all your boundary and manual control methods here...
    // Keep all your boundary and manual control methods here...
    public void UpdateBoundariesForMap(Vector2 tileGridMin, Vector2 tileGridMax)
    {
        SetMapBoundaries(tileGridMin, tileGridMax, true);
    }

    public void SetMapBoundaries(Vector2 worldMin, Vector2 worldMax, bool centerCamera)
    {
        mapWorldMin = Vector2.Min(worldMin, worldMax);
        mapWorldMax = Vector2.Max(worldMin, worldMax);
        hasMapBoundaries = true;

        ClampOrthographicSizeToMap();
        RecalculateMapBoundaryClamp();

        if (centerCamera)
        {
            Vector2 mapCenter = (mapWorldMin + mapWorldMax) * 0.5f;
            transform.position = GetClampedPosition(new Vector3(mapCenter.x, mapCenter.y, transform.position.z));
        }
        else
        {
            ClampCameraToBoundaries();
        }
    }

    public void ClearBoundaries()
    {
        hasMapBoundaries = false;
        minBoundary = new Vector3(float.MinValue, float.MinValue, transform.position.z);
        maxBoundary = new Vector3(float.MaxValue, float.MaxValue, transform.position.z);
    }

    private void RecalculateMapBoundaryClamp()
    {
        if (!hasMapBoundaries || mainCamera == null)
            return;

        ClampOrthographicSizeToMap();

        float halfScreenWidth = mainCamera.aspect * mainCamera.orthographicSize;
        float halfScreenHeight = mainCamera.orthographicSize;

        float mapCenterX = (mapWorldMin.x + mapWorldMax.x) * 0.5f;
        float mapCenterY = (mapWorldMin.y + mapWorldMax.y) * 0.5f;

        float minX = mapWorldMin.x + halfScreenWidth;
        float maxX = mapWorldMax.x - halfScreenWidth;
        float minY = mapWorldMin.y + halfScreenHeight;
        float maxY = mapWorldMax.y - halfScreenHeight;

        if (minX > maxX)
        {
            minX = mapCenterX;
            maxX = mapCenterX;
        }

        if (minY > maxY)
        {
            minY = mapCenterY;
            maxY = mapCenterY;
        }

        minBoundary = new Vector3(minX, minY, transform.position.z);
        maxBoundary = new Vector3(maxX, maxY, transform.position.z);
    }

    private void ClampOrthographicSizeToMap()
    {
        if (!hasMapBoundaries || mainCamera == null)
            return;

        float mapWidth = mapWorldMax.x - mapWorldMin.x;
        float mapHeight = mapWorldMax.y - mapWorldMin.y;
        float maxSizeInsideMap = Mathf.Min(mapHeight * 0.5f, mapWidth / (2f * mainCamera.aspect));

        if (maxSizeInsideMap <= 0f)
            return;

        mainCamera.orthographicSize = Mathf.Min(mainCamera.orthographicSize, maxSizeInsideMap);
    }

    public void UpdateBoundaries()
    {
        GameObject[] boundaryObjects = GameObject.FindGameObjectsWithTag(boundaryTag);

        if (boundaryObjects.Length > 0)
        {
            Transform boundaryTransform = boundaryObjects[0].transform;

            Transform leftBoundary = boundaryTransform.Find("left");
            Transform rightBoundary = boundaryTransform.Find("right");
            Transform topBoundary = boundaryTransform.Find("top");
            Transform bottomBoundary = boundaryTransform.Find("bottom");

            if (leftBoundary != null && rightBoundary != null && topBoundary != null && bottomBoundary != null)
            {
                float halfScreenWidth = mainCamera.aspect * mainCamera.orthographicSize;
                float halfScreenHeight = mainCamera.orthographicSize;

                minBoundary.x = leftBoundary.position.x + halfScreenWidth;
                maxBoundary.x = rightBoundary.position.x - halfScreenWidth;
                minBoundary.y = bottomBoundary.position.y + halfScreenHeight;
                maxBoundary.y = topBoundary.position.y - halfScreenHeight;
            }
            else
            {
                Debug.LogWarning("Boundary child objects are missing!");
            }
        }
        else
        {
            Debug.LogWarning("No camera boundary GameObjects found with the tag: " + boundaryTag);
        }
    }


    public void PanManual(float horizontalInput, float verticalInput, bool invertXAxis = true)
    {
        // If invertXAxis is true: stick right → camera moves left (world scrolls right).
        // If false: stick right → camera moves right (classic RTS feel).
        float h = invertXAxis ? -horizontalInput : horizontalInput;

        if (h > 0) MoveManualRight();
        if (h < 0) MoveManualLeft();
        if (verticalInput > 0) MoveManualUp();
        if (verticalInput < 0) MoveManualDown();
    }

    private void NotifyManualCameraInput()
    {
        if (!useAnchorConstraints || !anchorIsStatic)
        {
            isFollowingPlayer = false;
        }
    }

    // Analog pan: magnitude-sensitive, frame-rate independent.
    // h, v are raw stick axes in [-1, 1].
    public void PanManualAnalog(float h, float v, bool invertXAxis = false)
    {
        if (invertXAxis) h = -h;

        const float deadzone = 0.15f;
        if (Mathf.Abs(h) < deadzone) h = 0f;
        if (Mathf.Abs(v) < deadzone) v = 0f;
        if (h == 0f && v == 0f) return;

        NotifyManualCameraInput();

        // Clamp magnitude to 1 so diagonal isn't faster than cardinal.
        Vector2 axis = new Vector2(h, v);
        if (axis.sqrMagnitude > 1f) axis = axis.normalized;

        float speed = CityConstants.CameraManualMoveSpeed * 0.5f * Time.deltaTime;
        transform.Translate(axis.x * speed, axis.y * speed, 0f);
        ClampCameraToBoundaries();
    }

    private Vector3 GetClampedPosition(Vector3 position)
    {
        if (hasMapBoundaries)
        {
            RecalculateMapBoundaryClamp();
        }

        Vector3 clampedPosition = position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minBoundary.x, maxBoundary.x);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minBoundary.y, maxBoundary.y);
        return clampedPosition;
    }

    private void ClampCameraToBoundaries()
    {
        if (hasMapBoundaries)
        {
            RecalculateMapBoundaryClamp();
        }

        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minBoundary.x, maxBoundary.x);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minBoundary.y, maxBoundary.y);
        transform.position = clampedPosition;
    }

    public void MoveManualLeft()
    {
        transform.Translate(-CityConstants.CameraManualMoveSpeed, 0, 0);
        ClampCameraToBoundaries();
    }

    public void MoveManualRight()
    {
        transform.Translate(CityConstants.CameraManualMoveSpeed, 0, 0);
        ClampCameraToBoundaries();
    }

    public void MoveManualUp()
    {
        transform.Translate(0, CityConstants.CameraManualMoveSpeed, 0);
        ClampCameraToBoundaries();
    }

    public void MoveManualDown()
    {
        transform.Translate(0, -CityConstants.CameraManualMoveSpeed, 0);
        ClampCameraToBoundaries();
    }

    public void MoveManualCenter()
    {
        if (playerPosition == null) { Debug.LogWarning("No follow target"); return; }

        Vector3 newPos = new Vector3(
            playerPosition.position.x,
            playerPosition.position.y,   // ← was 0.00f
            CameraZ);                    // ← was -20 (fine, but centralize)
        transform.position = newPos;
        previousCameraPosition = newPos;
        isFollowingPlayer = true;        // ← THE FIX: resume follow
        ClampCameraToBoundaries();
    }

    public void ZoomInManual()
    {
        float newZoom = mainCamera.orthographicSize;
        newZoom = newZoom + zoomSpeed;
        if (newZoom > maxZoom) newZoom = maxZoom;
        mainCamera.orthographicSize = newZoom;
        RecalculateMapBoundaryClamp();
        ClampCameraToBoundaries();
    }

    public void ZoomOutManual()
    {
        float newZoom = mainCamera.orthographicSize;
        newZoom = newZoom - zoomSpeed;
        if (newZoom < minZoom) newZoom = minZoom;
        mainCamera.orthographicSize = newZoom;
        RecalculateMapBoundaryClamp();
        ClampCameraToBoundaries();
    }

    public void ResetZoomManual()
    {
        mainCamera.orthographicSize = defaultZoom;
        RecalculateMapBoundaryClamp();
        ClampCameraToBoundaries();
    }

    public string GetCurrentModeName()
    {
        return currentCameraModeType.ToString();
    }

    // Refresh the camera mode (reapply current mode)
    public void RefreshCameraMode()
    {
        SetCameraMode(currentCameraModeType);
        Debug.Log($"Camera mode refreshed to: {GetCurrentModeName()}");
    }

    // Set follow target by tag
    public void SetFollowTargetByTag(string tag)
    {
        GameObject targetObj = GameObject.FindGameObjectWithTag(tag);
        if (targetObj != null)
        {
            PlayerPosition = targetObj.transform;
            Debug.Log($"Camera now following: {targetObj.name} (found by tag '{tag}')");
        }
        else
        {
            Debug.LogWarning($"No GameObject found with tag '{tag}'");
        }
    }

    // Set follow target by name
    public void SetFollowTargetByName(string name)
    {
        GameObject targetObj = GameObject.Find(name);
        if (targetObj != null)
        {
            PlayerPosition = targetObj.transform;
            Debug.Log($"Camera now following: {targetObj.name} (found by name)");
        }
        else
        {
            Debug.LogWarning($"No GameObject found with name '{name}'");
        }
    }

    // Get current follow target name (useful for debugging)
    public string GetCurrentFollowTargetName()
    {
        if (playerPosition == null) return "No Target";
        return playerPosition.name;
    }

}
