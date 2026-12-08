using UnityEngine;
using UnityEngine.UI;

public class SkillIcon : MonoBehaviour
{
    private static readonly int Unlocked = Animator.StringToHash("Unlocked");
    private static readonly int Used = Animator.StringToHash("Used");

    [SerializeField] private Image image;
    [SerializeField] private Image fillImage;
    [SerializeField] private Animator animator;

    private float _currentProgress = 0f;
    
    public void Init(SkillDataInstance skill)
    {
        image.sprite = skill.Data.Icon;
        fillImage.sprite = skill.Data.Icon;
    }

    public void SetProgress01(float progress01)
    {
        fillImage.fillAmount = progress01;

        if (_currentProgress < 1f && progress01 >= 1f)
        {
            animator.SetTrigger(Unlocked);
        }
        
        _currentProgress = progress01;
    }

    public void OnUse()
    {
        _currentProgress = 0f;
        fillImage.fillAmount = 0f;
        animator.SetTrigger(Used);
    }
}
