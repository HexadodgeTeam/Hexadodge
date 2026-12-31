using System.Collections.Generic;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    private readonly string Level = "MenuLevel";
    public static float PlayerSensitivity;
    
    public static PlayerState Instance;
    
    [Header("Data")]
    public GameData gameData;
    
    [Header("References")]
    [SerializeField] private PlayerMatColorReplacer matColorReplacer;

    public List<SkillData> ObtainedSkills { get; } = new();
    public List<SkillData> EquippedSkills { get; } = new();
    public List<SkillData> UpcomingSkills { get; } = new();
    public Dictionary<FightData, SaveData.FightSaveData> Fights { get; } = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
        }
        else
        {
            Destroy(gameObject);
        }
        
        PlayerSensitivity = GetSensitivity();
    }
    
    public void LoadData()
    {
        SaveData saveData = SaveSystem.Load();
        
        ObtainedSkills.Clear();
        EquippedSkills.Clear();
        UpcomingSkills.Clear();
        Fights.Clear();

        if (saveData.freshSave) // If fresh save, instantiate what must be instantiated.
        {
            // Give start skills.
            foreach (SkillData skill in gameData.startSkills)
            {
                ObtainedSkills.Add(skill);
            }
            
            // Instantiate all fights.
            if (saveData.fights.Count == 0)
            {
                for (int i = 0; i < gameData.gameFights.Length; i++)
                {
                    FightData fight = gameData.gameFights[i];
                    Fights.Add(fight, new SaveData.FightSaveData());

                    if (i == 0) Fights[fight].unlocked = true; // Unlock first fight by default.
                }
            }
            
            SaveData();
        }
        else // Else, get data from save.
        {
            foreach (int skillId in saveData.obtainedSkillIds) 
                ObtainedSkills.Add(gameData.GetSkillByID(skillId));
        
            foreach (int skillId in saveData.equippedSkillIds)
                EquippedSkills.Add(gameData.GetSkillByID(skillId));

            foreach (int skillId in saveData.upcomingSkillIds)
                UpcomingSkills.Add(gameData.GetSkillByID(skillId));
            
            for (int i = 0; i < saveData.fights.Count; i++)
                Fights.Add(gameData.GetFightByID(i), saveData.fights[i]);
        }
    }

    public void SaveData()
    {
        SaveData saveData = new SaveData
        {
            freshSave = false
        };

        foreach (SkillData skill in ObtainedSkills)
            saveData.obtainedSkillIds.Add(gameData.GetSkillID(skill));
        
        foreach (SkillData skill in EquippedSkills) 
            saveData.equippedSkillIds.Add(gameData.GetSkillID(skill));
        
        foreach (SkillData skill in UpcomingSkills)
            saveData.upcomingSkillIds.Add(gameData.GetSkillID(skill));
        
        foreach ((_, SaveData.FightSaveData fightSaveData) in Fights)
            saveData.fights.Add(fightSaveData);
        
        SaveSystem.Save(saveData);
    }

    public void ResetData()
    {
        SaveSystem.Reset();
        LoadData();
    }

    /// <summary>
    /// Get a save with everything unlocked.
    /// </summary>
    public void LoadFullSave()
    {
        ObtainedSkills.Clear();
        EquippedSkills.Clear();
        UpcomingSkills.Clear();
        Fights.Clear();

        foreach (SkillData skill in gameData.gameSkills) // All skills unlocked!!
        {
            ObtainedSkills.Add(skill);
        }

        foreach (var fight in gameData.gameFights) // All fights unlocked!!
        {
            Fights.Add(fight, new SaveData.FightSaveData{ unlocked = true });
        }
        
        SaveData();
        LoadData();
    }

    public int GetLevel()
    {
        if (!PlayerPrefs.HasKey(Level))
        {
            SetLevel(0);
        }

        return PlayerPrefs.GetInt(Level);
    }

    public void SetLevel(int lvl)
    {
        PlayerPrefs.SetInt(Level, lvl);
    }

    public void SetAccentColor(Color color)
    {
        matColorReplacer.ChangeColor(color);
    }
    
    public static float GetSensitivity()
    {
        if (PlayerPrefs.HasKey("Sensitivity"))
        {
            return PlayerPrefs.GetFloat("Sensitivity");
        }
        else
        {
            SetSensitivity(Instance.gameData.fight.baseSensitivity);
            return PlayerSensitivity;
        }
    }

    public static void SetSensitivity(float sensitivity)
    {
        PlayerSensitivity = sensitivity;
        PlayerPrefs.SetFloat("Sensitivity", sensitivity);
    }

    public static int GetSkillId(SkillData skill)
    {
        return Instance.gameData.GetSkillID(skill);
    }
}