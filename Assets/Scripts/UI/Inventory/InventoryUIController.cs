// ============ INVENTORY UI CONTROLLER ============
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class InventoryUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform inventoryGrid;
    [SerializeField] private GameObject inventorySlotPrefab;
    [SerializeField] private Inventory playerInventory;

    [Header("Filters")]
    [SerializeField] private Dropdown categoryFilter;
    [SerializeField] private Dropdown sortFilter;

    private List<InventorySlotUI> slots = new List<InventorySlotUI>();
    private List<Item> displayedItems = new List<Item>();

    void Start()
    {
        RefreshInventoryUI();
    }

    public void RefreshInventoryUI()
    {
        ClearSlots();
        displayedItems = GetFilteredItems();
        CreateSlots(displayedItems);
    }

    private List<Item> GetFilteredItems()
    {
        var items = playerInventory.Items.ToList();

        // Apply category filter
        var categoryIndex = categoryFilter != null ? categoryFilter.value : 0;
        if (categoryIndex > 0)
        {
            var category = (ItemCategory)(categoryIndex - 1);
            items = items.Where(i => i.Category == category).ToList();
        }

        // Apply sort
        // (Implementation depends on your sort options)

        return items;
    }

    private void CreateSlots(List<Item> items)
    {
        foreach (var item in items)
        {
            var slotGO = Instantiate(inventorySlotPrefab, inventoryGrid);
            var slotUI = slotGO.GetComponent<InventorySlotUI>();
            slotUI.Setup(item);
            slots.Add(slotUI);
        }
    }

    private void ClearSlots()
    {
        foreach (var slot in slots)
        {
            Destroy(slot.gameObject);
        }
        slots.Clear();
    }

    public void OnFilterChanged()
    {
        RefreshInventoryUI();
    }
}

// ============ INVENTORY SLOT UI ============
public class InventorySlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Text nameText;
    [SerializeField] private Text quantityText;
    [SerializeField] private Text durabilityText;
    [SerializeField] private GameObject equippedBadge;
    [SerializeField] private GameObject perishableBadge;
    [SerializeField] private Button clickButton;

    private Item referencedItem;

    public void Setup(Item item)
    {
        referencedItem = item;

        // Basic info
        iconImage.sprite = item.Icon;
        nameText.text = item.Name;
        quantityText.text = item.quantity > 1 ? item.quantity.ToString() : "";

        // Durability
        if (item.IsPerishable)
        {
            durabilityText.text = $"{item.currentDurability}/{item.MaxDurability}";
            durabilityText.gameObject.SetActive(true);
            perishableBadge.SetActive(true);
        }
        else
        {
            durabilityText.gameObject.SetActive(false);
            perishableBadge.SetActive(false);
        }

        // Equipped
        equippedBadge.SetActive(item.isEquipped);

        // Click handler
        clickButton.onClick.AddListener(OnSlotClicked);
    }

    private void OnSlotClicked()
    {
        // Show item details or use item
        Debug.Log($"Selected: {referencedItem.Name}");
        // Could open context menu or show details panel
    }
}