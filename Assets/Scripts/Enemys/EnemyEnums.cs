public enum PossibleEnemyMovements { Walk, Swim, Fly, Hover, Roll, Slither, Propel, Dart, Climb, Leap, Phase, Teleport }
public enum PossibleEnemyColliders { Body, Head, Vision, NearBy, Feet }
public enum SimpleAnimationType { None, Pump, Squish, Flicker, Hop, Shiver, Roll, Rock, Shake, FlipLoop, Sink, Rise }
public enum EnemySpawnPoint { Ground, TopGround, BothGrounds, Platform, Sky, Dungeon, CaveEntrance, MidAir}
public enum EnemyCollector { offCamera, sky , EdgeCover, Time }

public enum PossibleAnimations { Simple, Flickerbook, Riged, PartikelEffect, Compound, Shader }
public enum ObjectLayer
{
    Player, Walls, Ladder, Ground, Grabable, Platform, CaveEntrance, Water, Pit, Enemy,
    EdgeCover, Smoke, Street, Building, Interactive, Weather, Invisible
}

public enum ObjectTag { None, Cave, Valley, Hill, Entrance, Exit, Rope }

public enum TriggerAction
{
    ToIdle, ToMove, ToPrepare, ToAttack, ToPatrol, ToVanish, DealMinorHarm, ToCombat,
    DealHarmAndCombat, DealSevereHarm, ConsumeTime
}

public static class EnemyStateAssetPaths
{
    public const string BaseFolder = "Assets/Resources/Enemies/";
    public const string IdleStateDataFolder = BaseFolder + "IdleStates/";
    public const string MoveStateDataFolder = BaseFolder + "MoveState/";
    public const string PatrolStateDataFolder = BaseFolder + "PatrolState/";
    public const string AttackStateDataFolder = BaseFolder + "AttackState/";
    public const string PrepareStateDataFolder = BaseFolder + "PrepareState/";
    public const string VanishStateDataFolder = BaseFolder + "VanishState/";

    public static string GetEnemyAssetPath(string enemyName)
    {
        return BaseFolder + "Enemies/" + "enemy_" + enemyName + ".asset";
    }

    public static string GetStateAssetPath(string enemyName, string stateType)
    {
        string folderPath = stateType switch
        {
            "Idle" => IdleStateDataFolder,
            "Move" => MoveStateDataFolder,
            "Patrol" => PatrolStateDataFolder,
            "Attack" => AttackStateDataFolder,
            "Prepare" => PrepareStateDataFolder,
            "Vanish" => VanishStateDataFolder,
            _ => null
        };

        return $"{folderPath}enemy_{enemyName}_{stateType}State.asset";
    }
}