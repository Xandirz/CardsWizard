using UnityEngine;

public class PunchCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/punchCard";
    private int damage = 1;

    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }

    public override void OnPlay()
    {
        Debug.Log("PunchCard: deal 1 damage");

        var tm = TurnManager.Instance;
        var enemy = tm != null ? tm.Enemy : FindObjectOfType<Enemy>();
        if (enemy != null)
            enemy.TakeDamage(damage);
    }

}