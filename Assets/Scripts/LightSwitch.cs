using UnityEngine;

public class LightSwitch : Interactable
{
    [Header("Room images")]
    public GameObject lightsOnImage;        // the lit room background
    public GameObject lightsOffImage;       // the dark room background
    public bool lightsOnAtStart = true;

    [Header("Optional: objects only visible with lights on / off")]
    public GameObject[] showWhenLightsOn;
    public GameObject[] showWhenLightsOff;

    [Header("Optional switch visuals")]
    public Sprite switchOnSprite;
    public Sprite switchOffSprite;

    [Header("Messages")]
    public string lightsOnText = "You turn the lights on.";
    public string lightsOffText = "You turn the lights off.";

    public bool LightsOn { get; private set; }

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        SetLights(lightsOnAtStart, false);
    }

    public override void Interact()
    {
        SetLights(!LightsOn, true);
    }

    void SetLights(bool on, bool showMessage)
    {
        LightsOn = on;

        if (lightsOnImage != null) lightsOnImage.SetActive(on);
        if (lightsOffImage != null) lightsOffImage.SetActive(!on);

        foreach (GameObject go in showWhenLightsOn)
            if (go != null) go.SetActive(on);
        foreach (GameObject go in showWhenLightsOff)
            if (go != null) go.SetActive(!on);

        if (sr != null)
        {
            if (on && switchOnSprite != null) sr.sprite = switchOnSprite;
            if (!on && switchOffSprite != null) sr.sprite = switchOffSprite;
        }

        if (showMessage)
            MessageUI.Instance.Show(on ? lightsOnText : lightsOffText);
    }
}
