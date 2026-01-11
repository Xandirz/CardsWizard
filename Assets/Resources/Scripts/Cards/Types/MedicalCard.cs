using UnityEngine;

public class MedicalCard : CardBehaviour
{
    
    private const string SpritePath = "Sprites/Cards/medicalCard";
    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }
    public override void OnPlay()
    {
        var player = TurnManager.Instance?.Player;
        if (player == null) return;

        player.Heal(1);
    }
}