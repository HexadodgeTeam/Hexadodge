using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderBoardSwap : MonoBehaviour
{
    public List<Canvas> leaderBoard = new();

    public List<TextMeshProUGUI> pb=new();

    public List<Slider> timer = new();

    public float loopDuration;

    private bool swap = true;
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
            foreach (Slider e in timer)
            {
                e.value = i;
            }
            if (i > loopDuration)
            {
                swap = !swap;
                i = 0;
                if (swap)
                {
                    foreach (TextMeshProUGUI e in pb)
                    {
                        e.enabled = false;
                    }
                    
                    foreach (Canvas e in leaderBoard)
                    {
                        e.enabled  = true;
                    } 
                }
                else
                {
                    foreach (TextMeshProUGUI e in pb)
                    {
                        e.enabled = true;
                    }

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
