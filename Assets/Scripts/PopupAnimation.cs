using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class PopupAnimation : MonoBehaviour
{
    public RectTransform panel;
    public float duration = 0.18f;

    private CanvasGroup group;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        group.alpha = 0;
        panel.localScale = Vector3.one * 0.85f;

        StartCoroutine(Animate(true));
    }

    public void Close()
    {
        StopAllCoroutines();
        StartCoroutine(Animate(false));
    }

    IEnumerator Animate(bool opening)
    {
        float elapsed = 0;
        float startAlpha = group.alpha;
        float endAlpha = opening ? 1f : 0f;

        Vector3 startScale = panel.localScale;
        Vector3 endScale = Vector3.one *
            (opening ? 1f : 0.85f);

        group.interactable = false;
        group.blocksRaycasts = true;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.SmoothStep(
                0, 1, Mathf.Clamp01(elapsed / duration));

            group.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            panel.localScale = Vector3.Lerp(startScale, endScale, t);

            yield return null;
        }

        group.alpha = endAlpha;
        panel.localScale = endScale;

        group.interactable = opening;

        if (!opening)
            gameObject.SetActive(false);
    }
}