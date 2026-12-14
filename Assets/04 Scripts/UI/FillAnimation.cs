using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FillAnimation : MonoBehaviour
{
    [SerializeField] private Image fillAnimation;
    [SerializeField] private Image fillTarget;
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private AnimationCurve animationCurve;
    
    private Coroutine _coroutine;

    public void ResetFillTarget()
    {
        fillTarget.fillAmount = 1f;
    }
    
    public void ToFillTarget()
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        
        _coroutine = StartCoroutine(ToFillTargetCoroutine());
    }

    private IEnumerator ToFillTargetCoroutine()
    {
        float t = 0f;
        float startFillAmount = fillAnimation.fillAmount;
        
        while (t < animationDuration)
        {
            t += Time.deltaTime;
            
            fillAnimation.fillAmount = Mathf.Lerp(startFillAmount, fillTarget.fillAmount, animationCurve.Evaluate( Mathf.InverseLerp(0f, animationDuration, t)));
            
            yield return null;
        }

        fillAnimation.fillAmount = fillTarget.fillAmount;
    }
}
