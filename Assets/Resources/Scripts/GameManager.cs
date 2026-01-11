using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Player player;
    [SerializeField] private Transform handContent;

    [Header("Cards")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private CardType[] possibleTypes;

    [Header("Draw settings")]
    [SerializeField] private int drawManaCost = 1;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            DrawCard();
        }
    }

    public void DrawCard(bool ignoreManaCost = false)
    {
        if (!ignoreManaCost)
        {
            if (!player.SpendMana(drawManaCost))
                return;
        }

        SpawnCard();
    }

    private void SpawnCard()
    {
        var go = Instantiate(cardPrefab, handContent);
        var card = go.GetComponent<Card>();

        var randomType = possibleTypes[Random.Range(0, possibleTypes.Length)];
        card.Init(randomType);
    }

    public void DrawCard()
    {
        if (player == null || cardPrefab == null || handContent == null)
            return;

        // 1️⃣ проверяем ход игрока
        if (TurnManager.Instance != null && !TurnManager.Instance.IsPlayerTurn)
            return;

        // 2️⃣ проверяем и тратим ману
        if (!player.SpendMana(drawManaCost))
            return;

        // 3️⃣ создаём карту
        SpawnCard();
    }
}