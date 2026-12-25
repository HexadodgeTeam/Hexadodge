using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SmallHealthUI : MonoBehaviour
{
    private static readonly int Appear = Animator.StringToHash("Appear");
    private static readonly int LoseHealth = Animator.StringToHash("LoseHealth");
    private static readonly int GainHealth = Animator.StringToHash("GainHealth");

    [SerializeField] private float appearTime = 1.5f;
    [SerializeField] private Animator animator;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image heartImage;

    private int _currentHealth;

    public void SetColor(Color color)
    {
        heartImage.color = color;
    }
    
    public void RefreshHealth()
    {
        healthText.text = _currentHealth.ToString();
    }

    public void OnHealthChange(int oldHealth, int newHealth, bool isLoose)
    {
        _currentHealth = oldHealth;
        RefreshHealth();
        gameObject.SetActive(true);
        _currentHealth = newHealth;
        animator.SetTrigger(Appear);
        if (oldHealth != newHealth) animator.SetTrigger(isLoose ? LoseHealth : GainHealth);
        StartCoroutine(Disappear());
    }

    private IEnumerator Disappear()
    {
        yield return new WaitForSeconds(appearTime);
        
        gameObject.SetActive(false);
    }
}
