using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(HorizontalLayoutGroup))]
public class AutoOverlapHorizontalSpacing : MonoBehaviour
{
    [Header("Card size")]
    [SerializeField] private float cardWidth = 64f;

    [Header("Spacing")]
    [SerializeField] private float normalSpacing = 10f;   // когда всё влезает
    [SerializeField] private float minVisible = 14f;      // сколько минимум следующей карты видно при overlap (px)

    [Header("Padding")]
    [SerializeField] private bool useLayoutPadding = true;

    private RectTransform rt;
    private HorizontalLayoutGroup layout;

    private void Awake()
    {
        rt = (RectTransform)transform;
        layout = GetComponent<HorizontalLayoutGroup>();
    }

    private void OnEnable()
    {
        Recalc();
    }

    private void OnTransformChildrenChanged()
    {
        Recalc();
    }

    private void OnRectTransformDimensionsChange()
    {
        Recalc();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!isActiveAndEnabled) return;
        if (rt == null) rt = (RectTransform)transform;
        if (layout == null) layout = GetComponent<HorizontalLayoutGroup>();
        Recalc();
    }
#endif

    public void Recalc()
    {
        if (layout == null || rt == null) return;

        int count = rt.childCount;
        if (count <= 1)
        {
            SetSpacing(normalSpacing);
            return;
        }

        float availableW = rt.rect.width;

        if (useLayoutPadding)
            availableW -= (layout.padding.left + layout.padding.right);

        if (availableW <= 0f)
        {
            SetSpacing(normalSpacing);
            return;
        }

        // Сколько ширины нужно, если без overlap
        float totalNormal = count * cardWidth + (count - 1) * normalSpacing;

        if (totalNormal <= availableW)
        {
            // Всё влезает — обычный spacing
            SetSpacing(normalSpacing);
            return;
        }

        // Не влезает — подбираем spacing, чтобы влезло:
        // total = count*cardWidth + (count-1)*spacing == availableW
        float neededSpacing = (availableW - count * cardWidth) / (count - 1);

        // Не даём схлопнуться полностью:
        // шаг между картами = cardWidth + spacing >= minVisible
        float minSpacingToKeepVisible = minVisible - cardWidth;

        float finalSpacing = Mathf.Max(neededSpacing, minSpacingToKeepVisible);
        SetSpacing(finalSpacing);
    }

    private void SetSpacing(float value)
    {
        // LayoutGroup.spacing — float, можно ставить отрицательные значения
        if (Mathf.Approximately(layout.spacing, value)) return;
        layout.spacing = value;

        // форсим пересчёт
        LayoutRebuilder.MarkLayoutForRebuild(rt);
    }
}
