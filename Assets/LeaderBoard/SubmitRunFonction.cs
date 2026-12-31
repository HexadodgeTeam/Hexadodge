using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

public class SubmitRunFonction : MonoBehaviour
{
   [SerializeField] private UIManager forTimer;
   [SerializeField] private Fight forData;
   [SerializeField] private List<int> item = new();
   [SerializeField] private PlayerHealth forLife;
   private List<int> pallierList = new();
   private List<float> pallierTimer = new();
   private float timerA;
   private float timerB;
   private float lastPallierTime;
   
   private void Start()
   {
      ResetPaliers();
      pallierList.Clear();
   }

   public void subRun()
   {
      try
      {
         // Don't register runs with cheat items equipped.
         foreach (SkillData skill in PlayerState.Instance.EquippedSkills)
         {
            if (skill.isCheatItem)
            {
               Debug.Log("Run wasn't submitted because of cheat item.");
               return;
            }
         }
         
         float timer = forTimer._timer;
         for (int i = 0; i < 5; i++)
         {
            if (PlayerState.Instance.EquippedSkills.Count > i)
            {
               item[i] = PlayerState.GetSkillId(PlayerState.Instance.EquippedSkills[i]);
            }
            else
            {
               item[i] = -1;
            }
         }
      
         string Lvl = forData.data.title;
         string pallierSkillTime = BuildPallierString();
         int restLife = forLife._health;
         int x = -1;
         switch (Lvl)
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

         if (x >= 0)
         {
            if (PlayerIdentity.Instance)
            {
               PlayerIdentity.Instance.SetPb(x, timer);
               _ = PlayerIdentity.Instance.GetBestPosition(Lvl);
            }
         }
         _ = LevelLeaderboard.SubmitRun(Lvl, timer,item,pallierSkillTime,restLife);
      }
      catch (Exception e)
      {
         Debug.LogError(e);
         throw;
      }
   }
   private string BuildPallierString()
   {
      StringBuilder sb = new StringBuilder();
      int count = Mathf.Min(pallierList.Count, pallierTimer.Count);

      for (int i = 0; i < count; i++)
      {
         if (i > 0) sb.Append(" ; ");
         sb.Append(pallierList[i])
            .Append(" (")
            .Append(pallierTimer[i].ToString("F2", CultureInfo.InvariantCulture))
            .Append(" )");
      }

      return sb.ToString();
   }

   public void stockPallierSkill(int pallier)
   {
      float now = forTimer._timer;

      pallierList.Add(pallier+1);
      pallierTimer.Add(now - lastPallierTime);
      lastPallierTime = now;

   }
   private void ResetPaliers()
   {
      pallierList.Clear();
      pallierTimer.Clear();
      lastPallierTime = 0f;
   }
}
