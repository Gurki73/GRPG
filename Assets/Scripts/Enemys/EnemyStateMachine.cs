using UnityEngine;
using System.Collections.Generic;

public enum EnemyState { Idle, Move, Patrol, Attack, Prepare, Vanish }


public class EnemyStateMachine : MonoBehaviour
{
    [Header("Select States for this Enemy")]
    public List<EnemyState> selectedStates = new List<EnemyState>();

    [Header("State Data")]
    public List<EnemyStateData> stateDataList = new List<EnemyStateData>();

    public void OnValidate()
    {
        // Regenerate state data fields whenever states are changed
        RegenerateStateData();
    }

    public void RegenerateStateData()
    {
        stateDataList.Clear(); // Clear existing data

        
    }
}
