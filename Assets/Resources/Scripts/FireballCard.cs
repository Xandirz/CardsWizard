using UnityEngine;

public class FireballCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/fireballCard";

    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }

    public override void OnPlay()
    {
        Debug.Log("FireballCard: deal 3 AoE damage");
        // логика огненного шара
    }
}