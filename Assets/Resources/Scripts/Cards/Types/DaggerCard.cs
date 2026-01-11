using UnityEngine;

public class DaggerCard : CardBehaviour
{
    private const string SpritePath = "Sprites/Cards/daggerCard";
    private int damage = 2;

    public override Sprite GetSprite()
    {
        return Resources.Load<Sprite>(SpritePath);
    }

    public override void OnPlay()
    {
        Debug.Log("DaggerCard: deal 2 damage");

        var tm = TurnManager.Instance;
        var enemy = tm != null ? tm.Enemy : FindObjectOfType<Enemy>();
        if (enemy != null)
            enemy.TakeDamage(damage);
    }

}