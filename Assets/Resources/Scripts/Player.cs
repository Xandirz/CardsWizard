using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class Player : MonoBehaviour
{
    [Header("HP")]
     private int maxHp = 20;
    [SerializeField] private TMP_Text hpText;
    private int hp;

    [Header("Mana")]
  private int maxMana = 25;
    [SerializeField] private TMP_Text manaText;
     private int mana;

    public UnityEvent<int, int> onHpChanged;    // (hp, maxHp)
    public UnityEvent<int, int> onManaChanged;  // (mana, maxMana)
    public UnityEvent onDied;

    private void Awake()
    {
        hp = maxHp;
        mana = maxMana;

        UpdateHpUI();
        UpdateManaUI();

        onHpChanged?.Invoke(hp, maxHp);
        onManaChanged?.Invoke(mana, maxMana);
    }

    public int Hp => hp;
    public int MaxHp => maxHp;

    public int Mana => mana;
    public int MaxMana => maxMana;

    public bool CanSpendMana(int amount) => mana >= amount;

    public bool SpendMana(int amount)
    {
        amount = Mathf.Max(0, amount);
        if (amount == 0) return true;
        if (mana < amount) return false;

        mana -= amount;
        UpdateManaUI();
        onManaChanged?.Invoke(mana, maxMana);
        return true;
    }

    public void RestoreManaFull()
    {
        mana = maxMana;
        UpdateManaUI();
        onManaChanged?.Invoke(mana, maxMana);
    }

    public void TakeDamage(int amount)
    {
        if (hp <= 0) return;

        hp -= Mathf.Max(0, amount);
        if (hp < 0) hp = 0;

        UpdateHpUI();
        onHpChanged?.Invoke(hp, maxHp);

        if (hp == 0)
            onDied?.Invoke();
    }

    private void UpdateHpUI()
    {
        if (hpText != null)
            hpText.text = $"HP: {hp} / {maxHp}";
    }
    public void AddMana(int amount)
    {
        if (amount <= 0) return;

        mana += amount; // ❗ может превышать maxMana
        UpdateManaUI();
        onManaChanged?.Invoke(mana, maxMana);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || hp <= 0) return;

        hp += amount;
        if (hp > maxHp)
            hp = maxHp;

        UpdateHpUI();
        onHpChanged?.Invoke(hp, maxHp);
    }

    private void UpdateManaUI()
    {
        if (manaText != null)
            manaText.text = $"Mana: {mana} / {maxMana}";
    }
}