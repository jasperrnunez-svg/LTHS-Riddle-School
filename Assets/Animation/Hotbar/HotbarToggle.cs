using System.Collections;
using UnityEngine;

public class HotbarToggle : MonoBehaviour
{
    public RectTransform hotbarPanel;

    public float hiddenY = -120f;
    public float visibleY = 50f;
    public float slideDuration = 0.25f;

    private bool isOpen = false;
    private Coroutine slideCoroutine;

    public void ToggleHotbar()
    {
        isOpen = !isOpen;
        float targetY = isOpen ? visibleY : hiddenY;

        if (slideCoroutine != null)
        {
            StopCoroutine(slideCoroutine);
        }

        slideCoroutine = StartCoroutine(SlideToPosition(targetY));
    }

    private IEnumerator SlideToPosition(float targetY)
    {
        Vector2 startPos = hotbarPanel.anchoredPosition;
        Vector2 endPos = new Vector2(startPos.x, targetY);
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / slideDuration);
            // SmoothStep creates an ease-in, ease-out feel
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            hotbarPanel.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);
            yield return null;
        }

        hotbarPanel.anchoredPosition = endPos;
    }
}