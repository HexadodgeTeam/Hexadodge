using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangePseudo : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _pseudo;
    [SerializeField] private TextMeshProUGUI _pseudoToChange;
    public GameObject butonPDP;
    public Slider sensitivitySlider;
    public GameSettingsPanel gameSettingsPanel;
    
    private void OnEnable()
    {
        RefreshPlayerPseudo();
    }

    public void changePseudo()
    {
        if (_pseudo.text.Length <= 3) return;
        _ = PlayerIdentity.SetPseudo(_pseudo.text);
        RefreshPlayerPseudo();
    }

    private void RefreshPlayerPseudo()
    {
        string pseudo = PlayerIdentity.GetPseudo();
        Debug.Log(pseudo);
        _pseudoToChange.text = pseudo;
    }

    public void activePDPChoice()
    {
        butonPDP.SetActive(!butonPDP.activeSelf);
    }

    public void UpdateSensitivity()
    {
        gameSettingsPanel.UpdateSensitivity(sensitivitySlider.value);
    }
}
