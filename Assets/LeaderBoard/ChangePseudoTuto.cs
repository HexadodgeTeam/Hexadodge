using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ChangePseudoTuto : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _pseudo;
    public GameObject NameAfterTuto;
    public LevelSelection LevelSelection;
  
    

    public void changePseudo()
    {
        if (_pseudo.text.Length <= 3) return;
        _ = PlayerIdentity.SetPseudo(_pseudo.text);
        LevelSelection.SetCanInteract();
        NameAfterTuto.SetActive(false);
        
    }


}
