using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonManager : MonoBehaviour
{
    public static SummonManager Instance { get; private set; }

    [Header("Setup")]
    [SerializeField] private Transform summonContent; // куда спавним самонов
    [SerializeField] private GameObject summonPrefab; // префаб самона (SummonCard)
    [SerializeField] private GameObject cardPrefab;   // префаб карты (miniCard)

    [Header("Summon draw pool")]
    [SerializeField] private CardType[] summonDrawTypes;

    private readonly List<SummonUnit> summons = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SpawnSummon(Sprite summonSprite)
    {
        if (summonPrefab == null || summonContent == null)
        {
            Debug.LogError("SummonManager: summonPrefab/summonContent is not set");
            return;
        }

        var go = Instantiate(summonPrefab, summonContent);
        var unit = go.GetComponent<SummonUnit>();
        if (unit == null)
        {
            Debug.LogError("SummonManager: summonPrefab must have SummonUnit component");
            Destroy(go);
            return;
        }

        unit.Init(summonSprite, cardPrefab);
        summons.Add(unit);
    }

    /// <summary>
    /// Возвращает случайный CardType для самона
    /// </summary>
    public CardType GetRandomSummonCardType()
    {
        if (summonDrawTypes == null || summonDrawTypes.Length == 0)
        {
            Debug.LogWarning("SummonManager: summonDrawTypes is empty, fallback to Punch");
            return CardType.Punch;
        }

        return summonDrawTypes[Random.Range(0, summonDrawTypes.Length)];
    }

    public IEnumerator RunSummonsTurn()
    {
        // самоны по очереди
        for (int i = 0; i < summons.Count; i++)
        {
            var s = summons[i];
            if (s == null) continue;

            yield return s.PlayOneCardRoutine();
        }
    }
}
