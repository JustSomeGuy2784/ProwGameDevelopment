using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CloseUpView : Interactable
{
    public static CloseUpView Current;   // the close-up that's open right now (or null)

    [Header("Close-up")]
    public GameObject closeUp;           // the close-up object (leave it UNTICKED in the editor)
    public GameObject solvedCloseUp;     // optional second close-up object (e.g. Laptop_Close-up_solved)
    public GameObject backButton;        // drag BackButton here

    void Start()
    {
        if (closeUp != null) closeUp.SetActive(false);
        if (solvedCloseUp != null) solvedCloseUp.SetActive(false);
        if (backButton != null) backButton.SetActive(false);
    }

    public override void Interact()
    {
        Open();
    }

    public void Open()
    {
        if (closeUp == null) return;
        closeUp.SetActive(true);
        if (backButton != null) backButton.SetActive(true);
        Current = this;
    }

    public void Close()
    {
        if (closeUp != null) closeUp.SetActive(false);
        if (solvedCloseUp != null) solvedCloseUp.SetActive(false);
        if (backButton != null) backButton.SetActive(false);
        if (Current == this || Current != null) Current = null;
        Debug.Log("CloseUpView closed. Current is now: " + (Current == null ? "null" : Current.name));
    }

    void Update()
    {
        if (Current == this && ExitPressed()) Close();
    }

    void OnDisable()
    {
        // e.g. the room got hidden while the close-up was open
        if (Current == this) Close();
    }

    bool ExitPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
#endif
    }
}