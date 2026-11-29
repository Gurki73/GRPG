using UnityEngine;

//      BBBBBB        AAAA         SSSSSS    EEEEEEEEE
//      BB   BB      AAAAAA      SSSS        EE 
//      BBBBBB      AA    AA     SSSSSSSS    EEEEE
//      BB   BB     AAAAAAAA           SSS   EE
//      BBBBBB      AA    AA      SSSSSSS    EEEEEEEEE

public abstract class BaseTrigger : MonoBehaviour
{
    protected ((ObjectLayer, ObjectTag), TriggerAction)[] Actions;

    protected void InitializeActions(ObjectLayer[] layers, ObjectTag[] tags, TriggerAction[] actions)
    {
        if (layers.Length != tags.Length || layers.Length != actions.Length)
        {
            Debug.LogError("Layers, tags, and actions arrays must all be of the same length.");
            return;
        }

        Actions = new ((ObjectLayer, ObjectTag), TriggerAction)[layers.Length];

        for (int i = 0; i < layers.Length; i++)
        {
            Actions[i] = ((layers[i], tags[i]), actions[i]);
        }
    }

    protected void HandleActions(Collider2D other)
    {
        ObjectLayer otherLayer = (ObjectLayer)other.gameObject.layer;
        string otherTag = other.gameObject.tag;

        foreach (var action in Actions)
        {
            var (layer, tag) = action.Item1;
            TriggerAction triggerAction = action.Item2;

            if (otherLayer == layer && (otherTag == tag.ToString() || tag == ObjectTag.None))
            {
                ExecuteAction(triggerAction);
            }
        }
    }

    protected virtual void ExecuteAction(TriggerAction action)
    {
        switch (action)
        {
            case TriggerAction.ToIdle:
                SwitchState("Idle");
                break;
            case TriggerAction.DealMinorHarm:
                ApplyDamage(10);
                break;
            case TriggerAction.DealSevereHarm:
                ApplyDamage(30);
                break;
            case TriggerAction.ToCombat:
                StartCombat();
                break;
            case TriggerAction.DealHarmAndCombat:
                ApplyDamage(20);
                StartCombat();
                break;
                // Add other cases as needed
        }
    }

    private void SwitchState(string state)
    {
        if (transform.parent != null)
        {
            Transform targetState = transform.parent.parent.Find(state);
            if (targetState != null)
            {
                targetState.gameObject.SetActive(true);
                gameObject.SetActive(false);
            }
            else
            {
                Debug.LogWarning($"State '{state}' not found as a child of {transform.parent.name}");
            }
        }
        else
        {
            Debug.LogWarning($"Parent transform not found for {gameObject.name}");
        }
    }


    private void ApplyDamage(int damage)
    {
        Debug.Log($"Damage applied: {damage}");
        // Example:
        // other.GetComponent<Health>().TakeDamage(damage);
    }

    private void StartCombat()
    {
        Debug.Log("Combat initiated!");
        // Example of scene loading:
        // SceneManager.LoadScene("CombatScene");
        // Or using a CombatManager:
        // CombatManager.Instance.StartCombat();
    }
}

//    EEEEEEE    NN    NN    TTTTTTTTT     EEEEEEEE     RRRRRRR
//    EE         NNNN  NN       TTT        EE           RR   RRR
//    EEEEEE     NN NNNNN       TTT        EEEEEEE      RRRRRRR
//    EE         NN   NNN       TTT        EE           RR   RR
//    EEEEEEE    NN    NN       TTT        EEEEEEEE     RR    RR


public class Trigger : BaseTrigger
{
    public void Instantiate(ObjectLayer[] layers, ObjectTag[] tags, TriggerAction[] actions)
    {
        InitializeActions(layers, tags, actions);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleActions(other);
    }
}


//      EEEEEEEEE     XXX   XXX    III    TTTTTTTTT
//      EE             XXX XXX               TTT
//      EEEEEEEE         XXX       III       TTT
//      EE             XXX XXX     III       TTT
//      EEEEEEEEE     XXX   XXX    III       TTT


public class ExitTriggerHandler : BaseTrigger
{
    public void Initialize(ObjectLayer[] layers, ObjectTag[] tags, TriggerAction[] actions)
    {
        InitializeActions(layers, tags, actions);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        HandleActions(other);
    }
}


//     TTTTTTTTT   III   MM      MM   EEEEEEEEE
//        TTT            MMM    MMM   EEE
//        TTT      III   MM MMMM MM   EEEEEEEE
//        TTT      III   MM  MM  MM   EEE
//        TTT      III   MM      MM   EEEEEEEEE

public class TimerTrigger : BaseTrigger
{
    public float triggerTime = 5f;
    public TriggerAction action;

    private float timer;
    private bool isActive = false;

    private void OnEnable()
    {
        ResetTimer();
    }

    private void Update()
    {
        if (isActive)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                ExecuteAction(action);
                ResetTimer();
            }
        }
    }

    private void ResetTimer()
    {
        timer = triggerTime;
        isActive = true;
    }
}
