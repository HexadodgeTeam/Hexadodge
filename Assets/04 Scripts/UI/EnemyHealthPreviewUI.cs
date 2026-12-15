using System.Collections;
using UnityEngine;

public class EnemyHealthPreviewUI : MonoBehaviour
{
    [SerializeField] private float padding = 10f;
    [SerializeField] private RectTransform parent;
    [SerializeField] private RectTransform preview;
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private AnimationCurve animationCurve;

    private Coroutine _coroutine;
    
    public void RefreshPreview(float currentHealthFraction, float attackHealthFraction)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        
        float left = Value01ToLeft(attackHealthFraction);
        float right = Value01ToRight(currentHealthFraction);

        _coroutine = StartCoroutine(ToFillTargetCoroutine(left));
        preview.offsetMax = new Vector2(-right, preview.offsetMax.y);
    }

    public void RefreshPreview(float currentHealthFraction)
    {
        float left = Value01ToLeft(currentHealthFraction);
        float right = Value01ToRight(currentHealthFraction);

        preview.offsetMin = new Vector2(left, preview.offsetMin.y);
        preview.offsetMax = new Vector2(-right, preview.offsetMax.y);
    }
    
    private IEnumerator ToFillTargetCoroutine(float target)
    {
        float t = 0f;
        float startOffset = preview.offsetMin.x;
        
        while (t < animationDuration)
        {
            t += Time.deltaTime;
            
            preview.offsetMin = new Vector2(Mathf.Lerp(startOffset, target, animationCurve.Evaluate( Mathf.InverseLerp(0f, animationDuration, t))),
                preview.offsetMin.y);
            
            yield return null;
        }

        preview.offsetMin = new Vector2(target, preview.offsetMin.y);
    }

    private float Value01ToLeft(float value01)
    {
        float width = parent.sizeDelta.x;
        
        if (value01 == 0f) return 0f;
        if (value01 == 1f) return width;
        return Mathf.Lerp(padding, width - padding, value01);
    }

    private float Value01ToRight(float value01)
    {
        float width = parent.sizeDelta.x;

        if (value01 == 0f) return width;
        if (value01 == 1f) return 0f;
        return Mathf.Lerp(padding, width - padding, 1f - value01);
    }
}
