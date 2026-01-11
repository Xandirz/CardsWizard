using System.Collections;
using UnityEngine;

public class UIShake : MonoBehaviour
{
    [SerializeField] private float duration = 0.18f;
    [SerializeField] private float strength = 12f;
    [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    private RectTransform rect;
    private Vector2 originalPos;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        rect = transform as RectTransform;
        originalPos = rect.anchoredPosition;
    }

    public void Shake()
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float t = 0f;
        originalPos = rect.anchoredPosition;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float k = curve.Evaluate(Mathf.Clamp01(t));

            Vector2 offset = Random.insideUnitCircle * strength * k;
            rect.anchoredPosition = originalPos + offset;

            yield return null;
        }

        rect.anchoredPosition = originalPos;
        shakeRoutine = null;
    }
}