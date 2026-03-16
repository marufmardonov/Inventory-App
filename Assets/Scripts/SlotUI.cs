using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI countLabel;
    [SerializeField] private GameObject lockOverlay;
    [SerializeField] private TextMeshProUGUI lockPriceLabel;
    [SerializeField] private Image typeBar;
    [SerializeField] private Button slotButton;
    [SerializeField] private Image borderGlow;
    [SerializeField] private CanvasGroup borderGlowGroup;

    [Header("Base Colors")]
    [SerializeField] private Color emptyColor = new Color(0.07f, 0.09f, 0.12f);
    [SerializeField] private Color filledColor = new Color(0.07f, 0.12f, 0.18f);
    [SerializeField] private Color lockedColor = new Color(0.05f, 0.06f, 0.09f);

    [Header("Flash Colors")]
    [SerializeField] private Color flashBlueColor = new Color(0f,   0.78f, 1f,  0.35f);
    [SerializeField] private Color flashGoldColor = new Color(0.94f,0.75f, 0.25f, 0.35f);
    [SerializeField] private Color flashRedColor = new Color(0.8f, 0.27f, 0.27f, 0.35f);

    [Header("Type Bar Colors")]
    [SerializeField] private Color weaponColor = new Color(1f,    0.42f, 0.21f);
    [SerializeField] private Color ammoColor = new Color(0f,    0.78f, 1f);
    [SerializeField] private Color armorColor = new Color(0.24f, 0.86f, 0.52f);
    [SerializeField] private Color headColor = new Color(0.69f, 0.43f, 1f);

    public enum FlashType { Blue, Gold, Red }

    private int slotIndex;
    private Coroutine flashCoroutine;

    public void Initialize(int index)
    {
        slotIndex = index;
        slotButton.onClick.RemoveAllListeners();
        slotButton.onClick.AddListener(OnSlotClicked);

        if (borderGlow != null)
            borderGlow.color = Color.clear;
    }

    public void Render(InventorySlot slot, int unlockPrice)
    {
        if (slot.IsLocked)
            RenderLocked(unlockPrice);
        else if (slot.IsEmpty)
            RenderEmpty();
        else
            RenderFilled(slot);
    }


    // ======================== Visual States ===========================

    private void RenderEmpty()
    {
        backgroundImage.color = emptyColor;
        iconImage.gameObject.SetActive(false);
        countLabel.gameObject.SetActive(false);
        lockOverlay.SetActive(false);
        typeBar.gameObject.SetActive(false);
    }

    private void RenderFilled(InventorySlot slot)
    {
        backgroundImage.color = filledColor;
        lockOverlay.SetActive(false);

        iconImage.gameObject.SetActive(true);
        iconImage.sprite = slot.item.icon;

        // Stack count - hide if only 1
        if (slot.count > 1)
        {
            countLabel.gameObject.SetActive(true);
            countLabel.text = slot.count.ToString();
        }
        else
        {
            countLabel.gameObject.SetActive(false);
        }

        typeBar.gameObject.SetActive(true);
        typeBar.color = GetTypeColor(slot.item.itemType);
    }

    private void RenderLocked(int unlockPrice)
    {
        backgroundImage.color = lockedColor;
        iconImage.gameObject.SetActive(false);
        countLabel.gameObject.SetActive(false);
        typeBar.gameObject.SetActive(false);

        lockOverlay.SetActive(true);
        lockPriceLabel.text = $"{unlockPrice}"; //🪙
    }

    // ================== Flash Animation =======================
    public void Flash(FlashType type = FlashType.Blue)
    {
        if (borderGlowGroup == null)
        {
            Debug.LogWarning($"Slot {slotIndex}: borderGlowGroup is null!");
            return;
        }

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashRoutine(type));
    }

    private IEnumerator FlashRoutine(FlashType type)
    {
        // Set glow color
        Color target = type switch
        {
            FlashType.Gold => flashGoldColor,
            FlashType.Red  => flashRedColor,
            _              => flashBlueColor
        };

        if (borderGlow != null)
            borderGlow.color = target;

        float duration = 0.5f;
        float half = duration / 2f;

        // Fade in
        float t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            borderGlowGroup.alpha = Mathf.Lerp(0f, 1f, t / half);
            yield return null;
        }
        borderGlowGroup.alpha = 1f;

        // Fade out
        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            borderGlowGroup.alpha = Mathf.Lerp(1f, 0f, t / half);
            yield return null;
        }

        borderGlowGroup.alpha = 0f;
        flashCoroutine = null;
    }

    // ================== Type Color ==========================
    private Color GetTypeColor(ItemType type)
    {
        switch (type)
        {
            case ItemType.Weapon: return weaponColor;
            case ItemType.Ammo: return ammoColor;
            case ItemType.Armor: return armorColor;
            case ItemType.Head: return headColor;
            default: return ammoColor;
        }
    }

    // ==================== Click Handler ===================
    private void OnSlotClicked()
    {
        InventoryModel model = GameManager.Instance.Model;
        InventorySlot slot = model.Slots[slotIndex];

        if (slot.IsLocked)
        {
            bool success = model.TryUnlockSlot(slotIndex, out string message);
            ConsoleLog.Instance.Log(message, success);
            Flash(success ? FlashType.Gold : FlashType.Red);
            return;
        }

        if (!slot.IsEmpty)
        {
            Flash(FlashType.Blue);
            ItemPopup.Instance.Show(slot, slotIndex);
        }
    }
}
