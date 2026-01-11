using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    [Header("Refs")]
    [SerializeField] private Player player;
    [SerializeField] private Enemy enemy;

    [Header("State")]
    [SerializeField] private int turnNumber = 1;
    [SerializeField] private bool isPlayerTurn = true;

    public UnityEvent<int> onTurnStarted; // (turnNumber)
    public UnityEvent<int> onTurnEnded;   // (turnNumber)
    public UnityEvent<bool> onPlayerTurnChanged; // true = player turn

    public Player Player => player;
    public Enemy Enemy => enemy;
    public bool IsPlayerTurn => isPlayerTurn;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (player == null) player = FindObjectOfType<Player>();
        if (enemy == null) enemy = FindObjectOfType<Enemy>();
    }

    private void Start()
    {
        // старт игры: ход игрока
        SetPlayerTurn(true);
        onTurnStarted?.Invoke(turnNumber);
    }

    // UI-кнопка (конец хода игрока)
    public void EndTurn()
    {
        if (!isPlayerTurn) return;
        if (player == null || enemy == null) return;
        if (player.Hp <= 0 || enemy.Hp <= 0) return;

        StartCoroutine(EndPlayerTurnRoutine());
    }

    private IEnumerator EndPlayerTurnRoutine()
    {
        // конец хода игрока
        onTurnEnded?.Invoke(turnNumber);
        SetPlayerTurn(false);

        // 1) ход самонов
        if (SummonManager.Instance != null)
            yield return SummonManager.Instance.RunSummonsTurn();

        // 2) ход врага (через UI-projectile)
        yield return EnemyTurnRoutine();

        // если игрок умер — всё
        if (player.Hp <= 0) yield break;

        // старт следующего хода игрока
        turnNumber++;
        SetPlayerTurn(true);

        // мана полностью восстанавливается ТОЛЬКО в начале хода игрока
        player.RestoreManaFull();

        onTurnStarted?.Invoke(turnNumber);
    }

    private IEnumerator EnemyTurnRoutine()
    {
        bool impactDone = false;

        // враг стреляет; урон наносится при попадании
        enemy.FireAt(player.transform as RectTransform, () =>
        {
            player.TakeDamage(enemy.DamagePerTurn);
            impactDone = true;
        });

        // ждём попадания projectile
        while (!impactDone)
            yield return null;
    }

    private void SetPlayerTurn(bool value)
    {
        isPlayerTurn = value;
        onPlayerTurnChanged?.Invoke(isPlayerTurn);
    }
}
