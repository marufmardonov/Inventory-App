using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryModel
{
    // =============== Configuration =======================
    public const int TotalSlots = 30;
    public const int DefaultUnlockedSlots = 15;

    // ================ State ===========================
    public InventorySlot[] Slots { get; private set; }
    public int Coins { get; private set; }
    public int UnlockPrice { get; private set; }

    // =============== Events (UI listens to these) ==============================
    public event Action OnInventoryChanged;
    public event Action OnCoinsChanged;

    // Tracks which slot indices were affected by the last action
    public List<int> LastAffectedSlots { get; private set; } = new List<int>();

    // =================== Constructor ==============================
    public InventoryModel(int unlockPrice = 30, int startingCoins = 150)
    {
        UnlockPrice = unlockPrice;
        Coins = startingCoins;

        Slots = new InventorySlot[TotalSlots];
        for (int i = 0; i < TotalSlots; i++)
        {
            bool locked = i >= DefaultUnlockedSlots;
            Slots[i] = new InventorySlot(locked);
        }
    }

    // ================ Coin Operations ==========================
    public void AddCoins(int amount)
    {
        Coins += amount;
        OnCoinsChanged?.Invoke();
    }

    // ================ Slot Unlocking ==============================
    // Returns true if successful, false if not enough coins or already unlocked
    public bool TryUnlockSlot(int slotIndex, out string message)
    {
        LastAffectedSlots.Clear();

        InventorySlot slot = Slots[slotIndex];

        if (!slot.IsLocked)
        {
            message = "Slot is already unlocked.";
            return false;
        }

        if (Coins < UnlockPrice)
        {
            message = $"Not enough coins. Need [{UnlockPrice}], have [{Coins}].";
            return false;
        }

        Coins -= UnlockPrice;
        slot.Unlock();

        // Flash effect here
        LastAffectedSlots.Add(slotIndex);

        message = $"Slot {slotIndex + 1} unlocked for {UnlockPrice} coins. Balance: {Coins}";
        OnCoinsChanged?.Invoke();
        OnInventoryChanged?.Invoke();
        return true;
    }

    // ===================== Weight ===========================
    public float GetTotalWeight()
    {
        float total = 0f;
        foreach (var slot in Slots)
        {
            if (!slot.IsEmpty)
                total += slot.item.weightPerUnit * slot.count;
        }

        return total;
    }

    // ================ Slot Quesries =======================
    public List<int> GetFreeSlotsIndices()
    {
        var list = new List<int>();
        for (int i = 0; i < TotalSlots; i++)
            if (!Slots[i].IsLocked && Slots[i].IsEmpty)
                list.Add(i);

        return list;
    }

    public List<int> GetFilledSlotsIndices()
    {
        var list = new List<int>();
        for (int i = 0; i < TotalSlots; i++)
            if (!Slots[i].IsLocked && !Slots[i].IsEmpty)
                list.Add(i);

        return list;
    }

    public List<int> GetSlotsWithAmmo(AmmoType type)
    {
        var list = new List<int>();
        for (int i = 0; i < TotalSlots; i++)
        {
            var slot = Slots[i];
            if (!slot.IsLocked && !slot.IsEmpty
                && slot.item.itemType == ItemType.Ammo
                && slot.item.ammoType == type)
                list.Add(i);
        }

        return list;
    }

    public List<int> GetSlotsWithWeapons()
    {
        var list = new List<int>();
        for (int i = 0; i < TotalSlots; i++)
        {
            var slot = Slots[i];
            if (!slot.IsLocked && !slot.IsEmpty
                && slot.item.itemType == ItemType.Weapon)
                list.Add(i);
        }

        return list;
    }

    // ================== BUTTON Actions =========================

    // Shoot
    public bool TryShoot(out string message)
    {
        LastAffectedSlots.Clear();

        List<int> weaponSlots = GetSlotsWithWeapons();

        if (weaponSlots.Count == 0)
        {
            message = "[ERROR] No weapon found in inventory.";
            return false;
        }

        // Picking a random weapon
        int weaponIndex = weaponSlots[UnityEngine.Random.Range(0, weaponSlots.Count)];
        ItemData weapon = Slots[weaponIndex].item;

        // Finding the matching ammo
        List<int> ammoSlots = GetSlotsWithAmmo(weapon.requiredAmmoType);

        if (ammoSlots.Count == 0)
        {
            message = $"[ERROR] No {weapon.requiredAmmoType} ammo for {weapon.itemName}.";
            return false;
        }

        // Spend one round from the first found ammo slot
        int ammoIndex = ammoSlots[0];
        InventorySlot ammoSlot = Slots[ammoIndex];
        string ammoName = ammoSlot.item.itemName;
        ammoSlot.count--;

        LastAffectedSlots.Add(ammoIndex); // Flash effect here...

        if (ammoSlot.count <= 0)
            ammoSlot.Clear();

        message = $"[SHOOT] {weapon.itemName} fired! Ammo: {ammoName} | Damage: {weapon.damage}";
        OnInventoryChanged?.Invoke();
        return true;
    }

    // Adding Cartridges
    public bool TryAddCartridges(ItemDatabase database, out string message)
    {
        LastAffectedSlots.Clear();

        const int amountPerType = 30;
        var log = new System.Text.StringBuilder();
        bool anyAdded = false;

        foreach (ItemData ammoData in database.ammoItems)
        {
            int remaining =  amountPerType;

            // 1. Fill existing partial stacks first
            for (int i = 0; i < TotalSlots && remaining > 0; i++)
            {
                InventorySlot slot = Slots[i];
                if (slot.IsLocked || slot.IsEmpty) continue;
                if (slot.item != ammoData) continue;
                if (slot.IsFull) continue;

                int before = slot.count;
                remaining = slot.AddToStock(remaining);
                
                // Flash effect here
                LastAffectedSlots.Add(i);

                int added = slot.count - before;

                if (added > 0)
                {
                    log.AppendLine($"[AMMO] +{added} {ammoData.itemName} → slot {i+1}");
                }
            }

            // 2. Place remainder into new free slots
            while (remaining > 0)
            {
                List<int> freeSlots = GetFreeSlotsIndices();
                if (freeSlots.Count == 0)
                {
                    log.AppendLine($"[ERROR] No free slots for remaining {ammoData.itemName}.");
                    break;
                }

                int slotIndex = freeSlots[0];
                int toPlace = Mathf.Min(ammoData.maxStackSize, remaining);
                Slots[slotIndex].SetItem(ammoData, toPlace);

                // Flash effect here
                LastAffectedSlots.Add(slotIndex);

                remaining -= toPlace;
                log.AppendLine($"[AMMO] +{toPlace} {ammoData.itemName} → slot {slotIndex+1}");
                anyAdded = true;
            }
        }

        message = log.ToString().TrimEnd();

        if (anyAdded)
            OnInventoryChanged?.Invoke();

        return anyAdded;
    }

    // Adding another item
    public bool TryAddItem(ItemDatabase database, out string message)
    {
        LastAffectedSlots.Clear();

        List<int> freeSlots = GetFreeSlotsIndices();

        if (freeSlots.Count == 0)
        {
            message = "[ERROR] No free slots available.";
            return false;
        }

        ItemData randomItem = database.GetRandomAddableItem();

        if (randomItem == null)
        {
            message = "[ERROR] Item database is empty.";
            return false;
        }

        int slotIndex = freeSlots[0];
        Slots[slotIndex].SetItem(randomItem, 1);

        // Flash effect here
        LastAffectedSlots.Add(slotIndex);

        message = $"[ADD] {randomItem.itemName} → slot {slotIndex + 1}";
        OnInventoryChanged?.Invoke();
        return true;
    }

    // Removing the item from slot
    public bool TryRemoveItem(out string message)
    {
        LastAffectedSlots.Clear();

        List<int> filledSlots = GetFilledSlotsIndices();

        if (filledSlots.Count == 0)
        {
            message = "[ERROR] All slots are empty.";
            return false;
        }

        int slotIndex = filledSlots[UnityEngine.Random.Range(0, filledSlots.Count)];
        string removedName = Slots[slotIndex].item.itemName;
        Slots[slotIndex].Clear();

        // Flash effect here
        LastAffectedSlots.Add(slotIndex);

        message = $"[REMOVE] {removedName} removed from slot {slotIndex + 1}";
        OnInventoryChanged?.Invoke();
        return true;
    }
}
