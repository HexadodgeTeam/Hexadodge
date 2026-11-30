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

    public static PlayerIdentity Instance { get; private set; }
    static Task initTask;
    
    public List<float> pb = new List<float>();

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