using UnityEngine;
using UnityEngine.UI;

public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip buttonClick;
    public AudioClip popupOpen;
    public AudioClip popupClose;

    public Transform uiRoot;

    void Awake()
    {
        Instance = this;
        ApplySettings();
    }

    void Start()
    {
        if (uiRoot == null) return;

        foreach (Button button in uiRoot.GetComponentsInChildren<Button>(true))
        {
            SettingsToggle toggle = button.GetComponent<SettingsToggle>();

            if (toggle != null && toggle.settingKey == "Sound")
                continue;

            AudioClip clip = buttonClick;

            if (button.name == "SettingsButton" ||
                button.name == "ProfileButton")
            {
                clip = popupOpen;
            }
            else if (button.name == "CloseButton")
            {
                clip = popupClose;
            }

            button.onClick.AddListener(() => PlaySound(clip));
        }
    }

    public void ApplySettings()
    {
        if (musicSource != null)
            musicSource.mute = PlayerPrefs.GetInt("Music", 1) == 0;

        if (sfxSource != null)
            sfxSource.mute = false;
    }

    public void PlaySound(AudioClip clip)
    {
        if (PlayerPrefs.GetInt("Sound", 1) == 1 &&
            sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlaySoundToggleFeedback()
    {
        if (sfxSource != null && buttonClick != null)
            sfxSource.PlayOneShot(buttonClick);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}