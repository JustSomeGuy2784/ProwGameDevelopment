using UnityEngine;

public class KeypadButton : Interactable
{
    [Header("Keypad")]
    public string value = "1";

    KeypadPuzzle puzzle;

    public override void Interact()
    {
        if (puzzle == null) puzzle = GetComponentInParent<KeypadPuzzle>();
        if (puzzle != null) puzzle.Press(value);
    }
}
