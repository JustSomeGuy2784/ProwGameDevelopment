using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ClickManager : MonoBehaviour
{
    public Camera cam;
    public bool debugLogs = true;

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    bool ClickedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    Vector2 MouseScreenPosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current.position.ReadValue();
#else
        return Input.mousePosition;
#endif
    }

    string TopUIObjectName(Vector2 screenPos)
    {
        var data = new PointerEventData(EventSystem.current) { position = screenPos };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);
        return results.Count > 0 ? results[0].gameObject.name : "unknown";
    }

    void Update()
    {
        if (!ClickedThisFrame()) return;

        Vector2 screenPos = MouseScreenPosition();
        if (debugLogs) Debug.Log("MOUSE CLICK DETECTED");

        // Don't click through UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (debugLogs) Debug.Log("Click blocked by UI object: " + TopUIObjectName(screenPos) +
                                     "  (untick Raycast Target on it if it shouldn't be clickable)");
            return;
        }

        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);
        RaycastHit2D[] hits = Physics2D.RaycastAll(worldPos, Vector2.zero);

        Interactable best = null;
        int bestOrder = int.MinValue;
        float bestArea = float.MaxValue;
        string hitNames = "";

        foreach (RaycastHit2D hit in hits)
        {
            hitNames += hit.collider.name + ", ";

            Interactable item = hit.collider.GetComponent<Interactable>();
            if (item == null) continue;

            // While a close-up is open, only things inside it can be clicked
            if (CloseUpView.Current != null && CloseUpView.Current.closeUp != null &&
                !item.transform.IsChildOf(CloseUpView.Current.closeUp.transform))
                continue;

            // Pick the one drawn in front; if tied, the smaller (more specific) one
            SpriteRenderer sr = hit.collider.GetComponent<SpriteRenderer>();
            int order = sr != null ? sr.sortingOrder : 0;
            Vector3 size = hit.collider.bounds.size;
            float area = size.x * size.y;

            if (order > bestOrder || (order == bestOrder && area < bestArea))
            {
                best = item;
                bestOrder = order;
                bestArea = area;
            }
        }

        if (debugLogs)
            Debug.Log("Colliders under mouse: " + (hitNames == "" ? "NONE" : hitNames));

        if (best != null)
        {
            if (debugLogs) Debug.Log("Clicked: " + best.name);
            best.Interact();
        }
        else if (debugLogs)
        {
            Debug.Log("No clickable Interactable found" +
                      (CloseUpView.Current != null ? " (a close-up is open, so only things inside it work)" : ""));
        }
    }
}
