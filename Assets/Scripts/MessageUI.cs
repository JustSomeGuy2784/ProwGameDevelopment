using System.Collections;
using UnityEngine;
using TMPro;

public class MessageUI : MonoBehaviour
{
        public static MessageUI Instance;
    public TMP_Text messageText;
    public float showSeconds = 3f;

    Coroutine running;

    void Awake()
    {
        Instance = this;
        messageText.text = "";
    }

    public void Show(string text)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(ShowRoutine(text));
    }

    IEnumerator ShowRoutine(string text)
    {
        messageText.text = text;
        yield return new WaitForSeconds(showSeconds);
        messageText.text = "";
    }
}



