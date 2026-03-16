using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int count;
    public bool isLocked;

    public bool IsEmpty => item == null;
    public bool IsFull => item != null && item.maxStackSize > 1 && count >= item.maxStackSize;
    public bool IsLocked => isLocked;

    public InventorySlot(bool locked = false)
    {
        item = null;
        count = 0;
        isLocked = locked;
    } 

    // Place an item into this slot from scratch
    public void SetItem(ItemData newItem, int amount = 1)
    {
        item = newItem;
        count = amount;
    }

    // Add to existing stack, returns how many could NOT be added (overflow)
    public int AddToStock(int amount)
    {
        if(item == null) return amount;

        int space = item.maxStackSize - count;
        int toAdd = Math.Min(space, amount);
        count += toAdd;
        return amount - toAdd; // leftover
    }

    // Clear the slot completely
    public void Clear()
    {
        item = null;
        count = 0;
    }

    // Unlock the slot
    public void Unlock()
    {
        isLocked = false;
    }
}
