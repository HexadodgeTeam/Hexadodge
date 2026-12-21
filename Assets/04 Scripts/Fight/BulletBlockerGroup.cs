using System;
using System.Collections;
using UnityEngine;

public class BulletBlockerGroup : MonoBehaviour
{
    private static readonly int Close = Animator.StringToHash("Close");
    
    [SerializeField] private float lifetime = 8f;
    [SerializeField] private float closeTime = 1f;
    [SerializeField] private Animator animator;

    private void OnEnable()
    {
        StartCoroutine(Lifetime());
    }

    private IEnumerator Lifetime()
    {
        float t = 0;

        while (t < lifetime)
        {
            t += Game.DeltaTime;
            yield return null;
        }
        
        animator.SetTrigger(Close);

        t = 0;

        while (t < closeTime)
        {
            t += Time.deltaTime;
            yield return null;
        }
    }
}
