using System;
using UnityEngine;

public class ActionPool
{
    private static ActionPool _instance;
    public static ActionPool Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new ActionPool();
            }
            return _instance;
        }
    }

    private ActionPool() 
    {
        // Initialize any necessary data here
    }

    public Action A_Flee = () => Debug.Log("Action Pool => \"Flee\" executed");   
    
    public Action A_Talk0 = () => Debug.Log("Action Pool => \"Talk 0\" executed");
    public Action A_Talk1 = () => Debug.Log("Action Pool => \"Talk 1\" executed");
    public Action A_Talk2 = () => Debug.Log("Action Pool => \"Talk 2\" executed");
    public Action A_Talk3 = () => Debug.Log("Action Pool => \"Talk 3\" executed");
    public Action A_Talk4 = () => Debug.Log("Action Pool => \"Talk 4\" executed");
    
    public Action A_Buff0 = () => Debug.Log("Action Pool => \"Buff 0\" executed");
    public Action A_Buff1 = () => Debug.Log("Action Pool => \"Buff 1\" executed");
    public Action A_Buff2 = () => Debug.Log("Action Pool => \"Buff 2\" executed");
    public Action A_Buff3 = () => Debug.Log("Action Pool => \"Buff 3\" executed");
    public Action A_Buff4 = () => Debug.Log("Action Pool => \"Buff 4\" executed");
    
    public Action A_Gift0 = () => Debug.Log("Action Pool => \"Gift 0\" executed");
    public Action A_Gift1 = () => Debug.Log("Action Pool => \"Gift 1\" executed");
    public Action A_Gift2 = () => Debug.Log("Action Pool => \"Gift 2\" executed");
    public Action A_Gift3 = () => Debug.Log("Action Pool => \"Gift 3\" executed");
    public Action A_Gift4 = () => Debug.Log("Action Pool => \"Gift 4\" executed");
    
    public Action A_Attack0 = () => Debug.Log("Action Pool => \"Attack 0\" executed");
    public Action A_Attack1 = () => Debug.Log("Action Pool => \"Attack 1\" executed");
    public Action A_Attack2 = () => Debug.Log("Action Pool => \"Attack 2\" executed");
    public Action A_Attack3 = () => Debug.Log("Action Pool => \"Attack 3\" executed");
    public Action A_Attack4 = () => Debug.Log("Action Pool => \"Attack 4\" executed");
}
