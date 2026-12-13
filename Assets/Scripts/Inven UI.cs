using UnityEngine;
using UnityEngine.UI;

public class InvenUI : MonoBehaviour
{
    public Button[] slots;
    public Image[] slotIcons;      // the Image showing the item sprite in each slot
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    void Start()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i; // capture for the lambda
            slots[i].onClick.AddListener(() => OnSlotClicked(index));
        }
        Inventory.Instance.OnChanged += Refresh;
        Refresh();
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
        var items = Inventory.Instance.items;
        for (int i = 0; i < slots.Length; i++)
        {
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



