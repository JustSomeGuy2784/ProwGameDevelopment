using UnityEngine;
using TMPro;

public class KeypadPuzzle : MonoBehaviour
{
    public string correctCode = "4197";

    [Header("Display")]
    public TMP_Text enteredText;          // world-space TextMeshPro over the dashes
    public bool spaceBetweenChars = true; // set true if dashes on screen look like "- - - -"

    [Header("Images")]
    public GameObject unsolvedImage;      // laptop with the keypad
    public GameObject solvedImage;        // laptop showing the message
    public GameObject keypadButtons;      // parent holding all 12 button zones

    [Header("Reward")]
    public GameObject keyToReveal;        // the key (leave it UNTICKED in the editor)

    [Header("Messages")]
    [TextArea] public string wrongText = "Incorrect password.";
    [TextArea] public string solvedText = "The laptop unlocks. A message appears on screen.";

    string entry = "";
    bool solved;

    void OnEnable()
    {
        // Reapply the saved solved/unsolved state whenever this object activates
        if (solved)
        {
            if (unsolvedImage != null) unsolvedImage.SetActive(false);
            if (solvedImage != null) solvedImage.SetActive(true);
            if (keypadButtons != null) keypadButtons.SetActive(false);
            if (enteredText != null) enteredText.gameObject.SetActive(false);
        }
        else
        {
            if (unsolvedImage != null) unsolvedImage.SetActive(true);
            if (solvedImage != null) solvedImage.SetActive(false);
            if (keypadButtons != null) keypadButtons.SetActive(true);
            if (enteredText != null) enteredText.gameObject.SetActive(true);
            Refresh();
        }
    }

    void Start()
    {
        // Only run initial setup if the puzzle hasn't been solved yet
        if (!solved)
        {
            // Show the unsolved laptop screen
            if (unsolvedImage != null) unsolvedImage.SetActive(true);
            // Hide the solved laptop screen
            if (solvedImage != null) solvedImage.SetActive(false);
            // Draw initial dashes on the display
            Refresh();
        }
    }

    public void Press(string value)
    {
        // Ignore button presses once the puzzle is solved
        if (solved) return;

        // Handle green checkmark / submit action
        if (value == "ENTER")
        {
            Submit();
            return;
        }

        // Handle red X / delete action (removes last entered digit going back toward the left)
        if (value == "DEL")
        {
            // Only remove a character if at least one digit has been entered
            if (entry.Length > 0) entry = entry.Substring(0, entry.Length - 1);
        }
        // Handle digit presses up to the length of the code (4 digits)
        else if (entry.Length < correctCode.Length)
        {
            // Append the digit from left to right
            entry += value;
        }

        // Update the text display after any change
        Refresh();
    }

    void Submit()
    {
        // Only unlock when the full 4-digit pin matches 4197
        if (entry == correctCode)
        {
            Solve();
        }
        // If incorrect, do nothing and leave the current entry as-is
    }

    void Solve()
    {
        // Mark the puzzle as completed
        solved = true;

        // Swap from the keypad screen to the solved screen
        if (unsolvedImage != null) unsolvedImage.SetActive(false);
        if (solvedImage != null) solvedImage.SetActive(true);
        // Disable keypad interaction and hide the typed pin text
        if (keypadButtons != null) keypadButtons.SetActive(false);
        if (enteredText != null) enteredText.gameObject.SetActive(false);

        // Reveal the reward key if assigned
        if (keyToReveal != null) keyToReveal.SetActive(true);

        // Show the solved message
        MessageUI.Instance.Show(solvedText);
    }

    void Refresh()
    {
        // Exit early if no TMP_Text is assigned
        if (enteredText == null) return;

        // Start with whatever digits have been entered so far
        string display = entry;

        // Pad remaining slots up to 4 characters with '-'
        while (display.Length < correctCode.Length)
        {
            display += "-";
        }

        // Optionally separate characters with spaces to match "- - - -"
        if (spaceBetweenChars)
        {
            display = string.Join(" ", display.ToCharArray());
        }

        // Push the formatted string to the TextMeshPro component
        enteredText.text = display;
    }
}