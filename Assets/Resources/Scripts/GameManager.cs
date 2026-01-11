using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private CardType[] possibleTypes;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
            SpawnRandomCard();
    }

    private void SpawnRandomCard()
    {
        var go = Instantiate(cardPrefab, content);
        var card = go.GetComponent<Card>();

        if (card == null)
        {
            Debug.LogError("Card prefab must have Card component");
            return;
        }

        var randomType = possibleTypes[Random.Range(0, possibleTypes.Length)];
        card.Init(randomType);
    }
}