using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Inventory/Item Database")]
public class ItemDatabase : ScriptableObject
{
    [Header("All Items")]
    public ItemData[] allItems;

    [Header("Weapon Only")]
    public ItemData[] weapons;

    [Header("Ammo Only")]
    public ItemData[] ammoItems;

    [Header("Non-Ammo Addable Items (weapons + armor)")]
    public ItemData[] addableItems;

    
    public ItemData GetAmmoForType(AmmoType type)
    {
        foreach(var item in ammoItems)
            if(item.ammoType == type)
                return item;
        
        return null;
    }

    public ItemData GetRandomAddableItem()
    {
        if(addableItems == null || addableItems.Length == 0) return null;

        return addableItems[Random.Range(0, addableItems.Length)];
    }
}
