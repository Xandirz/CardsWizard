using UnityEngine;

public class TwoHeartsCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/2heartsCard";

    public override Sprite GetSprite() => Resources.Load<Sprite>(SpritePath);

    public override void OnPlay()
    {
        if (SummonManager.Instance == null)
        {
            Debug.LogWarning("TwoHeartsCard: SummonManager.Instance is null");
            return;
        }

        // создаём самона и даём ему спрайт этой карты
        SummonManager.Instance.SpawnSummon(GetSprite());
    }
}