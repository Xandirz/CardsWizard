using UnityEngine;

public class PunchCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/punchCard";

    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }

    public override void OnPlay()
    {
        Debug.Log("PunchCard: deal 1 damage");
        // логика удара
    }
}