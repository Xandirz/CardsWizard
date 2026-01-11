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

    [Header("Play drop animation")]
    [SerializeField, Range(0.05f, 0.5f)] private float playMoveDuration = 0.12f;
    [SerializeField, Range(0.05f, 0.7f)] private float playAlphaUpDuration = 0.20f;
    [SerializeField, Range(0.05f, 0.7f)] private float playFadeOutDuration = 0.15f;
    [SerializeField] private AnimationCurve playCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

// NEW: scale-pop
    [SerializeField, Range(1.0f, 1.4f)] private float popScale = 1.12f;
    [SerializeField, Range(0.0f, 0.25f)] private float popHold = 0.03f;     // маленькая пауза на пике
    [SerializeField, Range(0.6f, 1.0f)] private float shrinkScale = 0.92f;  // во время исчезновения



    private bool isResolvingPlay;

    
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
        if (isResolvingPlay) return;

        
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
        if (isResolvingPlay) return;
        


        // 1) Проверяем, отпустили ли над play-зоной (пока blocksRaycasts ещё false)
        var rayObj = eventData.pointerCurrentRaycast.gameObject;
        var playZone = rayObj != null ? rayObj.GetComponentInParent<CardPlayDropZone>() : null;

        if (playZone != null)
        {
            isResolvingPlay = true;

            // placeholder больше не нужен — иначе останется "дырка" в LayoutGroup
            if (placeholder != null) Destroy(placeholder);
            placeholder = null;
            placeholderRect = null;

            // фиксируем карту поверх UI и отключаем любые клики/рейкасты
            canvasGroup.blocksRaycasts = false;

            // запускаем красивое "сыграть и исчезнуть"
            if (snapRoutine != null) StopCoroutine(snapRoutine);
            snapRoutine = StartCoroutine(PlayDropSequence(playZone.transform as RectTransform));
            return;
        }

        // ----- обычный сценарий (твой текущий) -----
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        if (placeholderRect == null)
        {
            transform.SetParent(originalParent, false);
            transform.SetSiblingIndex(originalSiblingIndex);
            return;
        }

        var parentRect = originalParent as RectTransform;
        if (parentRect != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);

        if (snapRoutine != null) StopCoroutine(snapRoutine);
        snapRoutine = StartCoroutine(SnapToPlaceholderThenInsert());
    }
        
private IEnumerator PlayDropSequence(RectTransform zoneRect)
{
    var card = GetComponent<Card>();
    var img = card != null ? card.Image : GetComponent<Image>(); // Card.Image есть :contentReference[oaicite:1]{index=1}

    canvasGroup.alpha = 1f;

    Vector3 startPos = rect.position;
    Vector3 endPos = zoneRect != null ? zoneRect.position : rect.position;

    // базовый scale (важно: у тебя могут быть разные размеры карт)
    Vector3 baseScale = rect.localScale;
    Vector3 targetPopScale = baseScale * popScale;

    float startA = 1f;
    if (img != null) startA = img.color.a;

    // -------- 1) Приземление + рост альфы + POP --------
    float durMove = Mathf.Max(0.0001f, playMoveDuration);
    float durUp = Mathf.Max(0.0001f, playAlphaUpDuration);

    // pop сделаем быстрым: половина времени alpha-up, но не меньше 0.06s
    float durPopUp = Mathf.Max(0.06f, durUp * 0.5f);

    float dur = Mathf.Max(durMove, durUp); // общий “таймлайн” фазы 1
    float t = 0f;

    while (t < 1f)
    {
        t += Time.unscaledDeltaTime / dur;
        float nt = Mathf.Clamp01(t);
        float k = playCurve != null ? playCurve.Evaluate(nt) : nt;

        // движение
        if (playMoveDuration > 0f)
            rect.position = Vector3.LerpUnclamped(startPos, endPos, k);

        // альфа вверх до 1
        if (img != null)
        {
            float aK = durUp > 0f ? Mathf.Clamp01((nt * dur) / durUp) : 1f;
            float a = Mathf.Lerp(startA, 1f, aK);
            var c = img.color;
            c.a = a;
            img.color = c;
        }

        // scale pop (вверх быстро, затем чуть обратно к baseScale к концу фазы)
        float elapsed = nt * dur;

        if (elapsed <= durPopUp)
        {
            // быстро растём до popScale
            float s = Mathf.Clamp01(elapsed / durPopUp);
            float sk = playCurve != null ? playCurve.Evaluate(s) : s;
            rect.localScale = Vector3.LerpUnclamped(baseScale, targetPopScale, sk);
        }
        else
        {
            // мягко возвращаемся к baseScale к концу первой фазы
            float backT = Mathf.InverseLerp(durPopUp, dur, elapsed);
            float backK = playCurve != null ? playCurve.Evaluate(backT) : backT;
            rect.localScale = Vector3.LerpUnclamped(targetPopScale, baseScale, backK);
        }

        yield return null;
    }

    rect.position = endPos;
    rect.localScale = baseScale;

    // маленькая “паузка” на сыгранности
    if (popHold > 0f)
        yield return new WaitForSecondsRealtime(popHold);

    // -------- 2) Разыгрываем карту --------
    // Play() вызывает behaviour.OnPlay() :contentReference[oaicite:2]{index=2}
    if (card != null) card.Play();

    // -------- 3) Fade out + shrink --------
    float durFade = Mathf.Max(0.0001f, playFadeOutDuration);
    float f = 0f;

    float fromA = 1f;
    if (img != null) fromA = img.color.a;

    Vector3 endShrinkScale = baseScale * shrinkScale;

    while (f < 1f)
    {
        f += Time.unscaledDeltaTime / durFade;
        float nf = Mathf.Clamp01(f);
        float fk = playCurve != null ? playCurve.Evaluate(nf) : nf;

        // альфа к 0
        if (img != null)
        {
            float a = Mathf.Lerp(fromA, 0f, fk);
            var c = img.color;
            c.a = a;
            img.color = c;
        }

        // shrink к концу
        rect.localScale = Vector3.LerpUnclamped(baseScale, endShrinkScale, fk);

        yield return null;
    }

    Destroy(gameObject);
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
