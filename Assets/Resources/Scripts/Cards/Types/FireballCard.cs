using UnityEngine;

public class FireballCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/fireballCard";
    private int damage = 3;

    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }

    public override void OnPlay()
    {
        Debug.Log("FireballCard: deal 3 damage");

        var tm = TurnManager.Instance;
        var enemy = tm != null ? tm.Enemy : FindObjectOfType<Enemy>();
        if (enemy != null)
            enemy.TakeDamage(damage);
    }

}