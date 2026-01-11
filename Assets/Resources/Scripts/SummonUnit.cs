using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SummonUnit : MonoBehaviour
{
    [Header("Refs (inside summon prefab)")]
    [SerializeField] private Image summonImage;
    [SerializeField] private Transform hand;
    [SerializeField] private RectTransform summonCardDropZone;

    [Header("Summon settings")]
    [SerializeField] private int cardsToPlayPerTurn = 2;

    [Header("Timing")]
    [SerializeField, Range(0f, 2f)] private float delayAfterDraw = 0.15f;
    [SerializeField, Range(0f, 2f)] private float delayBeforePlay = 0.25f;

    [Header("AI Play Animation")]
    [SerializeField, Range(0.05f, 1f)] private float moveDuration = 0.25f;

    private GameObject cardPrefab;

    // храним карты, которые самон "взял"
    private readonly List<Card> drawnCards = new();

    public void Init(Sprite summonSprite, GameObject sharedCardPrefab)
    {
        cardPrefab = sharedCardPrefab;

        if (summonImage != null)
            summonImage.sprite = summonSprite;
    }

    /// <summary>
    /// Ход самона:
    /// 1) взять N карт
    /// 2) затем по очереди их разыграть
    /// </summary>
    public IEnumerator PlayOneCardRoutine()
    {
        if (cardPrefab == null || hand == null || summonCardDropZone == null)
        {
            Debug.LogWarning("SummonUnit: missing refs/cardPrefab");
            yield break;
        }

        drawnCards.Clear();

        // ---------- 1) ДОБОР КАРТ ----------
        for (int i = 0; i < cardsToPlayPerTurn; i++)
        {
            var card = DrawCardToHand();
            if (card != null)
                drawnCards.Add(card);

            if (delayAfterDraw > 0f)
                yield return new WaitForSecondsRealtime(delayAfterDraw);
        }

        // ---------- 2) РОЗЫГРЫШ КАРТ ----------
        foreach (var card in drawnCards)
        {
            if (card == null) continue;

            var cardRect = card.GetComponent<RectTransform>();
            if (cardRect == null) continue;

            if (delayBeforePlay > 0f)
                yield return new WaitForSecondsRealtime(delayBeforePlay);

            yield return MoveCardToDropZone(cardRect);

            card.Play();
            Destroy(card.gameObject);
        }

        drawnCards.Clear();
    }

    /// <summary>
    /// Создаёт карту и кладёт её в hand самона
    /// </summary>
    private Card DrawCardToHand()
    {
        var go = Instantiate(cardPrefab, hand);
        var card = go.GetComponent<Card>();
        var cardRect = go.GetComponent<RectTransform>();

        if (card == null || cardRect == null)
        {
            Debug.LogError("SummonUnit: cardPrefab must have Card + RectTransform");
            Destroy(go);
            return null;
        }

        cardRect.localScale = Vector3.one;


        // 🔥 ТЯНЕМ ТИП ИЗ ПУЛА
        CardType type = SummonManager.Instance != null
            ? SummonManager.Instance.GetRandomSummonCardType()
            : CardType.Punch;

        card.Init(type);

        return card;
    }


    private IEnumerator MoveCardToDropZone(RectTransform cardRect)
    {
        if (cardRect == null) yield break;

        // сохраняем визуальные параметры (важно для miniCard / CanvasScaler)
        Vector3 savedScale = cardRect.localScale;
        Vector2 savedSize = cardRect.sizeDelta;

        // поднимаем в общий Canvas, чтобы позиционирование было корректным
        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            cardRect.SetParent(canvas.transform, true);
            cardRect.localScale = savedScale;
            cardRect.sizeDelta = savedSize;
        }

        Vector3 start = cardRect.position;
        Vector3 end = summonCardDropZone.position;

        float dur = Mathf.Max(0.0001f, moveDuration);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / dur;
            cardRect.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        cardRect.position = end;

        // финальный фикс
        cardRect.localScale = savedScale;
        cardRect.sizeDelta = savedSize;
    }
}
