using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int maxHp = 200;
    [SerializeField] private int damagePerTurn = 2;

    [Header("UI")]
    [SerializeField] private TMP_Text hpText;

    [Header("Attack VFX (UI)")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private RectTransform projectileSpawnPoint;


    [Header("Runtime")]
    [SerializeField] private int hp;

    public UnityEvent<int, int> onHpChanged;
    public UnityEvent onDied;
    [Header("VFX")]
    [SerializeField] private UIShake enemyShake;

    private void Awake()
    {
        hp = maxHp;
        UpdateHpUI();
        onHpChanged?.Invoke(hp, maxHp);
    }

    public int DamagePerTurn => damagePerTurn;
    public int Hp => hp;
    public int MaxHp => maxHp;

    public void TakeDamage(int amount)
    {
        if (hp <= 0) return;

        hp -= Mathf.Max(0, amount);
        if (hp < 0) hp = 0;

        UpdateHpUI();
        onHpChanged?.Invoke(hp, maxHp);

        // NEW: shake enemy image
        if (enemyShake != null)
            enemyShake.Shake();

        if (hp == 0)
            onDied?.Invoke();
    }


    private void UpdateHpUI()
    {
        if (hpText != null)
            hpText.text = $"HP: {hp} / {maxHp}";
    }

    // NEW: запускает projectile и вызывает onImpact когда долетит
    public void FireAt(RectTransform target, System.Action onImpact)
    {
        if (projectilePrefab == null || target == null)
        {
            onImpact?.Invoke();
            return;
        }

        RectTransform canvasRoot = projectileSpawnPoint.root as RectTransform;

        Vector2 spawnPos = projectileSpawnPoint != null
            ? projectileSpawnPoint.anchoredPosition
            : (transform as RectTransform).anchoredPosition;

        var proj = Instantiate(projectilePrefab, canvasRoot);
        var projRect = proj.transform as RectTransform;

        projRect.anchoredPosition = spawnPos;
        projRect.localScale = Vector3.one;

        proj.Init(target, onImpact);
    }

}