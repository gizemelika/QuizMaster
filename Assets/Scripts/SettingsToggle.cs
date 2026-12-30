using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public class SettingsToggle : MonoBehaviour
{
    public Sprite onSprite;
    public Sprite offSprite;
    public string settingKey;

    private bool isOn;
    private Image toggleImage;

    void Awake()
    {
        toggleImage = GetComponent<Image>();

        isOn = PlayerPrefs.GetInt(settingKey, 1) == 1;

        UpdateVisual();

        GetComponent<Button>().onClick.AddListener(Toggle);
    }

    public void Toggle()
    {
        isOn = !isOn;

        PlayerPrefs.SetInt(settingKey, isOn ? 1 : 0);
        PlayerPrefs.Save();

        UpdateVisual();

        GameAudio.Instance?.ApplySettings();

        if (settingKey == "Sound")
        {
            GameAudio.Instance?.PlaySoundToggleFeedback();
        }

        if (settingKey == "Vibration" && isOn)
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }

    void UpdateVisual()
    {
        toggleImage.sprite = isOn ? onSprite : offSprite;
    }
}