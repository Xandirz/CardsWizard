using UnityEngine;

/// <summary>
/// Базовый класс поведения карты. Не висит на префабе, добавляется в рантайме.
/// </summary>
public abstract class CardBehaviour : MonoBehaviour
{
    protected Card card;

    /// <summary>Вызывается когда поведение прикрепили к Card.</summary>
    public virtual void OnAttach(Card owner)
    {
        card = owner;
    }

    /// <summary>Вернуть спрайт карты.</summary>
    public abstract Sprite GetSprite();

    /// <summary>Способность при разыгрывании.</summary>
    public abstract void OnPlay();
}