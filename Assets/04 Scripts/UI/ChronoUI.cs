using System.Collections;
using TMPro;
using UnityEngine;

public class ChronoUI : MonoBehaviour
{
    private static readonly int Appear1 = Animator.StringToHash("Appear");
    private static readonly int TimerRollEnd = Animator.StringToHash("TimerRollEnd");
    private static readonly int NewRecord = Animator.StringToHash("NewRecord");

    [Header("Parameters")]
    [SerializeField] private float timerRollTime = 1f;
    
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private TMP_Text timerDisplay;
    [SerializeField] private TMP_Text levelNameDisplay;

    private float _time;
    private bool _newRecord;

    public void Init(float time, bool newRecord, string levelName)
    {
        _time = time;
        _newRecord = newRecord;
        levelNameDisplay.text = levelName;
    }
    
    public void Appear()
    {
        animator.SetTrigger(Appear1);

        StartCoroutine(TimerRoll());
    }

    private IEnumerator TimerRoll()
    {
        float t = 0f;

        while (t < timerRollTime)
        {
            t += Time.unscaledDeltaTime;

            float timerRoll = Mathf.Lerp(0f, _time, Mathf.InverseLerp(0f, timerRollTime, t));
            timerDisplay.text = timerRoll.FormatToTimer();

            yield return null;
        }
        
        timerDisplay.text = _time.FormatToTimer();
        animator.SetTrigger(TimerRollEnd);
        if (_newRecord) animator.SetTrigger(NewRecord);
    }
}
