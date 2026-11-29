using UnityEngine;

/// <summary>
/// Core interface for all player controllers
/// </summary>
public interface IPlayerController
{
    // Core movement
    void Move(float horizontal, float vertical, bool jump);
    void ResetPlayerPosition();

    // Input control
    void SetInputEnabled(bool enabled);

    // Speed management
    void SetRunSpeedMultiplier(float multiplier);
    float GetRunSpeedMultiplier();

    // State
    PlayerController.PlayerState GetPlayerState();

    // Properties
    Transform transform { get; }
    GameObject gameObject { get; }
}

/// <summary>
/// Extended interface for platformer-style controllers with advanced movement states
/// </summary>
public interface IPlatformerController : IPlayerController
{
    // Platformer-specific states
    bool IsGrounded { get; }
    bool IsInWater { get; }
    Vector2 GetVelocity();

    // Movement parameters
    float GetWalkingSpeed();
    float GetRunningSpeed();

    // State transitions (optional for advanced control)
    void ForceState(PlayerController.PlayerState state);

    // Visual feedback
    void SetFaceDirection(FaceDirection direction);
}

/// <summary>
/// Extended interface for exploration-style controllers with grid-based movement
/// </summary>
public interface IExplorerController : IPlayerController
{
    // Grid-based positioning
    Vector3Int GetCurrentGridPosition();
    void TeleportToGridPosition(Vector3Int gridPosition);
    bool IsAdjacentTo(Vector3Int targetPosition);
    Vector3Int GetDirectionTo(Vector3Int targetPosition);

    // Building interaction
    bool TryGetNearbyBuilding(out BuildingInteractionInfo buildingInfo);
    BuildingInteractionInfo GetNearbyBuildingInfo();

    // Movement info
    bool IsMoving();
    float GetCurrentSpeed();
}

/// <summary>
/// Adapter to make PlayerExplorer compatible with IPlatformerController
/// </summary>
public class PlayerExplorerAdapter : MonoBehaviour, IPlatformerController
{
    private PlayerExplorer explorer;

    void Awake()
    {
        explorer = GetComponent<PlayerExplorer>();
        if (explorer == null)
        {
            Debug.LogError("PlayerExplorerAdapter requires PlayerExplorer component!");
        }
    }

    // IPlayerController implementation
    public void Move(float horizontal, float vertical, bool jump)
    {
        explorer?.Move(horizontal, vertical, jump);
    }

    public void ResetPlayerPosition()
    {
        explorer?.ResetPlayerPosition();
    }

    public void SetInputEnabled(bool enabled)
    {
        explorer?.SetInputEnabled(enabled);
    }

    public void SetRunSpeedMultiplier(float multiplier)
    {
        explorer?.SetRunSpeedMultiplier(multiplier);
    }

    public float GetRunSpeedMultiplier()
    {
        return explorer?.GetRunSpeedMultiplier() ?? 1f;
    }

    public PlayerController.PlayerState GetPlayerState()
    {
        // Map Explorer states to Platformer states
        if (explorer == null) return PlayerController.PlayerState.Waiting;

        if (explorer.IsMoving())
        {
            // Check if running based on speed
            if (explorer.GetCurrentSpeed() > explorer.runSpeedMultiplier * 0.7f)
            {
                return PlayerController.PlayerState.Running;
            }
            return PlayerController.PlayerState.Walking;
        }

        return PlayerController.PlayerState.Waiting;
    }

    // IPlatformerController implementation
    public bool IsGrounded => true; // Explorer is always "grounded"
    public bool IsInWater => false; // Water handled by CityBuilder

    public Vector2 GetVelocity()
    {
        if (explorer == null) return Vector2.zero;
        float speed = explorer.GetCurrentSpeed();
        // Estimate direction from visual flip
        Vector3 dir = explorer.transform.right;
        return dir * speed;
    }

    public float GetWalkingSpeed()
    {
        return explorer != null ? explorer.WalkSpeedForAdapter : 10f;
    }

    public float GetRunningSpeed()
    {
        return explorer != null ? explorer.RunSpeedForAdapter : 25f;
    }

    public void ForceState(PlayerController.PlayerState state)
    {
        // For Explorer, we map to appropriate behavior
        switch (state)
        {
            case PlayerController.PlayerState.Waiting:
                explorer?.SetInputEnabled(false);
                break;
            case PlayerController.PlayerState.Walking:
                explorer?.SetInputEnabled(true);
                break;
            case PlayerController.PlayerState.Running:
                explorer?.SetInputEnabled(true);
                break;
            default:
                break;
        }
    }

    public void SetFaceDirection(FaceDirection direction)
    {
        if (explorer == null || explorer.SpriteRendererForAdapter == null) return;

        // Map FaceDirection to sprite flip
        switch (direction)
        {
            case FaceDirection.right:
                explorer.SpriteRendererForAdapter.flipX = false;
                break;
            case FaceDirection.front:
                explorer.SpriteRendererForAdapter.flipX = false;
                break;
            case FaceDirection.back:
                explorer.SpriteRendererForAdapter.flipX = true;
                break;
        }
    }
}