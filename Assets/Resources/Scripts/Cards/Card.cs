using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class Card : MonoBehaviour
{
    [Header("Runtime")]
    [SerializeField] private CardType type;
    [SerializeField] private bool useNativeSize = true;

    private Image image;
    private CardBehaviour behaviour;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    public void Init(CardType newType)
    {
        type = newType;

        // Удаляем старое поведение (если вдруг есть)
        if (behaviour != null)
        {
            Destroy(behaviour);
            behaviour = null;
        }

        // Добавляем нужный подкласс
        behaviour = newType switch
        {
            CardType.Punch    => gameObject.AddComponent<PunchCard>(),
            CardType.Fireball => gameObject.AddComponent<FireballCard>(),
            CardType.Dagger => gameObject.AddComponent<DaggerCard>(),
            CardType.Plains => gameObject.AddComponent<PlainsCard>(),
            CardType.Medical => gameObject.AddComponent<MedicalCard>(),
            CardType.TwoHearts => gameObject.AddComponent<TwoHeartsCard>(),
            CardType.Fool => gameObject.AddComponent<FoolCard>(),
            _ => null   
        };

        if (behaviour == null)
        {
            Debug.LogError($"Card: Unknown type {newType}");
            return;
        }

        behaviour.OnAttach(this);

        // Загружаем и применяем спрайт
        var sprite = behaviour.GetSprite();
        if (sprite == null)
        {
            Debug.LogWarning($"Card: sprite is null for {newType}");
        }
        image.sprite = sprite;

        if (useNativeSize)
        {
            image.SetNativeSize();

        }

    }
    public void DisableNativeSize()
    {
        useNativeSize = false;
    }

    /// <summary>Разыграть карту</summary>
    public void Play()
    {
        if (behaviour == null)
        {
            Debug.LogWarning("Card: behaviour is null. Call Init() first.");
            return;
        }

        behaviour.OnPlay();
    }

    public CardType Type => type;
    public Image Image => image;
}