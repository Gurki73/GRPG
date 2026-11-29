using System.Linq;
using UnityEngine;

public class EnemyDataInjector : MonoBehaviour
{
    public static GameObject Spawn(HazardVariantData variant, Vector3 position)
    {
        if (variant == null || variant.prefab == null)
        {
            Debug.LogError("Invalid HazardVariantData or prefab.");
            return null;
        }

        GameObject enemy = Instantiate(variant.prefab, position, Quaternion.identity);

        var injector = enemy.GetComponent<EnemyDataInjector>();
        if (injector != null)
        {
            injector.Initialize(variant);
        }
        else
        {
            Debug.LogWarning($"Enemy prefab {enemy.name} has no EnemyDataInjector.");
        }

        return enemy;
    }

    public void Initialize(HazardVariantData variant)
    {
        if (variant == null) return;

        // --- MOVEMENTS ---
        var movementComponents = GetComponents<IMovement>();
        foreach (var movement in movementComponents)
        {
            // Find a config that this movement can use
            var config = variant.movements.FirstOrDefault(c => movement.CanUse(c));
            if (config != null)
                movement.Configure(config);
            else
                Debug.LogWarning($"No matching movement config for {movement.GetType().Name} on {gameObject.name}");
        }

        // --- ATTACKS ---
        var attackComponents = GetComponents<IAttack>();
        foreach (var attack in attackComponents)
        {
            var config = variant.attacks.FirstOrDefault(c => attack.CanUse(c));
            if (config != null)
                attack.Configure(config);
            else
                Debug.LogWarning($"No matching attack config for {attack.GetType().Name} on {gameObject.name}");
        }

        // --- INTERACTION ---
        var interactionComponents = GetComponents<IInteraction>();
        foreach (var interaction in interactionComponents)
        {
            if (variant.interaction != null)
                interaction.Configure(variant.interaction);
        }

        // --- ANIMATION ---
        var animationComponents = GetComponents<IAnimation>();
        foreach (var anim in animationComponents)
        {
            // if (variant.animation != null)
            //  anim.Configure(variant.animation);
        }
    }
}
