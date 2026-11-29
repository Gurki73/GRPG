using UnityEngine;

public class CavePoolItem : MonoBehaviour
{
    private Caves owner;
    private string poolKey;

    public bool IsInPool { get; set; }
    public string PoolKey => poolKey;

    public void Initialize(Caves poolOwner, string targetPoolKey)
    {
        owner = poolOwner;
        poolKey = targetPoolKey;
    }

    public void ReturnToPool()
    {
        if (owner == null || string.IsNullOrEmpty(poolKey))
        {
            gameObject.SetActive(false);
            return;
        }

        owner.ReturnPooledObject(this);
    }
}
