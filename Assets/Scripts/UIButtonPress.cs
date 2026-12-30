using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonPress : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler,
    IPointerExitHandler
{
    private Vector3 originalScale;
    private bool pressed;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        Vector3 target = pressed
            ? originalScale * 0.95f
            : originalScale;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            target,
            1f - Mathf.Exp(-25f * Time.unscaledDeltaTime)
        );
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressed = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pressed = false;
    }

    void OnDisable()
    {
        pressed = false;
        transform.localScale = originalScale;
    }
}