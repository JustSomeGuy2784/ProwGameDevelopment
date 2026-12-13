using UnityEngine;

public class Interactable : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
[Header("Basic")]
    public string displayName = "Thing";
    [TextArea] public string examineText = "It's just a thing.";

    [Header("Pickup (optional)")]
    public bool isPickup = false;
    public string itemId = "key";      // unique ID for inventory
    public Sprite icon;                // inventory icon
    [TextArea] public string pickupText = "You picked it up.";

    [Header("Needs an item (optional) - e.g. a locked door")]
    public string requiredItemId = ""; // leave empty if not needed
    [TextArea] public string needItemText = "It's locked.";
    [TextArea] public string successText = "It opens!";
    public bool destroyOnSuccess = false;
    public bool consumeItemOnSuccess = true;

    public void Interact()
    {
        // 1. Requires an item?
        if (!string.IsNullOrEmpty(requiredItemId))
        {
            if (Inventory.Instance.SelectedId == requiredItemId)
            {
                MessageUI.Instance.Show(successText);
                if (consumeItemOnSuccess) Inventory.Instance.Remove(requiredItemId);
                if (destroyOnSuccess) Destroy(gameObject);
                requiredItemId = ""; // now unlocked, later clicks just examine
            }
            else
            {
                MessageUI.Instance.Show(needItemText);
            }
            return;
        }

        // 2. Pickup?
        if (isPickup)
        {
            Inventory.Instance.Add(itemId, icon);
            MessageUI.Instance.Show(pickupText);
            Destroy(gameObject);
            return;
        }

        // 3. Otherwise just examine
        MessageUI.Instance.Show(examineText);
    }
}


