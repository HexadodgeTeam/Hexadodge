using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderBoardSwap : MonoBehaviour
{
    public List<Canvas> leaderBoard = new();

    public TextMeshProUGUI pb;

    public Slider timer;

    public float loopDuration;

    private bool swap = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(LoopLeaderBoard());
    }

    private IEnumerator LoopLeaderBoard()
    {
        float i = 0;
        while (true)
        {
            i+=Time.deltaTime;
            timer.value = i;
            if (i > loopDuration)
            {
                swap = !swap;
                i = 0;
                if (swap)
                {
                    pb.enabled = false;
                    foreach (Canvas e in leaderBoard)
                    {
                        e.enabled  = true;
                    } 
                }
                else
                {
                    pb.enabled = true;
                    foreach (Canvas e in leaderBoard)
                    {
                        e.enabled = false;
                    } 
                }
            }
            yield return null;
        }
    }
}
