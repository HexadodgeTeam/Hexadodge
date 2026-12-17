using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameSettingsPanel : UIPanel
{
    [SerializeField] private TMP_Text sensitivityText;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private List<Slider> settings = new();

    private void Awake()
    {
        if (sensitivitySlider)
            sensitivitySlider.value = PlayerPrefs.HasKey("Sensitivity") ? PlayerPrefs.GetFloat("Sensitivity") : 1.5f;
    }

    public void UpdateSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
        if (sensitivityText) sensitivityText.text = "Sensitivity: " + value.ToString("0.00");
        PlayerInputHandler.PlayerSensitivity = value;
    }

    public void ChangeSettings(int i)
    {
        float t = 0;
        float u = 0;
        if (settings[i].value <= 0.5)
        {
            while (t < 0.3f)
            {
                u = t / 0.3f;
                settings[i].value = Mathf.Lerp(0, 1, u);
                t+=Time.unscaledDeltaTime;
            } 
            SoundManager.Instance.Mute(false);
        }
        else
        {
            while (t < 0.3f)
            {
                u = t / 0.3f;
                settings[i].value = Mathf.Lerp(1, 0, u);
                t+=Time.unscaledDeltaTime;
            } 
            SoundManager.Instance.Mute(true);
        }
        
    }
}