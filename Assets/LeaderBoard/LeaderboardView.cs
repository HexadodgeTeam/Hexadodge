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

    private bool isLoading;
    private bool hasNextPage;
    private int requestId;

    private const int MaxFetch = 200;

    public async void Refresh()
    {
        if (leaderboard == null) return;

        int myRequest = ++requestId;
        isLoading = true;

        try
        {
            await PlayerIdentity.Init();
            if (this == null || myRequest != requestId) return;

            int perPage = pseudoTexts.Length;

            int maxPages = Mathf.Max(0, ((MaxFetch - 1 - perPage) / perPage) * perPage);

            if (isAnimatedLeaderBoard)
                pages = Mathf.Max(0, PlayerIdentity.Instance.Precedentrank[0] - 10);

            pages = Mathf.Min(pages, maxPages);

            var rows = await leaderboard.FetchTop(levelId, pages + perPage + 1);
            if (this == null || myRequest != requestId) return;

            if (pages >= rows.Count && pages > 0)
            {
                int lastPageStart = rows.Count > 0 ? ((rows.Count - 1) / perPage) * perPage : 0;
                pages = lastPageStart;
            }

            hasNextPage = rows.Count > pages + perPage && pages < maxPages;

            for (int i = 0; i < perPage; i++)
            {
                if (i + pages < rows.Count) Fill(i, rows[i + pages]);
                else Clear(i);
            }

            if (isAnimatedLeaderBoard) StartCoroutine(AnimationLB());
        }
        catch (Exception e)
        {
            Debug.LogError($"Leaderboard refresh failed: {e}");
        }
        finally
        {
            if (myRequest == requestId) isLoading = false;
        }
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
        levelId = level;
        pages = 0;
        hasNextPage = false;
        Refresh();
    }
    

    public void NextPages(bool next)
    {
        if (isLoading || isAnimatedLeaderBoard) return;

        int perPage = pseudoTexts.Length;

        if (next)
        {
            if (!hasNextPage) return;
            pages += perPage;
        }
        else
        {
            if (pages <= 0) return;
            pages = Mathf.Max(0, pages - perPage);
        }

        Refresh();
    }

    void Clear(int i)
    {
        if (avatarImages.Length > i) avatarImages[i].enabled = false;
        if (Rank.Length > i && Rank[i] != null) Rank[i].text = "";
        pseudoTexts[i].text = "";
        scoreTexts[i].text = "";
        if (itemRows.Length > i)
            foreach (var img in itemRows[i].slots) img.enabled = false;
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
}