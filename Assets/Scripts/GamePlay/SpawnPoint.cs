using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint
{
    public enum SpawnType {  Enemy, Obstacle, Pickup, Platform }

    public Vector3 position;         // Position of the spawn point
    public SpawnType spawnType;      // Type of object to spawn (enemy, obstacle, etc.)

    public SpawnPoint(Vector3 position, SpawnType spawnType)
    {
        this.position = position;
        this.spawnType = spawnType;
    }
}
