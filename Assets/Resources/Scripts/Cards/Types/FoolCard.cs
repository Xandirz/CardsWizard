using UnityEngine;
using UnityEngine.UI;

public class FoolCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/foolCard";

    private static readonly Vector2 TarotSize = new Vector2(70f, 120f);

    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }

    public override void OnAttach(Card card)
    {
        base.OnAttach(card);

        card.DisableNativeSize();
        ApplyTarotSize(card);
    }


    public override void OnPlay()
    {
        // DrawCard БЕЗ расхода маны
        var gm = Object.FindObjectOfType<GameManager>();
        if (gm != null)
        {
            gm.DrawCard(ignoreManaCost: true);
        }
    }

    private void ApplyTarotSize(Card card)
    {
        var rt = card.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.sizeDelta = TarotSize;
        }

        // Для LayoutGroup (ОЧЕНЬ важно)
        var le = card.GetComponent<LayoutElement>();
        if (le == null)
            le = card.gameObject.AddComponent<LayoutElement>();

        le.preferredWidth = TarotSize.x;
        le.preferredHeight = TarotSize.y;
        le.flexibleWidth = 0;
        le.flexibleHeight = 0;
    }
}