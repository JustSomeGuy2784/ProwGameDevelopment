using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Transform inventoryContent;
    [SerializeField] private GameObject inventoryButtonPrefab;

    private List<string> items = new List<string>();
    private string selectedItem;

    public string SelectedItem => selectedItem;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        ShowMessage("Click around the room to investigate.");
        RefreshInventory();
    }

    public void AddItem(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            return;

        if (items.Contains(itemName))
            return;

        items.Add(itemName);

        // Automatically select newly collected items.
        selectedItem = itemName;

        RefreshInventory();
    }

    public bool HasItem(string itemName)
    {
        return items.Contains(itemName);
    }

    public bool RemoveItem(string itemName)
    {
        if (!items.Remove(itemName))
            return false;

        if (selectedItem == itemName)
            selectedItem = null;

        RefreshInventory();
        return true;
    }

    public void SelectItem(string itemName)
    {
        if (!items.Contains(itemName))
            return;

        // Clicking the selected item again deselects it.
        if (selectedItem == itemName)
        {
            selectedItem = null;
            ShowMessage("Item deselected.");
        }
        else
        {
            selectedItem = itemName;
            ShowMessage("Selected " + itemName + ". Click something to use it.");
        }

        RefreshInventory();
    }

    public void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }

    private void RefreshInventory()
    {
        if (inventoryContent == null || inventoryButtonPrefab == null)
            return;

        // Remove old inventory buttons.
        for (int i = inventoryContent.childCount - 1; i >= 0; i--)
        {
            Destroy(inventoryContent.GetChild(i).gameObject);
        }

        // Create one button for every inventory item.
        foreach (string item in items)
        {
            GameObject newButton =
                Instantiate(inventoryButtonPrefab, inventoryContent);

            TMP_Text label = newButton.GetComponentInChildren<TMP_Text>();

            if (label != null)
                label.text = item;

            Button button = newButton.GetComponent<Button>();

            if (button != null)
            {
                string capturedItem = item;
                button.onClick.AddListener(
                    () => SelectItem(capturedItem)
                );
            }

            // Make the selected item visually different.
            if (button != null && selectedItem == item)
            {
                ColorBlock colors = button.colors;
                colors.normalColor = new Color(1f, 0.85f, 0.3f);
                button.colors = colors;
            }
        }
    }
}