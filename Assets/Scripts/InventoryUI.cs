using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform slotsGrid;
    [SerializeField] private GameObject slotPrefab;

    private List<SlotUI> slotUIList = new List<SlotUI>();

    private void Awake()
    {
        BuildSlots();
    }

    private void BuildSlots()
    {
        slotUIList.Clear();

        // Clearing any existing children objects
        foreach (Transform child in slotsGrid)
            Destroy(child.gameObject);

        for (int i = 0; i < InventoryModel.TotalSlots; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, slotsGrid);
            slotGO.name = $"Slot_{i + 1:00}";

            SlotUI slotUI = slotGO.GetComponent<SlotUI>();
            slotUI.Initialize(i);
            slotUIList.Add(slotUI); 
        }
    }

    public void Refresh()
    {
        InventoryModel model = GameManager.Instance.Model;

        for (int i = 0; i < slotUIList.Count; i++)
            slotUIList[i].Render(model.Slots[i], model.UnlockPrice);

        // Last affected slots
        foreach (int idx in model.LastAffectedSlots)
        {
            if (idx >= 0 && idx < slotUIList.Count)
            {
                InventorySlot slot = model.Slots[idx];
                SlotUI.FlashType flashType = slot.IsLocked
                    ? SlotUI.FlashType.Red
                    : SlotUI.FlashType.Gold;
                
                slotUIList[idx].Flash(flashType);
            }
        }
    }
}
