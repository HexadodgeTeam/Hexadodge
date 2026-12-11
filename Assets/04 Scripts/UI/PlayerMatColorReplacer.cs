using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMatColorReplacer : MonoBehaviour
{
    private static readonly int HatColor = Shader.PropertyToID("_Hat_Color");
    private static readonly int HatColorShadow = Shader.PropertyToID("_Hat_Color_Shadow");
    private static readonly int ColoredLineColor = Shader.PropertyToID("_Colored_Line_Color");
    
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
        mat.SetColor(HatColor, color);
        Color.RGBToHSV(color, out float h, out float s, out float v);
        h = (h + shadowHueShift) % 1;
        s = (s + shadowSaturationShift) % 1;
        v = (v + shadowValueShift) % 1;
        Color shadowColor = Color.HSVToRGB(h, s, v);
        mat.SetColor(HatColorShadow, shadowColor);
        Color.RGBToHSV(color, out h, out s, out v);
        h = (h + coloredLineHueShift) % 1;
        s = (s + coloredLineSaturationShift) % 1;
        v = (v + coloredLineValueShift) % 1;
        Color lineColor = Color.HSVToRGB(h, s, v);
        mat.SetColor(ColoredLineColor, lineColor);
    }

    private void OnApplicationQuit()
    {
#if UNITY_EDITOR
        ChangeColor(Color.white);
#endif
    }
}
