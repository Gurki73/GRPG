using UnityEngine;

public class CraftingManager : MonoBehaviour
{
    private static CraftingManager _instance;
    public static CraftingManager Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<CraftingManager>();
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    public void DisableCrafting() { Debug.Log("DisableCrafting"); }
    public void DisableCooking() { Debug.Log("DisableCooking"); }
    public void EnableCrafting() { Debug.Log("EnableCrafting"); }
    public void EnableCooking() { Debug.Log("EnableCooking"); }
}
