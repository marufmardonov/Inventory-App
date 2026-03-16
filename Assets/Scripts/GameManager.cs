using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private int unlockPricePerSlot = 30;
    [SerializeField] private int startingCoins = 150;

    [Header("Database")]
    [SerializeField] private ItemDatabase itemDatabase;

    [Header("Info Labels")]
    [SerializeField] private TextMeshProUGUI coinLabel;
    [SerializeField] private TextMeshProUGUI weightLabel;
    [SerializeField] private TextMeshProUGUI slotCountLabel;

    [Header("Buttons")]
    [SerializeField] private Button shootButton;
    [SerializeField] private Button addCartridgesButton;
    [SerializeField] private Button addItemButton;
    [SerializeField] private Button removeItemButton;
    [SerializeField] private Button addCoinsButton;

    [Header("Inventory UI")]
    [SerializeField] private InventoryUI inventoryUI;

    // The model here, no Unity dependencies
    public InventoryModel Model { get; private set; }

    // Singelton game pattern for Game manager to be found easily by InventoryUI
    public static GameManager Instance { get; private set; }


    // ========================= LIFECYCLE =====================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Model = new InventoryModel(unlockPricePerSlot, startingCoins);
    }

    private void Start()
    {
        // Subscribe to model events
        Model.OnInventoryChanged += RefreshInventoryUI;
        Model.OnCoinsChanged += RefreshInfoLabels;

        // Wire the button
        shootButton.onClick.AddListener(OnShootClicked);
        addCartridgesButton.onClick.AddListener(OnAddCartridgesClicked);
        addItemButton.onClick.AddListener(OnAddItemClicked);
        removeItemButton.onClick.AddListener(OnRemoveItemClicked);
        addCoinsButton.onClick.AddListener(OnAddCoinsClicked);

        // Initial UI refresh
        RefreshInfoLabels();
        RefreshInventoryUI();
    }

    private void OnDestroy()
    {
        // Unsubscribing here
        if (Model != null)
        {
            Model.OnInventoryChanged -= RefreshInventoryUI;
            Model.OnCoinsChanged -= RefreshInfoLabels;
        }
    }

    // ========== All Button Handlers ==============================

    private void OnShootClicked()
    {
        bool success = Model.TryShoot(out string message);
        ConsoleLog.Instance.Log(message, success);
    }

    private void OnAddCartridgesClicked()
    {
        bool success = Model.TryAddCartridges(itemDatabase, out string message);
        ConsoleLog.Instance.Log(message, success);
    }

    private void OnAddItemClicked()
    {
        bool success = Model.TryAddItem(itemDatabase, out string message);
        ConsoleLog.Instance.Log(message, success);
    }

    private void OnRemoveItemClicked()
    {
        bool success = Model.TryRemoveItem(out string message);
        ConsoleLog.Instance.Log(message, success);
    }

    private void OnAddCoinsClicked()
    {
        Model.AddCoins(50);
        ConsoleLog.Instance.Log($"[COINS] +50 coins. Balance: {Model.Coins}", true);
    }


    // ================== UI Refresh ==========================

    public void RefreshInfoLabels()
    {
        if (coinLabel != null)
            coinLabel.text = $"{Model.Coins}"; // I can use emoji here....

        if (weightLabel != null)
            weightLabel.text = $"{Model.GetTotalWeight():F2} kg"; // I can use emoji here....

        if (slotCountLabel != null)
        {
            int used = 0;
            int unlocked = 0;
            foreach (var slot in Model.Slots)
            {
                if (!slot.IsLocked)
                {
                    unlocked++;
                    if (!slot.IsEmpty) used++;
                }
            }
            slotCountLabel.text = $"{used}/{unlocked}";
        }
    }

    public void RefreshInventoryUI()
    {
        RefreshInfoLabels();

        if (inventoryUI != null)
            inventoryUI.Refresh();
    }
}
