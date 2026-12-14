using UnityEngine;

// Put this on any clickable object. It needs a Collider2D (e.g. BoxCollider2D).
public class Interactable : MonoBehaviour
{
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

    [Header("Door (optional)")]
    public GameObject targetRoom;      // drag the room this door leads to

    public virtual void Interact()
    {
        // 1. Requires an item?
        if (!string.IsNullOrEmpty(requiredItemId))
        {
            if (Inventory.Instance.SelectedId == requiredItemId)
            {
                MessageUI.Instance.Show(successText);
                if (consumeItemOnSuccess) Inventory.Instance.Remove(requiredItemId);
                requiredItemId = ""; // now unlocked for good

                if (targetRoom != null) RoomManager.Instance.GoToRoom(targetRoom);
                else if (destroyOnSuccess) Destroy(gameObject);
            }
            else
            {
                MessageUI.Instance.Show(needItemText);
            }
            return;
        }

        // 2. Door (unlocked)? Go to the next room.
        if (targetRoom != null)
        {
            RoomManager.Instance.GoToRoom(targetRoom);
            return;
        }

        // 3. Pickup?
        if (isPickup)
        {
            Inventory.Instance.Add(itemId, icon);
            MessageUI.Instance.Show(pickupText);
            Destroy(gameObject);
            return;
        }

        // 4. Otherwise just examine
        MessageUI.Instance.Show(examineText);
    }
}
