using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Ceci est en très grande partie du claude slop dsl mais je fais une impasse pour ce tool parce que c'est intankable

public class SaveEditorWindow : EditorWindow
{
    [SerializeField] private GameData gameData;
    [SerializeField] private List<SkillData> skillsToAdd = new();
 
    private SerializedObject serializedWindow;
    private SaveData save;
    private Vector2 scroll;
 
    [MenuItem("Tools/Save Editor %&s")] // Ctrl+Alt+S (Cmd+Option+S on macOS)
    private static void Open() => GetWindow<SaveEditorWindow>("Save Editor");
 
    private void OnEnable()
    {
        serializedWindow = new SerializedObject(this);
 
        if (gameData == null)
        {
            string guid = AssetDatabase.FindAssets("t:GameData").FirstOrDefault();
            if (guid != null)
                gameData = AssetDatabase.LoadAssetAtPath<GameData>(AssetDatabase.GUIDToAssetPath(guid));
        }
 
        save = SaveSystem.Load();
    }
 
    // Keeps the view up to date when the game writes to the save.
    private void OnInspectorUpdate()
    {
        save = SaveSystem.Load();
        Repaint();
    }
 
    private void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);
 
        serializedWindow.Update();
        EditorGUILayout.PropertyField(serializedWindow.FindProperty(nameof(gameData)));
        EditorGUILayout.PropertyField(serializedWindow.FindProperty(nameof(skillsToAdd)), true);
        serializedWindow.ApplyModifiedProperties();
 
        if (gameData == null)
        {
            EditorGUILayout.HelpBox("Assign your GameData asset.", MessageType.Info);
            EditorGUILayout.EndScrollView();
            return;
        }
 
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Add to Obtained")) AddSkills(d => d.obtainedSkillIds);
            if (GUILayout.Button("Add to Equipped")) AddSkills(d => d.equippedSkillIds);
            if (GUILayout.Button("Add to Upcoming")) AddSkills(d => d.upcomingSkillIds);
        }
 
        EditorGUILayout.Space();
        DrawList("Obtained", d => d.obtainedSkillIds);
        DrawList("Equipped", d => d.equippedSkillIds);
        DrawList("Upcoming", d => d.upcomingSkillIds);
 
        EditorGUILayout.Space();
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Load Full Save") &&
                EditorUtility.DisplayDialog("Load full save", "Overwrite the current save?", "Yes", "Cancel"))
            {
                LoadFullSave();
            }
 
            if (GUILayout.Button("Reset Save") &&
                EditorUtility.DisplayDialog("Reset save", "Reset the current save?", "Yes", "Cancel"))
            {
                Write(new SaveData());
            }
        }
 
        EditorGUILayout.EndScrollView();
    }
 
    private void DrawList(string title, Func<SaveData, List<int>> getList)
    {
        List<int> ids = getList(save);
        EditorGUILayout.LabelField($"{title} ({ids.Count})", EditorStyles.boldLabel);
 
        foreach (int id in ids)
        {
            SkillData skill = gameData.gameSkills.FirstOrDefault(s => s != null && gameData.GetSkillID(s) == id);
 
            using (new EditorGUILayout.HorizontalScope())
            {
                if (skill != null)
                {
                    using (new EditorGUI.DisabledScope(true))
                        EditorGUILayout.ObjectField(skill, typeof(SkillData), false);
                }
                else
                {
                    EditorGUILayout.LabelField($"Unknown skill (ID {id})");
                }
 
                if (GUILayout.Button("X", GUILayout.Width(24)))
                    Write(SaveSystem.Load(), d => RemoveSkill(d, getList(d), id));
            }
        }
    }
 
    private void AddSkills(Func<SaveData, List<int>> getList)
    {
        List<int> ids = skillsToAdd.Where(s => s != null).Select(s => gameData.GetSkillID(s)).ToList();
        skillsToAdd.Clear();
        Write(SaveSystem.Load(), d =>
        {
            List<int> list = getList(d);
            list.AddRange(ids);
 
            if (list == d.equippedSkillIds)
                AddMissingObtained(d);
        });
    }
 
    // Every equipped copy of a skill must also be in the inventory.
    private static void AddMissingObtained(SaveData data)
    {
        foreach (var group in data.equippedSkillIds.GroupBy(id => id))
        {
            int missing = group.Count() - data.obtainedSkillIds.Count(id => id == group.Key);
 
            for (int i = 0; i < missing; i++)
                data.obtainedSkillIds.Add(group.Key);
        }
    }
 
    private static void RemoveSkill(SaveData data, List<int> list, int id)
    {
        list.Remove(id);
 
        // Unequip if there are no longer enough copies in the inventory.
        if (list == data.obtainedSkillIds &&
            data.equippedSkillIds.Count(x => x == id) > data.obtainedSkillIds.Count(x => x == id))
        {
            data.equippedSkillIds.Remove(id);
        }
    }
 
    private void LoadFullSave()
    {
        Write(new SaveData
        {
            freshSave = false,
            obtainedSkillIds = gameData.gameSkills.Select(s => gameData.GetSkillID(s)).ToList(),
            fights = gameData.gameFights
                .Select(_ => new SaveData.FightSaveData { unlocked = true })
                .ToList()
        });
    }
 
    private void Write(SaveData data, Action<SaveData> change = null)
    {
        InitializeIfFresh(data);
        change?.Invoke(data);
        SaveSystem.Save(data);
        save = data;
 
        // Otherwise the running game would overwrite our changes on its next save.
        if (Application.isPlaying && PlayerState.Instance != null)
        {
            PlayerState.Instance.LoadData();
 
            if (Game.Instance != null)
                Game.Instance.RefreshSkills();
        }
 
        // The lists changed, so stop drawing this frame.
        Repaint();
        GUIUtility.ExitGUI();
    }
 
    // Mirrors the fresh save setup in PlayerState.LoadData.
    // Without it, the game would discard skills added to a fresh save.
    private void InitializeIfFresh(SaveData data)
    {
        if (!data.freshSave) return;
 
        data.obtainedSkillIds = gameData.startSkills.Select(s => gameData.GetSkillID(s)).ToList();
 
        if (data.fights.Count == 0)
        {
            data.fights = gameData.gameFights
                .Select((_, i) => new SaveData.FightSaveData { unlocked = i == 0 })
                .ToList();
        }
 
        data.freshSave = false;
    }
}