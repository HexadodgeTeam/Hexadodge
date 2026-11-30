using UnityEngine;
using UnityEngine.UI;

public class PlayerMatColorReplacer : MonoBehaviour
{
    [SerializeField] private Material mat;
    
    [Header("Shadow")]
    [SerializeField] private float shadowHueShift;
    [SerializeField] private float shadowSaturationShift;
    [SerializeField] private float shadowValueShift;
    
    [Header("Colored Line")]
    [SerializeField] private float coloredLineHueShift;
    [SerializeField] private float coloredLineSaturationShift;
    [SerializeField] private float coloredLineValueShift;

    public void ChangeColor(Color color)
    {
        mat.SetColor("_Hat_Color", color);
        Color.RGBToHSV(color, out float h, out float s, out float v);
        h = (h + shadowHueShift) % 1;
        s = (s + shadowSaturationShift) % 1;
        v = (v + shadowValueShift) % 1;
        Color shadowColor = Color.HSVToRGB(h, s, v);
        mat.SetColor("_Hat_Color_Shadow", shadowColor);
        Color.RGBToHSV(color, out h, out s, out v);
        h = (h + coloredLineHueShift) % 1;
        s = (s + coloredLineSaturationShift) % 1;
        v = (v + coloredLineValueShift) % 1;
        Color lineColor = Color.HSVToRGB(h, s, v);
        mat.SetColor("_Colored_Line_Color", lineColor);
    }
}
