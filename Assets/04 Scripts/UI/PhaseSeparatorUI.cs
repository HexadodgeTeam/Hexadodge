using System.Collections.Generic;
using UnityEngine;

public class PhaseSeparatorUI : MonoBehaviour
{
    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    [SerializeField] private float y;
    [SerializeField] private RectTransform phaseSeparatorPrefab;

    private readonly List<RectTransform> _phaseSeparators = new();
    
    public void SetSeparators(FightLevel[] levels)
    {
        foreach (Transform child in transform)
        {
            if (child.name != "Mask")
                Destroy(child.gameObject);
        }
        _phaseSeparators.Clear();
        
        for (var i = 0; i < levels.Length; i++)
        {
            if (levels[i].enemyHealthFraction == 1f) continue;

            RectTransform phaseSeparator = Instantiate(phaseSeparatorPrefab, transform);
            phaseSeparator.anchoredPosition =
                new Vector2(Mathf.Lerp(minX, maxX, levels[i].enemyHealthFraction), y);
            _phaseSeparators.Add(phaseSeparator);
        }
    }
}
