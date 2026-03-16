using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;
    public Sprite icon;
    public ItemType itemType;

    [Header("Weight")]
    public float weightPerUnit = 1f;

    [Header("Ammo Settings")]
    public AmmoType ammoType = AmmoType.None;
    public int maxStackSize = 1;

    [Header("Weapon Settings")]
    public AmmoType requiredAmmoType = AmmoType.None;
    public float damage = 0f;

    [Header("Armor Settings")]
    public ArmorSlot armorSlot = ArmorSlot.None;
    public int protection = 0;
}
