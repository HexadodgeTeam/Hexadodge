using System;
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
        int perPage = pseudoTexts.Length;
        var rows = await leaderboard.FetchTop(levelId, pages + perPage);
        if (this == null) return;

        for (int i = 0; i < perPage; i++)
        {
            if (i + pages < rows.Count) Fill(i, rows[i + pages]);
            else Clear(i);
        }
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
        Debug.Log(i);
        if (i >= Rank.Length) return;
        
        int.TryParse(row.attempts, out int attempts);
        int.TryParse(row.successes, out int successes);
        int fails = Mathf.Max(0, attempts - successes);
        
        var avatar = PlayerIDPicture.GetAvatarSprite(row.avatarId);
        avatarImages[i].sprite = avatar;
        avatarImages[i].enabled = avatar != null;

        Rank[i].text = (i + pages + 1).ToString();
        pseudoTexts[i].text = row.pseudo;
        scoreTexts[i].text  = row.TimeText;
        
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

    void Clear(int i)
    {
        avatarImages[i].enabled = false;
        pseudoTexts[i].text = "";
        scoreTexts[i].text = "";
        foreach (var img in itemRows[i].slots) img.enabled = false;
    }
}