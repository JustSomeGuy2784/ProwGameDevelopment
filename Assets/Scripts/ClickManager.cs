using UnityEngine;
using UnityEngine.EventSystems;

// Put this on any one object in the scene (e.g. an empty "GameManager").
public class ClickManager : MonoBehaviour
{
    public Camera cam;
    public bool debugLogs = true;

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        // Don't click through inventory buttons / UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (debugLogs) Debug.Log("Click blocked by UI element (check Raycast Target on your UI)");
            return;
        }

        Vector2 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);

        // Hit EVERYTHING under the mouse, so colliders on backgrounds don't block items
        RaycastHit2D[] hits = Physics2D.RaycastAll(worldPos, Vector2.zero);

        foreach (RaycastHit2D hit in hits)
        {
            Interactable item = hit.collider.GetComponent<Interactable>();
            if (item != null)
            {
                if (debugLogs) Debug.Log("Clicked: " + item.name);
                item.Interact();
                return;
            }
        }

        if (debugLogs) Debug.Log("Clicked, but no Interactable found at " + worldPos);
    }
}
