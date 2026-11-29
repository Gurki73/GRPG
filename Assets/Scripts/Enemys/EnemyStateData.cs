using UnityEngine;

public class EnemyStateData : ScriptableObject
{
    [SerializeField][Range(1, 5)] public int level;
    [SerializeField] public EnemyState[] states;

    [SerializeField] public EnemySpawnPoint[] spawner;

    [SerializeField] public EnemyCollector collector;

    [SerializeField] public Location location;

    [SerializeField] public Weather weather;
    [SerializeField] public bool darkOnly;

    [SerializeField] public bool isTinted;

}

[CreateAssetMenu(fileName = "IdleStateData", menuName = "Enemy/IdleStateData", order = 1)]
public class IdleStateData : ScriptableObject

{
    [SerializeField] public Sprite[] imgs;
    [SerializeField] public PossibleAnimations Animation;
    [SerializeField] public TriggerAction[] TriggeredAction;
    [SerializeField] public PossibleEnemyMovements Moves;
    [SerializeField] public ObjectLayer[] TriggerdByLayer;
    [SerializeField] public ObjectTag[] TriggeredByTag;
    [SerializeField] public SimpleAnimationType simpleAnimationType;
    [SerializeField] public SimpleEnemyAnimation simpleAnimationData;
}
[CreateAssetMenu(fileName = "MoveStateData", menuName = "Enemy/MoveStateData", order = 2)]
public class MoveStateData : ScriptableObject
{
    [SerializeField] public Sprite[] imgs;
    public Vector3[] directions;
    public float[] speeds;

    [SerializeField] public PossibleEnemyMovements Moves;
    [SerializeField] public PossibleAnimations Animation;
    [SerializeField] public Event TriggeredByEvent;
    [SerializeField] public ObjectLayer[] TriggerdByLayer;
    [SerializeField] public ObjectTag[] TriggeredByTag;
    [SerializeField] public PossibleEnemyColliders Collider;
    [SerializeField] public SimpleAnimationType simpleAnimationType;
    [SerializeField] public SimpleEnemyAnimation simpleAnimationData;
}

[CreateAssetMenu(fileName = "PatrolStateData", menuName = "Enemy/PatrolStateData", order = 3)]
public class PatrolStateData : ScriptableObject
{
    [SerializeField] public Sprite[] imgs;
    public bool useRelativeWaypoints;
    public Vector3[] directions;
    public float[] speeds;
    [SerializeField] public PossibleEnemyMovements Moves;
    [SerializeField] public PossibleAnimations Animation;

    [SerializeField] public ObjectLayer[] TriggerdByLayer;
    [SerializeField] public ObjectTag[] TriggeredByTag;
    [SerializeField] public PossibleEnemyColliders Collider;
    [SerializeField] public SimpleAnimationType simpleAnimationType;
    [SerializeField] public SimpleEnemyAnimation simpleAnimationData;

}

[CreateAssetMenu(fileName = "AttackStateData", menuName = "Enemy/AttackStateData", order = 4)]
public class AttackStateData : ScriptableObject
{
    [SerializeField] public Sprite[] imgs;
    public Vector3[] directions;
    public float[] speeds;
    public int damageDealt;
    public float dashSpeed;
    [SerializeField] public PossibleEnemyMovements Moves;
    [SerializeField] public PossibleAnimations Animation;
    [SerializeField] public ObjectLayer[] TriggerdByLayer;
    [SerializeField] public ObjectTag[] TriggeredByTag;

    [SerializeField] public PossibleEnemyColliders Collider;
    [SerializeField] public SimpleAnimationType simpleAnimationType;
    [SerializeField] public SimpleEnemyAnimation simpleAnimationData;
}

[CreateAssetMenu(fileName = "PrepareStateData", menuName = "Enemy/PrepareStateData", order = 5)]
public class PrepareStateData : ScriptableObject
{
    [SerializeField] public Sprite[] imgs;
    public Vector3[] directions;
    public float[] speeds;

    [SerializeField] public PossibleEnemyMovements Moves;
    [SerializeField] public PossibleAnimations Animation;

    [SerializeField] public ObjectLayer[] TriggerdByLayer;
    [SerializeField] public ObjectTag[] TriggeredByTag;

    [SerializeField] public PossibleEnemyColliders Collider;
    [SerializeField] public SimpleAnimationType simpleAnimationType;
    [SerializeField] public SimpleEnemyAnimation simpleAnimationData;
}
[CreateAssetMenu(fileName = "VanishStateData", menuName = "Enemy/VanishStateData", order = 3)]
public class VanishStateData : ScriptableObject
{
    [SerializeField] public Sprite[] imgs;
    public Vector3[] directions;
    public float[] speeds;
    public int damageDealt;
    public float dashSpeed;
    [SerializeField] public PossibleEnemyMovements Moves;
    [SerializeField] public PossibleAnimations Animation;

    [SerializeField] public ObjectLayer[] TriggerdByLayer;
    [SerializeField] public ObjectTag[] TriggeredByTag;

    [SerializeField] public PossibleEnemyColliders Collider;
    [SerializeField] public SimpleAnimationType simpleAnimationType;
    [SerializeField] public SimpleEnemyAnimation simpleAnimationData;
}