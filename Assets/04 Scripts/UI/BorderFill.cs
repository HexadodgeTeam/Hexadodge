using System;
using UnityEngine;

public class BorderFill : MonoBehaviour
{
    [SerializeField] private RectTransform[] thresholdIndicators;
    
    private RectTransform[] _thresholdIndicators;

    private void Awake()
    {
        _thresholdIndicators = thresholdIndicators;
    }

    public void SetThresholdIndicators(float[] fractions, float[] offsets)
    {
        for (var i = 0; i < Math.Min(fractions.Length, _thresholdIndicators.Length); i++)
        {
            RectTransform ti = _thresholdIndicators[i];
            ti.anchorMin = new Vector2(ti.anchorMin.x, fractions[i] + offsets[i]);
            ti.anchorMax = new Vector2(ti.anchorMax.x, fractions[i] + offsets[i]);
            ti.anchoredPosition = new Vector2(ti.anchoredPosition.x, 0f);
        }
    }
}
