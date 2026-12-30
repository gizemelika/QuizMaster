using UnityEngine;
using UnityEngine.UI;

public class BottomNavigation : MonoBehaviour
{
    public RectTransform navSelection;

    public Button ranksButton;
    public Button homeButton;
    public Button shopButton;
    public Button coinPlusButton;

    [Header("Pages")]
    public GameObject[] homeObjects;
    public GameObject shopPanel;
    public GameObject ranksPanel;

    public float smoothTime = 0.12f;

    private float targetX;
    private float velocity;

    void Start()
    {
        homeButton.onClick.AddListener(ShowHome);
        shopButton.onClick.AddListener(ShowShop);
        ranksButton.onClick.AddListener(ShowRanks);

        if (coinPlusButton != null)
            coinPlusButton.onClick.AddListener(ShowShop);

        ShowHome();

        Vector2 position = navSelection.anchoredPosition;
        position.x = targetX;
        navSelection.anchoredPosition = position;
    }

    public void ShowHome()
    {
        ShowPage(homeButton, true, false, false);
    }

    public void ShowShop()
    {
        ShowPage(shopButton, false, true, false);
    }

    public void ShowRanks()
    {
        if (ranksPanel != null)
            ShowPage(ranksButton, false, false, true);
    }

    void ShowPage(Button button, bool home, bool shop, bool ranks)
    {
        foreach (GameObject obj in homeObjects)
        {
            if (obj != null)
                obj.SetActive(home);
        }

        if (shopPanel != null)
            shopPanel.SetActive(shop);

        if (ranksPanel != null)
            ranksPanel.SetActive(ranks);

        targetX = button.GetComponent<RectTransform>()
            .anchoredPosition.x;
    }

    void Update()
    {
        Vector2 position = navSelection.anchoredPosition;

        position.x = Mathf.SmoothDamp(
            position.x,
            targetX,
            ref velocity,
            smoothTime,
            Mathf.Infinity,
            Time.unscaledDeltaTime
        );

        navSelection.anchoredPosition = position;
    }
}