using UnityEngine;
using TMPro;

public class LoadingDots : MonoBehaviour
{
    private TMP_Text loadingText;
    private float startTime;

    void Start()
    {
        loadingText = GetComponent<TMP_Text>();
        loadingText.text = "Loading...";
        startTime = Time.unscaledTime;
    }

    void Update()
    {
        int dots = Mathf.FloorToInt(
            (Time.unscaledTime - startTime) / 0.4f) % 4;

        loadingText.maxVisibleCharacters = 7 + dots;
    }
}