using UnityEngine;
using UnityEngine.UI;

public class AvatarSelector : MonoBehaviour
{
    public Image profileIcon;
    public Button[] avatarButtons = new Button[4];
    public PopupAnimation popupAnimation;

    private Sprite[] avatars;

    void Start()
    {
        avatars = new Sprite[avatarButtons.Length];

        for (int i = 0; i < avatarButtons.Length; i++)
        {
            int index = i;

            Button button = avatarButtons[i];

            if (button == null) continue;

            Transform icon = button.transform.Find("AvatarIcon");

            if (icon == null) continue;

            avatars[i] = icon.GetComponent<Image>().sprite;

            button.onClick.AddListener(
                () => SelectAvatar(index));
        }

        int selected = PlayerPrefs.GetInt("SelectedAvatar", 3);

        if (selected >= 0 && selected < avatars.Length &&
            avatars[selected] != null)
        {
            profileIcon.sprite = avatars[selected];
        }
    }

    public void SelectAvatar(int index)
    {
        if (index < 0 || index >= avatars.Length ||
            avatars[index] == null) return;

        profileIcon.sprite = avatars[index];

        PlayerPrefs.SetInt("SelectedAvatar", index);
        PlayerPrefs.Save();

        if (popupAnimation != null)
            popupAnimation.Close();
    }
}