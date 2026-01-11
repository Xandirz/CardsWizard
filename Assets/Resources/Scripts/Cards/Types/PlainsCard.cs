using UnityEngine;

public class PlainsCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/plainsCard";
    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }
    public override void OnPlay()
    {
        var player = TurnManager.Instance?.Player;
        if (player == null) return;

        player.AddMana(1);
    }
}