using UnityEngine;
using UnityEngine.UI;

public class SliderUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Image fillArea;
    [SerializeField] private bool smallValueTolerance;
    [SerializeField] private float enableTolerance = 0.01f;
    
    public void SetFraction(float fraction)
    {
        if (smallValueTolerance)
        {
            fraction = fraction == 0f ? -1f : fraction;
            fraction = fraction == 1f ? 2f : fraction;
            slider.value = fraction;
        }
        else
        {
            slider.normalizedValue = fraction;
        }
        
        fillArea.enabled = fraction >= enableTolerance;
    }

    public void SetColor(Color color)
    {
        fillArea.color = color;
    }
}