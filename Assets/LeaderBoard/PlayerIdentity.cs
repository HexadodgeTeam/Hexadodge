using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TaloGameServices;
using System.Globalization;
using System.Linq;  

public class PlayerIdentity : MonoBehaviour
{
    const string GuidKey   = "device_guid";
    const string PseudoKey = "pseudo";
    const string PbKey = "pb";
    const string ProgressionKey = "pb";

    public static PlayerIdentity Instance { get; private set; }
    static Task initTask;
    
    public List<float> pb = new List<float>();
    public  List<int> rank = new List<int>();
    public  List<int> Precedentrank = new List<int>();

    public List<bool> progression = new();
    public bool first = true;
    
    [Header("Avatars (index = id de l'avatar)")]
    public Sprite[] avatarSprites;

    [Header("Menu de choix de la pdp")]
    public Button[] choiceButtons;
    public Image preview;
    
    public void SavePb()
    {
        string data = string.Join(";", pb.Select(v => v.ToString(CultureInfo.InvariantCulture)));
        PlayerPrefs.SetString(PbKey, data);
        PlayerPrefs.Save();
    }
    public void LoadPb()
    {
        pb.Clear();

        string data = PlayerPrefs.GetString(PbKey, "");
        if (!string.IsNullOrEmpty(data))
        {
            foreach (string s in data.Split(';'))
            {
                if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float v))
                    pb.Add(v);
            }
        }

        while (pb.Count < 6) pb.Add(999999f); 
    }

    public List<int> PreNewProgression(List<bool> levelProgression)
    {
        List<int> changed = new();
        
        if (first)
        {
            first = false;
            return changed;
        }

        for (int i = 0; i < levelProgression.Count; i++)
        {
            bool before = i < progression.Count && progression[i];

            if (before != levelProgression[i])
                changed.Add(i);
        }
        progression = new List<bool>(levelProgression);

        return changed;
    }
    public void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
            LoadPb();
        }
    }
    public void SetPb(int levelIndex, float time)
    {
        while (pb.Count <= levelIndex) pb.Add(0f);

        if (pb[levelIndex] <= 0f || time < pb[levelIndex])
        {
            pb[levelIndex] = time;
            SavePb();
        }
    }
    async void Start()
    {
        await Init();
        if (this == null) return;

        await GetBestPosition("1-1");
        await GetBestPosition("1-2");
        await GetBestPosition("1-3");
        await GetBestPosition("2-1");
        await GetBestPosition("2-2");
        await GetBestPosition("2-3");
        await GetBestPosition("3-1");
        await GetBestPosition("3-2");
        await GetBestPosition("3-3");

        
    }

    public async Task<int?> GetBestPosition(string leaderboard)
    {
        await Init();
       
        var res = await Talo.Leaderboards.GetEntries(leaderboard, new GetEntriesOptions
        {
            aliasId = Talo.CurrentAlias.id
        });

        var mine = res.entries
            .Where(e => e.playerAlias.id == Talo.CurrentAlias.id)
            .OrderBy(e => e.position)
            .FirstOrDefault();
        int x = 0;
        switch (leaderboard)
        {
            case "1-1" :
                x = 0;
                break;
            case "1-2" :
                x = 1;
                break;
            case "1-3" :
                x = 2;
                break;
            case "2-1" :
                x = 3;
                break;
            case "2-2" :
                x = 4;
                break;
            case "2-3" :
                x = 5;
                break;
            case "3-1" :
                x = 6;
                break;
            case "3-2" :
                x = 7;
                break;
            case "3-3" :
                x = 8;
                break;
        }
        
        if (mine != null) SetRank(x, mine.position+1);
        return mine?.position;
    }

    void SetRank(int x, int mine)
    {
        if (x >= Precedentrank.Count || x >= rank.Count) return; 
        
        if (rank[x] != 0) Precedentrank[x] = rank[x];
        rank[x] = mine;
    }
    public static Task Init()
    {
        if (initTask == null || initTask.IsFaulted) initTask = DoInit();
        return initTask;
    }

    static async Task DoInit()
    {
        if (!PlayerPrefs.HasKey(GuidKey))
            PlayerPrefs.SetString(GuidKey, Guid.NewGuid().ToString());

        await Talo.Players.Identify("device", PlayerPrefs.GetString(GuidKey));
    }


    public static string GetPseudo() => Talo.CurrentPlayer.GetProp(PseudoKey, "Joueur");

    public static async Task<bool> SetPseudo(string pseudo)
    {
        var result = await Talo.CurrentPlayer.SetProp(PseudoKey, pseudo);
        return result.RejectedProps.Length == 0;
    }
}