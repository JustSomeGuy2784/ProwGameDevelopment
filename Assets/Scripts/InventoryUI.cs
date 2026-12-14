using UnityEngine;
using UnityEngine.UI;

// Put on a UI panel. Drag your slot Buttons (each with a child Image) into the lists.
public class InventoryUI : MonoBehaviour
{
    public Button[] slots;
    public Image[] slotIcons;      // the Image showing the item sprite in each slot
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    void Start()
    {
        if (slotIcons.Length != slots.Length)
            Debug.LogWarning("InventoryUI: Slots (" + slots.Length + ") and Slot Icons (" +
                             slotIcons.Length + ") must be the same size.");

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                Debug.LogWarning("InventoryUI: Slots element " + i + " is empty (None).");
                continue;
            }
            int index = i; // capture for the lambda
            slots[i].onClick.AddListener(() => OnSlotClicked(index));
        }

        if (Inventory.Instance != null)
            Inventory.Instance.OnChanged += Refresh;
        else
            Debug.LogWarning("InventoryUI: no Inventory found. Add the Inventory script to GameManager.");

        Refresh();
    }

    void OnDestroy()
    {
        if (Inventory.Instance != null)
            Inventory.Instance.OnChanged -= Refresh;
    }

    void OnSlotClicked(int index)
    {
        var items = Inventory.Instance.items;
        if (index < items.Count)
        {
            Inventory.Instance.Select(items[index].id);
            MessageUI.Instance.Show("Selected: " + items[index].id);
        }
    }

    void Refresh()
    {
        if (Inventory.Instance == null) return;
        var items = Inventory.Instance.items;

        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null)
            {
                Debug.LogWarning("InventoryUI: Slot Icons element " + i + " is empty (None). Drag the Icon Image in.");
                continue;
            }

            bool filled = i < items.Count;
            slotIcons[i].enabled = filled;
            if (filled)
            {
                slotIcons[i].sprite = items[i].icon;
                slotIcons[i].color = (items[i].id == Inventory.Instance.SelectedId)
                    ? selectedColor : normalColor;
            }
        }
    }
}
