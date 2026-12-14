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

    void Update()
    {
        if (!ClickedThisFrame()) return;

        if (debugLogs) Debug.Log("MOUSE CLICK DETECTED");

        // Don't click through inventory buttons / UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (debugLogs) Debug.Log("Click blocked by UI element (check Raycast Target on your UI)");
            return;
        }

        Vector2 worldPos = cam.ScreenToWorldPoint(MouseScreenPosition());

        // Hit EVERYTHING under the mouse, so colliders on backgrounds don't block items
        RaycastHit2D[] hits = Physics2D.RaycastAll(worldPos, Vector2.zero);

        foreach (RaycastHit2D hit in hits)
        {
            Interactable item = hit.collider.GetComponent<Interactable>();
            if (item != null)
            {
                // While a close-up is open, only things inside it can be clicked
                if (CloseUpView.Current != null && CloseUpView.Current.closeUp != null &&
                    !item.transform.IsChildOf(CloseUpView.Current.closeUp.transform))
                    continue;

                if (debugLogs) Debug.Log("Clicked: " + item.name);
                item.Interact();
                return;
            }
        }

        if (debugLogs) Debug.Log("Clicked, but no Interactable found at " + worldPos);
    }
}
