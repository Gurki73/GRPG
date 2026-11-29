using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private static InventoryManager _instance;
    public static InventoryManager Instance
    {
        get
        {
            if (_instance == null) _instance = FindObjectOfType<InventoryManager>();
            return _instance;
        }
    }

    // In-memory inventory storage using the existing Item wrapper
    private List<Item> items = new List<Item>();

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    public void DisableCategory(string category)
    {
        Debug.Log($"InventoryManager.DisableCategory({category}) called");
    }

    public void EnableCategory(string category)
    {
        Debug.Log($"InventoryManager.EnableCategory({category}) called");
    }

    // Check if the inventory contains at least `quantity` of the given ScriptableObject
    public bool HasItem(UnityEngine.ScriptableObject item, int quantity)
    {
        if (item == null) return false;
        if (quantity <= 0) return true;

        int total = items.Where(i => i.sourceData == item).Sum(i => i.quantity);
        return total >= quantity;
    }

    // Consume up to `quantity` items matching the ScriptableObject reference
    public void ConsumeItem(UnityEngine.ScriptableObject item, int quantity)
    {
        if (item == null || quantity <= 0) return;

        int remaining = quantity;

        // Iterate from end so removals are safe
        for (int idx = items.Count - 1; idx >= 0 && remaining > 0; idx--)
        {
            var it = items[idx];
            if (it.sourceData == item)
            {
                int take = Mathf.Min(remaining, it.quantity);
                it.quantity -= take;
                remaining -= take;

                if (it.quantity <= 0)
                    items.RemoveAt(idx);
            }
        }

        if (remaining > 0)
            Debug.LogWarning($"InventoryManager: attempted to consume {quantity} of {item.name} but {remaining} were missing");
        else
            Debug.Log($"InventoryManager: consumed {quantity} of {item.name}");
    }

    // Convenience: add items to inventory
    public void AddItem(UnityEngine.ScriptableObject item, int quantity)
    {
        if (item == null || quantity <= 0) return;

        // Try to add to existing stackable item
        var existing = items.FirstOrDefault(i => i.sourceData == item && i.IsStackable && i.quantity < i.MaxStackSize);
        if (existing != null)
        {
            int space = existing.MaxStackSize - existing.quantity;
            int add = Mathf.Min(space, quantity);
            existing.quantity += add;
            quantity -= add;
        }

        // Create new stacks as needed
        while (quantity > 0)
        {
            int stackSize = 1;
            // try to determine appropriate stack size from a temporary Item
            var temp = new Item(item);
            stackSize = Mathf.Min(temp.MaxStackSize, quantity);
            items.Add(new Item(item, stackSize));
            quantity -= stackSize;
        }

        Debug.Log($"InventoryManager: added items of {item.name}");
    }
}
