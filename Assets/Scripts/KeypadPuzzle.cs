using UnityEngine;
using TMPro;

public class KeypadPuzzle : MonoBehaviour
{
    public string correctCode = "4197";

    [Header("Display")]
    public TMP_Text enteredText;          // world-space TextMeshPro over the dashes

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

    void Start()
    {
        if (!solved)
        {
            if (unsolvedImage != null) unsolvedImage.SetActive(true);
            if (solvedImage != null) solvedImage.SetActive(false);
            Refresh();
        }
    }

    public void Press(string value)
    {
        if (solved) return;

        if (value == "ENTER")
        {
            Submit();
            return;
        }

        if (value == "DEL")
        {
            if (entry.Length > 0) entry = entry.Substring(0, entry.Length - 1);
        }
        else if (entry.Length < correctCode.Length)
        {
            entry += value;
        }
        Refresh();
    }

    void Submit()
    {
        if (entry == correctCode)
        {
            Solve();
        }
        else
        {
            MessageUI.Instance.Show(wrongText);
            entry = "";
            Refresh();
        }
    }

    void Solve()
    {
        solved = true;

        if (unsolvedImage != null) unsolvedImage.SetActive(false);
        if (solvedImage != null) solvedImage.SetActive(true);
        if (keypadButtons != null) keypadButtons.SetActive(false);
        if (enteredText != null) enteredText.gameObject.SetActive(false);

        if (keyToReveal != null) keyToReveal.SetActive(true);   // the key spawns in

        MessageUI.Instance.Show(solvedText);
    }

    void Refresh()
    {
        if (enteredText != null) enteredText.text = entry;
    }
}
