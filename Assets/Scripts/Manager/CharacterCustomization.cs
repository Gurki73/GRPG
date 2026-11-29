using UnityEngine;

public class CharacterCustomization : MonoBehaviour
{
    private static CharacterCustomization _instance;
    public static CharacterCustomization Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<CharacterCustomization>();
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    public void ApplyBandageToHead() { Debug.Log("ApplyBandageToHead"); }
    public void RemoveBandageFromHead() { Debug.Log("RemoveBandageFromHead"); }

    public void ApplyCastToFeet() { Debug.Log("ApplyCastToFeet"); }
    public void RemoveCastFromFeet() { Debug.Log("RemoveCastFromFeet"); }

    public void ApplyCastToHand() { Debug.Log("ApplyCastToHand"); }
    public void RemoveCastFromHand() { Debug.Log("RemoveCastFromHand"); }
}
