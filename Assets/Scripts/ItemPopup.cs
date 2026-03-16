using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPopup : MonoBehaviour
{
    public static ItemPopup Instance { get; private set; }

    [Header("References")]
    [SerializeField] private GameObject popupOverlay;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameLabel;
    [SerializeField] private Transform statsContainer;
    [SerializeField] private GameObject statRowPrefab;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button overlayButton;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        closeButton.onClick.AddListener(Hide);
        overlayButton.onClick.AddListener(Hide);
        popupOverlay.SetActive(false);
    }

    // ==================== Public API ============================

    public void Show(InventorySlot slot, int slotIndex)
    {
        ItemData item = slot.item;

        itemIcon.sprite = item.icon;
        itemNameLabel.text = item.itemName;

        // Clearing old stats
        foreach (Transform child in statsContainer)
            Destroy(child.gameObject);

        // Building stat rows
        AddStat("Type", item.itemType.ToString());
        AddStat("Weight", item.itemType == ItemType.Ammo
            ? $"{item.weightPerUnit} kg each"
            : $"{item.weightPerUnit} kg");

        if (item.itemType == ItemType.Weapon)
        {
            AddStat("Ammo Type", item.requiredAmmoType.ToString());
            AddStat("Damage", $"{item.damage} per shot");
        }

        if (item.itemType == ItemType.Ammo)
        {
            AddStat("Ammo Type", item.ammoType.ToString());
            AddStat("Stack Size", $"{item.maxStackSize}");
            AddStat("In Slot", $"{slot.count} pcs");
            AddStat("Total Weight", $"{item.weightPerUnit * slot.count:F2} kg");
        }

        if (item.itemType == ItemType.Armor || item.itemType == ItemType.Head)
        {
            AddStat("Slot", item.armorSlot.ToString());
            AddStat("Protection", $"+{item.protection}");
        }

        AddStat("Inventory Slot", $"#{slotIndex + 1}");

        popupOverlay.SetActive(true);
    }

    public void Hide()
    {
        popupOverlay.SetActive(false);
    }

    // Helper method here
    private void AddStat(string label, string value)
    {
        GameObject row = Instantiate(statRowPrefab, statsContainer);

        TextMeshProUGUI[] texts = row.GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length >= 2)
        {
            texts[0].text = label;
            texts[1].text = value;
        }
    }
}
