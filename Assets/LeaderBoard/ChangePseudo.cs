using TMPro;
using UnityEngine;

public class ChangePseudo : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _pseudo;
    [SerializeField] private TextMeshProUGUI _pseudoToChange;
    public GameObject butonPDP;
    
    private void OnEnable()
    {
        RefreshPlayerPseudo();
    }

    public void changePseudo()
    {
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
}
