using UnityEngine;

public class PartyManager : MonoBehaviour
{
    private static PartyManager _instance;
    public static PartyManager Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<PartyManager>();
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    public bool AllMembersDead()
    {
        return false;

    }
}
