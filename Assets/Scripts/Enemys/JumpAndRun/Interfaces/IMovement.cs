using UnityEngine;

public interface IMovement
{
    bool CanUse(MovementConfig config);

    void Configure(MovementConfig config);
}
