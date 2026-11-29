using UnityEngine;

public class CombatManager : MonoBehaviour
{
    private static CombatManager _instance;
    public static CombatManager Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<CombatManager>();
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    public void DisableMagic()
    {
        Debug.Log("CombatManager.DisableMagic called");
    }

    public void EnableMagic()
    {
        Debug.Log("CombatManager.EnableMagic called");
    }
}
