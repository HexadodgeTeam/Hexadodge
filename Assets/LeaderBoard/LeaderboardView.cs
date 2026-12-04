using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardView : MonoBehaviour
{
    [Serializable]
    public class ItemRow
    {
        public Image[] slots;
    }

    public List<RectTransform> ScorePlayer = new();
    public bool isAnimatedLeaderBoard;

    [Header("Données")]
    public string levelId = "1-1";
    public LevelLeaderboard leaderboard;

    [Header("Lignes")]
    public Image[] avatarImages;
    public TMP_Text[] pseudoTexts;
    public TMP_Text[] Rank;
    public TMP_Text[] scoreTexts;
    public ItemRow[] itemRows;

    [Header("Sprites des items (index = id de l'item)")]
    public Sprite[] itemSprites;

    public int pages=0;

    void OnEnable() => Refresh();

    public async void Refresh()
    {
        if (leaderboard == null) return;

        await PlayerIdentity.Init();
        if (isAnimatedLeaderBoard) pages = PlayerIdentity.Instance.Precedentrank[0]-10;
        int perPage = pseudoTexts.Length;
        var rows = await leaderboard.FetchTop(levelId, pages + perPage);
        if (this == null) return;

        for (int i = 0; i < perPage; i++)
        {
            if (i + pages < rows.Count) Fill(i, rows[i + pages]);
            else Clear(i);
        }

        if (isAnimatedLeaderBoard) StartCoroutine(AnimationLB());
    }

    private IEnumerator AnimationLB()
    {
        int precedentRank = PlayerIdentity.Instance.Precedentrank[0];
        int actualRank = PlayerIdentity.Instance.rank[0];
        int rankDiff = precedentRank-actualRank;
        print ("PrecedentRank: " + precedentRank + ", ActualRank: " + actualRank+"RankDiff: "+rankDiff);
        if (rankDiff > ScorePlayer.Count) yield return null;
        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime;

            float t = timer / 1f;
            t = Mathf.SmoothStep(0f, 1f, t);

            ScorePlayer[1].anchoredPosition =Vector2.Lerp(ScorePlayer[1].anchoredPosition, ScorePlayer[rankDiff+1].anchoredPosition, t);
        }

        for (int i = 2; i < rankDiff+1; i++)
        {
            while (timer < 1f)
            {
                timer += Time.deltaTime;

                float t = timer / 1f;
                t = Mathf.SmoothStep(0f, 1f, t);

                ScorePlayer[i].anchoredPosition =Vector2.Lerp(ScorePlayer[i].anchoredPosition, new Vector2(ScorePlayer[i].anchoredPosition.x,ScorePlayer[i].anchoredPosition.y-80f), t);
               
            }
        }
        
        yield return null;
    }

    public void ChangeLeaderBoard(string level)
    {
        levelId =  level;
        Refresh();
    }

    public void NextPages(bool i)
    {
        if (i)
        {
            pages += 15;
            Refresh();
        }
        else
        {
            if (pages - 15 < 0) return;
            pages -= 15;
            Refresh();
        }
    }
    
    private void Fill(int i, LeaderboardRow row)
    {
        if (i >= Rank.Length) return;
        
        int.TryParse(row.attempts, out int attempts);
        int.TryParse(row.successes, out int successes);
        int fails = Mathf.Max(0, attempts - successes);
        
        var avatar = PlayerIDPicture.GetAvatarSprite(row.avatarId);
        if (avatarImages.Length>0 )
        {
            avatarImages[i].sprite = avatar;
            avatarImages[i].enabled = avatar != null;
        }
       

        if (Rank[i]!=null)Rank[i].text = (i + pages + 1).ToString();
        pseudoTexts[i].text = row.pseudo;
        scoreTexts[i].text  = row.TimeText;
        
        if(itemRows.Length>0)
        {
            var slots = itemRows[i].slots;
            for (int s = 0; s < slots.Length; s++)
            {
                Sprite sprite = null;
                if (s < row.items.Length
                    && int.TryParse(row.items[s], out int itemId)
                    && itemId >= 0 && itemId < itemSprites.Length)
                {
                    sprite = itemSprites[itemId];
                }

                slots[s].sprite = sprite;
                slots[s].enabled = sprite != null;
            }
        }
        
    }

    void Clear(int i)
    {
        avatarImages[i].enabled = false;
        pseudoTexts[i].text = "";
        scoreTexts[i].text = "";
        foreach (var img in itemRows[i].slots) img.enabled = false;
    }
}