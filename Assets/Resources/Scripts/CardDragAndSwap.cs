using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class CardDragAndSwap : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Auto (can be empty)")]
    [SerializeField] private Transform content;
    [SerializeField] private Canvas canvas;

    [Header("Balatro-like motion")]
    [SerializeField, Range(0.05f, 0.5f)] private float snapDuration = 0.15f;
    [SerializeField] private AnimationCurve snapCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private RectTransform rect;
    private CanvasGroup canvasGroup;

    private Transform originalParent;
    private int originalSiblingIndex;

    private GameObject placeholder;
    private RectTransform placeholderRect;

    private Coroutine snapRoutine;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (content == null) content = transform.parent;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (snapRoutine != null)
        {
            StopCoroutine(snapRoutine);
            snapRoutine = null;
        }

        if (content == null) content = transform.parent;

        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();

        // Placeholder держит место в LayoutGroup
        placeholder = new GameObject("CardPlaceholder");
        placeholderRect = placeholder.AddComponent<RectTransform>();
        placeholderRect.SetParent(originalParent, false);
        placeholderRect.SetSiblingIndex(originalSiblingIndex);

        var le = placeholder.AddComponent<LayoutElement>();
        var myLE = GetComponent<LayoutElement>();
        if (myLE != null)
        {
            le.preferredWidth = myLE.preferredWidth;
            le.preferredHeight = myLE.preferredHeight;
            le.flexibleWidth = myLE.flexibleWidth;
            le.flexibleHeight = myLE.flexibleHeight;
        }
        else
        {
            le.preferredWidth = rect.rect.width;
            le.preferredHeight = rect.rect.height;
        }

        // Перетаскиваем поверх всего UI
        transform.SetParent(canvas.transform, true);

        // Чтобы Raycast проходил сквозь карту и мы могли определить цель
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.95f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.position = eventData.position;

        var targetIndex = GetIndexUnderPointer(eventData);
        if (targetIndex >= 0)
            placeholderRect.SetSiblingIndex(targetIndex);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        if (placeholderRect == null)
        {
            // если что-то пошло не так — просто вернём в родителя
            transform.SetParent(originalParent, false);
            transform.SetSiblingIndex(originalSiblingIndex);
            return;
        }

        // Важно: форсим пересчёт Layout, чтобы placeholder имел актуальную позицию
        var parentRect = originalParent as RectTransform;
        if (parentRect != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);

        // Плавно летим к placeholder в мировых координатах
        if (snapRoutine != null) StopCoroutine(snapRoutine);
        snapRoutine = StartCoroutine(SnapToPlaceholderThenInsert());
    }

    private IEnumerator SnapToPlaceholderThenInsert()
    {
        Vector3 startPos = rect.position;
        Vector3 endPos = placeholderRect.position;

        float t = 0f;
        float dur = Mathf.Max(0.0001f, snapDuration);

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / dur;
            float k = snapCurve != null ? snapCurve.Evaluate(Mathf.Clamp01(t)) : Mathf.Clamp01(t);
            rect.position = Vector3.LerpUnclamped(startPos, endPos, k);
            yield return null;
        }

        rect.position = endPos;

        // Теперь вставляем карту на место placeholder
        transform.SetParent(originalParent, false);
        transform.SetSiblingIndex(placeholderRect.GetSiblingIndex());

        Destroy(placeholder);
        placeholder = null;
        placeholderRect = null;

        snapRoutine = null;
    }

    private int GetIndexUnderPointer(PointerEventData eventData)
    {
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        for (int i = 0; i < results.Count; i++)
        {
            var other = results[i].gameObject.GetComponentInParent<CardDragAndSwap>();
            if (other != null && other != this && other.transform.parent == originalParent)
                return other.transform.GetSiblingIndex();
        }

        return -1;
    }
}
