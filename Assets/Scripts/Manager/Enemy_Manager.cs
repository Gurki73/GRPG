using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Manager : MonoBehaviour
{
    public Material revealMaterial;
    public static Enemy_Manager Instance;
    public EnemyStateData TestEnemyData;
    public GameObject EnemyFolder;
    private bool Test = true;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(gameObject);

    }

    void Start()
    {
        if (Test)
        {
            // CreateEnemy(TestEnemyData);
        }
    }

    private void CreateEnemy(EnemyStateData enemyData)
    {
        GameObject newEnemy = new GameObject(enemyData.name, typeof(Transform));
        newEnemy.transform.SetParent(EnemyFolder.transform);

        foreach (EnemyState state in enemyData.states)
        {
            switch (state)
            {
                case EnemyState.Idle:
                    LoadIdleState(enemyData, newEnemy);
                    break;
                case EnemyState.Move:
                    LoadMoveState(enemyData, newEnemy);
                    break;
                case EnemyState.Patrol:
                    LoadPatrolState(enemyData, newEnemy);
                    break;
                case EnemyState.Attack:
                    LoadAttackState(enemyData, newEnemy);
                    break;
                case EnemyState.Prepare:
                    LoadPrepareState(enemyData, newEnemy);
                    break;
                case EnemyState.Vanish:
                    LoadVanishState(enemyData, newEnemy);
                    break;
            }
        }
    }

    private void LoadIdleState(EnemyStateData enemyData, GameObject newEnemy)
    {
        string path = EnemyStateAssetPaths.GetStateAssetPath(enemyData.name, "Idle");
        string resourcesPath = path.Replace("Assets/Resources/", "").Replace(".asset", "").Replace("enemy_enemy_", "enemy_");
        IdleStateData idleStateData = Resources.Load<IdleStateData>(resourcesPath);
        if (idleStateData != null) CreateIdleState(idleStateData, newEnemy);
        else Debug.LogWarning($"Idle state data for {enemyData.name} not found at path: {resourcesPath}");
    }
    private void CreateIdleState(IdleStateData idleStatedata, GameObject newEnemy)
    {
        GameObject newState = new GameObject("IdleState", typeof(Transform));
        newState.transform.SetParent(newEnemy.transform);

        SpriteRenderer renderer = AttachSpriteRenderer(newState, idleStatedata.imgs[0]);
        AttachAnimation(newState, idleStatedata.Animation, idleStatedata.simpleAnimationType, idleStatedata.imgs, renderer);
        // attach Collider
        // attach Trigger
        // attach Audio
    }
    private void LoadMoveState(EnemyStateData enemyData, GameObject newEnemy)
    {
        string path = EnemyStateAssetPaths.GetStateAssetPath(enemyData.name, "Move");
        string resourcesPath = path.Replace("Assets/Resources/", "").Replace(".asset", "").Replace("enemy_enemy_", "enemy_");
        MoveStateData moveStateData = Resources.Load<MoveStateData>(resourcesPath);

        if (moveStateData != null) CreateMoveState(moveStateData, newEnemy);
        else Debug.LogWarning($"Move state data for {enemyData.name} not found at path: {resourcesPath}");
    }
    private void CreateMoveState(MoveStateData moveStatedata, GameObject newEnemy)
    {
        GameObject newState = new GameObject("MoveState", typeof(Transform));
        newState.transform.SetParent(newEnemy.transform);

        SpriteRenderer renderer = AttachSpriteRenderer(newState, moveStatedata.imgs[0]);
        AttachAnimation(newState, moveStatedata.Animation, moveStatedata.simpleAnimationType, moveStatedata.imgs, renderer);
        // attach Movement
        // attach Collider
        // attach Trigger
        // attach Audio
    }

    private void LoadPatrolState(EnemyStateData enemyData, GameObject newEnemy)
    {
        string path = EnemyStateAssetPaths.GetStateAssetPath(enemyData.name, "Patrol");
        string resourcesPath = path.Replace("Assets/Resources/", "").Replace(".asset", "").Replace("enemy_enemy_", "enemy_");
        PatrolStateData patrolStateData = Resources.Load<PatrolStateData>(resourcesPath);

        if (patrolStateData != null) CreatePatrolState(patrolStateData, newEnemy);
        else Debug.LogWarning($"Patrol state data for {enemyData.name} not found at path: {resourcesPath}");
    }
    private void CreatePatrolState(PatrolStateData patrolStatedata, GameObject newEnemy)
    {
        GameObject newState = new GameObject("PatrolState", typeof(Transform));
        newState.transform.SetParent(newEnemy.transform);

        SpriteRenderer renderer = AttachSpriteRenderer(newState, patrolStatedata.imgs[0]);
        AttachAnimation(newState, patrolStatedata.Animation, patrolStatedata.simpleAnimationType, patrolStatedata.imgs, renderer);
        // attach Movement
        // attach Collider
        // attach Trigger
        // attach Audio
    }

    private void LoadAttackState(EnemyStateData enemyData, GameObject newEnemy)
    {
        string path = EnemyStateAssetPaths.GetStateAssetPath(enemyData.name, "Attack");
        string resourcesPath = path.Replace("Assets/Resources/", "").Replace(".asset", "").Replace("enemy_enemy_", "enemy_");
        AttackStateData attackStateData = Resources.Load<AttackStateData>(resourcesPath);

        if (attackStateData != null) CreateAttackState(attackStateData, newEnemy);
        else Debug.LogWarning($"Attack state data for {enemyData.name} not found at path: {resourcesPath}");
    }
    private void CreateAttackState(AttackStateData attackStateData, GameObject newEnemy)
    {
        GameObject newState = new GameObject("PatrolState", typeof(Transform));
        newState.transform.SetParent(newEnemy.transform);

        SpriteRenderer renderer = AttachSpriteRenderer(newState, attackStateData.imgs[0]);
        AttachAnimation(newState, attackStateData.Animation, attackStateData.simpleAnimationType, attackStateData.imgs, renderer);
        // attach Movement
        // attach Collider
        // attach Trigger
        // attach Audio
    }
    private void LoadPrepareState(EnemyStateData enemyData, GameObject newEnemy)
    {
        string path = EnemyStateAssetPaths.GetStateAssetPath(enemyData.name, "Prepare");
        string resourcesPath = path.Replace("Assets/Resources/", "").Replace(".asset", "").Replace("enemy_enemy_", "enemy_");
        PrepareStateData prepareStateData = Resources.Load<PrepareStateData>(resourcesPath);

        if (prepareStateData != null) CreatePrepareState(prepareStateData, newEnemy);
        else Debug.LogWarning($"Prepare state data for {enemyData.name} not found at path: {resourcesPath}");
    }
    private void CreatePrepareState(PrepareStateData prepareStatedata, GameObject newEnemy)
    {
        GameObject newState = new GameObject("PrepareState", typeof(Transform));
        newState.transform.SetParent(newEnemy.transform);

        SpriteRenderer renderer = AttachSpriteRenderer(newState, prepareStatedata.imgs[0]);
        AttachAnimation(newState, prepareStatedata.Animation, prepareStatedata.simpleAnimationType, prepareStatedata.imgs, renderer);
        // attach Movement
        // attach Collider
        // attach Trigger
        // attach Audio
    }

    private void LoadVanishState(EnemyStateData enemyData, GameObject newEnemy)
    {
        string path = EnemyStateAssetPaths.GetStateAssetPath(enemyData.name, "Vanish");
        string resourcesPath = path.Replace("Assets/Resources/", "").Replace(".asset", "").Replace("enemy_enemy_", "enemy_");
        VanishStateData vanishStateData = Resources.Load<VanishStateData>(resourcesPath);

        if (vanishStateData != null) CreateVanishState(vanishStateData, newEnemy);
        else Debug.LogWarning($"Vanish state data for {enemyData.name} not found at path: {resourcesPath}");
    }
    private void CreateVanishState(VanishStateData vanishStatedata, GameObject newEnemy)
    {
        GameObject newState = new GameObject("VanishState", typeof(Transform));
        newState.transform.SetParent(newEnemy.transform);

        SpriteRenderer renderer = AttachSpriteRenderer(newState, vanishStatedata.imgs[0]);
        AttachAnimation(newState, vanishStatedata.Animation, vanishStatedata.simpleAnimationType, vanishStatedata.imgs, renderer);
        // attach Movement
        // attach Collider
        // attach Trigger
        // attach Audio
    }

    private void AttachAnimation(GameObject newState, PossibleAnimations type, SimpleAnimationType simple, Sprite[] imgs,
                                  SpriteRenderer renderer)
    {
        switch (type)
        {
            case PossibleAnimations.Simple:
                AttachSimpleAnimation(newState, simple);
                break;
            case PossibleAnimations.Flickerbook:
                AttachFlickerbookAnimation(newState, imgs);
                break;
            case PossibleAnimations.Riged:
                // ( newState );
                break;
            case PossibleAnimations.PartikelEffect:
                // ( newState );
                break;
            case PossibleAnimations.Compound:
                // ( newState );
                break;
            case PossibleAnimations.Shader:
                AttachShaderAnimation(newState, simple, renderer, 1f, 30f, 0f, 1f);
                break;
        }
    }

    private void AttachSimpleAnimation(GameObject newState, SimpleAnimationType simple)
    {
        switch (simple)
        {
            case SimpleAnimationType.Flicker:
                EnemyAnimationFlicker flicker = newState.AddComponent<EnemyAnimationFlicker>();
                flicker.Initialize(1.0f);
                break;
            case SimpleAnimationType.FlipLoop:
                EnemyAnimationFlipLoop flipLoop = newState.AddComponent<EnemyAnimationFlipLoop>();
                flipLoop.Initialize(1.0f);
                break;
            case SimpleAnimationType.Hop:
                EnemyAnimationHop hop = newState.AddComponent<EnemyAnimationHop>();
                hop.Initialize(1.0f);
                break;
            case SimpleAnimationType.Pump:
                EnemyAnimationPump pump = newState.AddComponent<EnemyAnimationPump>();
                pump.Initialize(1.0f);
                break;
            case SimpleAnimationType.Rock:
                EnemyAnimationRock rock = newState.AddComponent<EnemyAnimationRock>();
                rock.Initialize(1.0f);
                break;
            case SimpleAnimationType.Roll:
                EnemyAnimationRoll roll = newState.AddComponent<EnemyAnimationRoll>();
                roll.Initialize(1.0f);
                break;
            case SimpleAnimationType.Shake:
                EnemyAnimationShake shake = newState.AddComponent<EnemyAnimationShake>();
                shake.Initialize(1.0f);
                break;
            case SimpleAnimationType.Shiver:
                EnemyAnimationShiver shiver = newState.AddComponent<EnemyAnimationShiver>();
                shiver.Initialize(1.0f);
                break;
            case SimpleAnimationType.Squish:
                EnemyAnimationSquish squish = newState.AddComponent<EnemyAnimationSquish>();
                squish.Initialize(1.0f);
                break;
        }
    }

    private SpriteRenderer AttachSpriteRenderer(GameObject state, Sprite img)
    {
        SpriteRenderer renderer = state.AddComponent<SpriteRenderer>();
        renderer.sortingLayerName = "Enemys_Front";
        renderer.sprite = img;
        renderer.sortingOrder = Random.Range(100, 500);
        return renderer;
    }

    private void AttachFlickerbookAnimation(GameObject state, Sprite[] imgs)
    {
        EqualTimeFlickerbook flickerbook = state.AddComponent<EqualTimeFlickerbook>();
        flickerbook.sprites = imgs;
    }

    private void AttachShaderAnimation(GameObject newState, SimpleAnimationType simple, SpriteRenderer renderer, float duration, float speed, float initialAmount, float targetAmount)
    {
        renderer.material = revealMaterial;
        switch (simple)
        {
            case SimpleAnimationType.Sink:
                UVRevealController sink = newState.AddComponent<UVRevealController>();
                sink.Initialize(revealMaterial, duration, initialAmount, targetAmount, false, speed);  // Hiding effect
                break;
            case SimpleAnimationType.Rise:
                UVRevealController rise = newState.AddComponent<UVRevealController>();
                rise.Initialize(revealMaterial, duration, initialAmount, targetAmount, true, speed);  // Revealing effect
                break;
        }
    }

}
