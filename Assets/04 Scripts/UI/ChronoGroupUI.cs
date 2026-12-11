using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChronoGroupUI : MonoBehaviour
{
    [SerializeField] private ChronoUI chronoUIPrefab;
    [SerializeField] private float delayBetweenTimers = 1f;

    private readonly List<ChronoUI> _chronos = new();

    public void AddLevelTimer(float time, string title, bool newRecord)
    {
        ChronoUI chronoUI = Instantiate(chronoUIPrefab, transform);
        chronoUI.Init(time, newRecord, title);
        chronoUI.gameObject.SetActive(false);
        _chronos.Add(chronoUI);
    }

    public void Display()
    {
        StartCoroutine(DisplayCoroutine());
    }

    private IEnumerator DisplayCoroutine()
    {
        foreach (ChronoUI chrono in _chronos)
        {
            chrono.gameObject.SetActive(true);
            chrono.Appear();
            
            yield return new WaitForSecondsRealtime(delayBetweenTimers);
        }
    }
}
