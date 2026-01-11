using System;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 1200f;      // px/sec
    [SerializeField] private float hitDistance = 20f;  // px

    private RectTransform rect;
    private RectTransform target;
    private Action onHit;

    private void Awake()
    {
        rect = transform as RectTransform;
    }

    public void Init(RectTransform target, Action onHit)
    {
        this.target = target;
        this.onHit = onHit;
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 to = target.anchoredPosition;
        rect.anchoredPosition =
            Vector2.MoveTowards(rect.anchoredPosition, to, speed * Time.unscaledDeltaTime);

        if (Vector2.Distance(rect.anchoredPosition, to) <= hitDistance)
        {
            onHit?.Invoke();
            Destroy(gameObject);
        }
    }
}