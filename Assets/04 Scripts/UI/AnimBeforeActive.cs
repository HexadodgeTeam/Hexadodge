using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnimBeforeActive : MonoBehaviour
{
    [SerializeField] private GameObject animGameObject;
    [SerializeField] private Animator animToWaitFor;
    [SerializeField] private float dureeAnimation;
    [SerializeField] private GameObject uiToActive;
    [SerializeField] private GameObject uiInventaire;
    [SerializeField] private LevelSelection levelSelection;
    [SerializeField] private Button inventoryButton;
    [SerializeField] private Color32 inventoryButtonColorLock;
    [SerializeField] private Color32 inventoryButtonColorUnlock;
    private static List<SkillData> ObtainedSkills;
    private static List<SkillData> EquippedSkills;
    public void StartWaitForAnim(bool forOpen)
    {
        StartCoroutine(WaitForAnim(forOpen));
    }

    public void OnEnable()
    {
        if (uiToActive != uiInventaire) return;
        PlayerState state = PlayerState.Instance;

        EquippedSkills = new List<SkillData>(state.EquippedSkills);
        EquippedSkills.RemoveAll(s => s == null);
        ObtainedSkills = state.ObtainedSkills.FindAll(s => s != null && !EquippedSkills.Contains(s));
        if (ObtainedSkills.Count == 0)
        {
            inventoryButton.gameObject.GetComponent<Image>().color = inventoryButtonColorLock;
            inventoryButton.enabled = false;
        }
        else
        {
            inventoryButton.gameObject.GetComponent<Image>().color = inventoryButtonColorUnlock;
            inventoryButton.enabled = true;
        }
    }

    public IEnumerator WaitForAnim(bool forOpen)
    {
        
        if (!forOpen)
        {
            
            uiToActive.SetActive(false);
            animGameObject.SetActive(true);
            animToWaitFor.SetTrigger("Close");
            yield return new WaitForSeconds(dureeAnimation);
            animGameObject.SetActive(false);
            levelSelection.isOpen=false;
        }
        else
        {
            levelSelection.isOpen=true;
            animGameObject.SetActive(true);
            animToWaitFor.SetTrigger("Open");
            yield return new WaitForSeconds(dureeAnimation);
            animGameObject.SetActive(false);
            uiToActive.SetActive(true);  
        }
    }
}
