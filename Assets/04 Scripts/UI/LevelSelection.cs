using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;
using Slider = UnityEngine.UI.Slider;

public class LevelSelection : MonoBehaviour
{
    public const int LastLevel = 8;
    
    private const int SlotCenter = 0;
    private const int SlotRight = 1;
    private const int SlotLeft = 2;
    private const int SlotNextFloor = 3;
    private const int SlotPrevFloor = 4;
    private const int SlotCount = 5;

    private const int LevelsPerFloor = 3;
    private const float FloorHeight = 11f;
    private const float MinSwipeDistance = 50f;

    [SerializeField] private List<RuntimeAnimatorController> enemyAnim = new();
    [SerializeField] private List<GameObject> enemyanimator = new();
    [SerializeField] private List<GameObject> enemy = new();
    [SerializeField] private List<Image> materials = new();
    [SerializeField] private List<Material> materialsToApply = new();
    [SerializeField] private List<LeaderboardView> LeaderBoard = new();
    [SerializeField] private GameObject BG;
    [SerializeField] private TextMeshProUGUI ennemyName;
    [SerializeField] private float changeSpeed;
    [SerializeField] private Button playButton;
    [SerializeField] private Image playButtonImage;
    [SerializeField] private EnemyMatManager matManager;
    [SerializeField] private List<GameObject> flecheLvl = new();
    [SerializeField] private List<int> difficultyLevels = new();
    [SerializeField] private UnityEvent onSwipe;

    public int currentLevel = 0;
    public int previousLevel = 0;
    public int actualFloor = 0;
    public bool isOpen = false;
    public Material[] runtimeMats;
    public bool canInteract = true;
    public Color32 Boutonflechecolo;
    public Color32 Boutonflechecolobase;

    private RectTransform[] rects;
    private Animator[] anims;
    private Vector2[] slots;
    private Vector2 swipeStart;
    private bool isChanging;
    private int[] displayedLevels;

    private static readonly int SlideLeftHash = Animator.StringToHash("Slide_Left");
    private static readonly int SlideRightHash = Animator.StringToHash("Slide_Right");
    private static readonly int Unlocked = Animator.StringToHash("Unlocked");
    private static readonly int Beaten = Animator.StringToHash("Beaten");
    private static readonly int IsLocked = Shader.PropertyToID("_isLocked");
    private static readonly int IsComplete = Shader.PropertyToID("_isComplete");

    private bool CanChange => !isChanging && rects != null && enemyAnim.Count > 0;
    private int FloorCount => Mathf.CeilToInt(enemyAnim.Count / (float)LevelsPerFloor);
    private FightData[] Fights => PlayerState.Instance.gameData.gameFights;
    private FightData CurrentFight => Fights[currentLevel < Fights.Length ? currentLevel : 0];
    private int FloorSize(int floor) => Mathf.Clamp(enemyAnim.Count - floor * LevelsPerFloor, 1, LevelsPerFloor);

    private static Vector3 BgPosition(int floor) => new Vector3(0f, -floor * FloorHeight, 0f);

    public List<Image> Difficulty = new();

    public TextMeshProUGUI pb;
    public TextMeshProUGUI pbRank;
    
    public void SetCanInteract()
    {
        canInteract = true;
    }

    public List<int> changed = new();
    private void Awake()
    {
        if (enemy.Count < SlotCount || enemyanimator.Count < SlotCount || materials.Count < SlotCount)
        {
            Debug.LogError("LevelSelection : 'enemy', 'enemyanimator' et 'materials' doivent contenir 5 éléments " +
                           "(Center, Right, Left, Next floor, Prev floor).", this);
            enabled = false;
            return;
        }

        rects = enemy.ConvertAll(e => e.GetComponent<RectTransform>()).ToArray();
        anims = enemyanimator.ConvertAll(e => e.GetComponent<Animator>()).ToArray();
        slots = Array.ConvertAll(rects, r => r.anchoredPosition);

        isOpen = false;
        actualFloor = currentLevel / LevelsPerFloor;
        runtimeMats = materialsToApply.ConvertAll(m => new Material(m)).ToArray();
    }
    public List<bool> Progression = new ();
    public List<bool> CompareProgression = new ();
    private void Start()
    {
        PlayerIdentity.Instance.LoadPb();
        UpdateMaterials();
        Refresh();
        SoundManager.Instance.ClearSound();
        SoundManager.Instance.PlaySound("Ambiance");
        pb.text = PlayerIdentity.Instance.pb[currentLevel] < 999999
            ? TimeSpan.FromSeconds(PlayerIdentity.Instance.pb[currentLevel]).ToString(@"mm\:ss\.ff")
            : "No PB";
        ChangeSpecificLevel(PlayerState.Instance.GetLevel());
        UpdateFleche();
        
        for (int i = 0; i < Fights.Length; i++)
        {
            Progression.Add(IsBeaten(i)) ;
        }
        changed.Clear();
        changed = PlayerIdentity.Instance.PreNewProgression(Progression);
        
        if (changed.Count > 0)
        {
            StartCoroutine(MapShow());
        }
    }

    public GameObject CrossButton;
    public GameObject mapShow;
    public AnimBeforeActive mapshowA;
    public GameObject Recompence;
    public GameObject Inventaire;
    public GameObject TransitionGO;
    public Scrollbar MapSlider;
    public List<Image> ButonMap = new();
    public List<GameObject> Particle = new();
    public List<Slider> mapProgressionSlider = new();
    public Color32 ColoUnlock;
    public Color32 ColoLock;
    public RectTransform scrollViewToUp;
    public GameObject cantIntercact;
    public AnimBeforeActive InventoryActive;
    IEnumerator MapShow()
    {
        
        yield return new WaitForSeconds(1f);
        while (Recompence.activeSelf || Inventaire.activeSelf || TransitionGO.activeSelf)
        {
            yield return new WaitForSeconds(0.05f);
        }

        for (int i = 0; i < changed.Count; i++)
        {
            materialsToApply[changed[i]].SetFloat(IsComplete,0f);
        }
        InventoryActive.OnEnable();
        mapShow.SetActive(true);
        CrossButton.SetActive(false);
        cantIntercact.SetActive(true);
        yield return new WaitForSeconds(1f);
        for (int i = 0; i < Progression.Count; i++)
        {
            if (Progression[i])
            {
                bool ischanged = false;
                print(changed.Count);
                for (int e = 0; e < changed.Count; e++)
                {
                    if (changed[e] == i) ischanged=true;
                }

                if (!ischanged)
                {
                    ButonMap[i].color =  ColoUnlock;
                    mapProgressionSlider[i].value = 1f;
                }
            }
        }
        yield return new WaitForSeconds(0.2f);
        for (int i = 0; i < changed.Count; i++)
        {
            
                if (changed[i] == 0) MapSlider.value = 0;
                else
                {
                    float timer = 0f;
                    float basePosition = scrollViewToUp.anchoredPosition.y;
                    while (timer < 0.2f)
                    {
                        timer += Time.deltaTime;
                        
                        float t = timer / 0.2f;
                        t = Mathf.SmoothStep(0f, 1f, t);
                        float LerpPositionY=Mathf.Lerp(basePosition, 1800 - (((changed[i] / 3)) * 900), t);
                        scrollViewToUp.anchoredPosition = new Vector2(0, LerpPositionY);
                        yield return null;
                        //new Vector3(0, 1800 - (((changed[i] / 3)) * 900), 0);
                    }
                }
                materialsToApply[changed[i]].SetFloat(IsComplete,1f);
                ButonMap[changed[i]].color =  ColoUnlock;
                Particle[changed[i]].SetActive(true);
                if (changed[i] % 3 == 0)
                {
                    float timer = 0f;
                    while (timer < 0.2)
                    {
                        timer += Time.deltaTime;

                        float t = timer / 0.2f;
                        t = Mathf.SmoothStep(0f, 1f, t);
                        mapProgressionSlider[changed[i]].value = Mathf.Lerp(0, 1, t);
                        mapProgressionSlider[changed[i]+1].value = Mathf.Lerp(0, 1, t);
                        t += Time.deltaTime;
                        yield return null;
                    }
                }
                else if (i % 3 == 1)
                {
                    float timer = 0f;
                    while (timer < 0.2)
                    {
                        timer += Time.deltaTime;

                        float t = timer / 0.2f;
                        t = Mathf.SmoothStep(0f, 1f, t);
                        mapProgressionSlider[changed[i]+1].value = Mathf.Lerp(0, 1, t);
                        t += Time.deltaTime;
                        yield return null;
                    }
                }
                yield return new WaitForSeconds(0.5f);
                
            
        }

        
        yield return new WaitForSeconds(0.5f);
        foreach (GameObject e in Particle)
        {
            e.SetActive(false);
        }
        cantIntercact.SetActive(false);
        CrossButton.SetActive(true);
        mapshowA.StartWaitForAnim(false);
        yield return null;
    }

    public void StartUpdatemap()
    {
        StartCoroutine(UpdateMapProgression());
    }
    
    IEnumerator UpdateMapProgression()
    {
        mapshowA.StartWaitForAnim(true);
        for (int i = 0; i < Progression.Count; i++)
        {
            if (Progression[i])
            {
                bool ischanged = false;
                foreach (int e in changed)
                {
                    
                    if (changed[e] == i) ischanged=true;
                    
                }

                if (!ischanged)
                {
                    ButonMap[i].color =  ColoUnlock;
                    if (i!=8) mapProgressionSlider[i].value = 1f;
                }
            }
        }

        yield return null;
    }

    void UpdateFleche()
    {
        if (currentLevel  % 3 == 0 ) flecheLvl[0].SetActive(false);
        else
        {
            flecheLvl[0].SetActive(true);
            if (IsUnlocked(currentLevel - 1)) flecheLvl[0].GetComponent<Image>().color = Boutonflechecolo;
            else flecheLvl[0].GetComponent<Image>().color = Boutonflechecolobase;
        }
        if (currentLevel  % 3 == 2 ) flecheLvl[1].SetActive(false);
        else
        {
            flecheLvl[1].SetActive(true);
            if (IsUnlocked(currentLevel + 1)) flecheLvl[1].GetComponent<Image>().color = Boutonflechecolo;
            else flecheLvl[1].GetComponent<Image>().color = Boutonflechecolobase;
            
        }
        if(currentLevel/3==0)flecheLvl[2].SetActive(false);
        else
        {
            flecheLvl[2].SetActive(true);
            if (currentLevel / 3 - 1 >= 0)

            {
                flecheLvl[2].GetComponent<Image>().color = IsUnlocked((currentLevel/3-1)*3) ? Boutonflechecolo : Boutonflechecolobase;
            }
        }
        if(currentLevel/3==2)flecheLvl[3].SetActive(false);
        else
        {
            flecheLvl[3].SetActive(true);

            flecheLvl[3].GetComponent<Image>().color = IsUnlocked((currentLevel/3+1)*3) ? Boutonflechecolo : Boutonflechecolobase;
        }
    }

    private void OnDestroy()
    {
        if (runtimeMats == null) return;
        foreach (var m in runtimeMats)
            if (m != null) Destroy(m);
    }

    private void Update()
    {
        if (!canInteract)return;
        if (isOpen || Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
            swipeStart = touch.position.ReadValue();

        if (!touch.press.wasReleasedThisFrame)
            return;

        Vector2 delta = touch.position.ReadValue() - swipeStart;
        if (delta.magnitude < MinSwipeDistance)
            return;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            // Swipe happened.
            ChangeLevel(delta.x > 0 ? -1 : 1);
            onSwipe.Invoke();
        }
        else
        {
            ChangeFloorL(delta.y > 0 ? -1 : 1);
        }
    }

    public void ChangeSpecificLevel(int lvl)
    {
        if (!CanChange || lvl < 0 || lvl >= enemyAnim.Count)
            return;

        previousLevel = currentLevel;
        currentLevel = lvl;
        actualFloor = lvl / LevelsPerFloor;

        BG.transform.position = BgPosition(actualFloor);
        ShowLeaderboard(currentLevel % LevelsPerFloor);
        Refresh();
        PlayerState.Instance.SetLevel(lvl);
    }

    public void ChangeLevel(int dir)
    {
        if (!CanChange || dir == 0)
            return;

        int size = FloorSize(actualFloor);
        if (size < 2)
            return;

        bool forward = dir > 0;
        int first = actualFloor * LevelsPerFloor;
        
        if (currentLevel  % size == 0 && dir == -1) return;
        if (currentLevel  % size == 2 && dir == 1) return;

        previousLevel = currentLevel;
        currentLevel = first + (currentLevel - first + (forward ? 1 : size - 1)) % size;

        ShowLeaderboard(currentLevel % LevelsPerFloor);

        int trigger = forward ? SlideLeftHash : SlideRightHash;
        anims[SlotCenter].SetTrigger(trigger);
        anims[forward ? SlotRight : SlotLeft].SetTrigger(trigger);

        int exit = forward ? SlotLeft : SlotRight;
        int entry = forward ? SlotRight : SlotLeft;
        SoundManager.Instance.PlaySound("Swipe");
        StartCoroutine(Transition(exit, entry, entry));
        UpdateFleche();
        PlayerState.Instance.SetLevel(currentLevel);
    }

    public void ChangeFloorL(int dir)
    {
        int target = actualFloor + (dir > 0 ? 1 : -1);
        if (!CanChange || dir == 0 || target < 0 || target >= FloorCount)
            return;

        ShowLeaderboard(0, false);

        previousLevel = currentLevel;
        actualFloor = target;
        currentLevel = target * LevelsPerFloor;

        bool next = dir > 0;
        int exit = next ? SlotNextFloor : SlotPrevFloor;
        int from = next ? SlotPrevFloor : SlotNextFloor;
        SoundManager.Instance.PlaySound("Swipe");
        StartCoroutine(Transition(exit, exit, from));
       UpdateFleche();
        PlayerState.Instance.SetLevel(currentLevel);
    }

    private IEnumerator Transition(int exitSlot, int entryIndex, int entryStartSlot)
    {
        isChanging = true;
        SetMaterial(materials[0], previousLevel);

        RectTransform centerRect = rects[SlotCenter];
        RectTransform entryRect = rects[entryIndex];

        Vector2 centerFrom = slots[SlotCenter];
        Vector2 centerTo = slots[exitSlot];
        Vector2 entryFrom = slots[entryStartSlot];
        Vector2 entryTo = slots[SlotCenter];

        Vector3 bgFrom = BG.transform.position;
        Vector3 bgTo = BgPosition(actualFloor);

        float duration = Mathf.Max(changeSpeed, 0.01f);

        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / duration);

            centerRect.anchoredPosition = Vector2.Lerp(centerFrom, centerTo, t);
            entryRect.anchoredPosition = Vector2.Lerp(entryFrom, entryTo, t);
            BG.transform.position = Vector3.Lerp(bgFrom, bgTo, t);

            yield return null;
        }

        Refresh();
        isChanging = false;
    }
    public List<Sprite> difficultySprite = new List<Sprite>();
    public void Refresh()
    {
        for (int i = 0; i < SlotCount; i++)
            rects[i].anchoredPosition = slots[i];

        RefreshMatAnim();

        if (currentLevel < PlayerIdentity.Instance.pb.Count)
        {
            pb.text = PlayerIdentity.Instance.pb[currentLevel] < 999999  ? TimeSpan.FromSeconds(PlayerIdentity.Instance.pb[currentLevel]).ToString(@"mm\:ss\.ff") : "No PB";
            pbRank.text =  PlayerIdentity.Instance.rank[currentLevel]>0?PlayerIdentity.Instance.rank[currentLevel].ToString(): "   ";
        }

        int y = 0;
        foreach (Image e in Difficulty)
        {
            if (y < CurrentFight.Difficulty)
            {
                e.sprite = difficultySprite[0];
            } 
            else 
            {
                e.sprite = difficultySprite[1];
            }

            y++;
        }
        ennemyName.text = CurrentFight.title;
        playButton.interactable = IsUnlocked(currentLevel);
        playButtonImage.color = CurrentFight.FirstColor;
        PlayerState.Instance.SetAccentColor(CurrentFight.FirstColor);
    }
    private int[] SlotLevels()
    {
        int first = actualFloor * LevelsPerFloor;
        int size = FloorSize(actualFloor);
        int col = currentLevel - first;

        int[] levels = new int[SlotCount];
        levels[SlotCenter] = currentLevel;
        levels[SlotRight] = first + (col + 1) % size;
        levels[SlotLeft] = first + (col + size - 1) % size;
        levels[SlotNextFloor] = first + LevelsPerFloor;
        levels[SlotPrevFloor] = first - LevelsPerFloor;
        return levels;
    }

    private void RefreshMatAnim()
    {
        UpdateMaterials();

        int[] levels = SlotLevels();
        for (int i = 0; i < SlotCount; i++)
        {
            SetController(anims[i], levels[i]);
            SetMaterial(materials[i], levels[i]);
        }

        anims[SlotCenter].SetBool(Unlocked, IsUnlocked(currentLevel));
        anims[SlotCenter].SetBool(Beaten, IsBeaten(currentLevel));
    }
    private void UpdateMaterials()
    {
        int count = Mathf.Min(materialsToApply.Count, Fights.Length);
        for (int i = 0; i < count; i++)
        {
            if (PlayerState.Instance.Fights.TryGetValue(Fights[i], out var data))
            {
                materialsToApply[i].SetFloat(IsLocked, data.unlocked ? 0f : 1f);
                matManager.Init(Fights[i].enemy.material, data.beaten, false);
                materialsToApply[i].SetFloat(IsComplete, data.beaten ? 1f : 0f);
                
                int[] levels = SlotLevels();
                displayedLevels = levels;
            }
        }
    }
   /* private void LateUpdate()
    {
        if (displayedLevels == null) return;

        for (int i = 0; i < SlotCount; i++)
        {
            int level = displayedLevels[i];
            if (level < 0 || level >= runtimeMats.Length) continue;

            if (materials[i].material != materialsToApply[level])
                materials[i].material = materialsToApply[level];
        }
    }*/

    private void SetMaterial(Image img, int level)
    {
        if (level < 0 || level >= materialsToApply.Count)
            return;

        img.material = materialsToApply[level];
    }
    
    private void SetController(Animator anim, int level)
    {
        if (level < 0 || level >= enemyAnim.Count || anim.runtimeAnimatorController == enemyAnim[level])
            return;

        anim.runtimeAnimatorController = enemyAnim[level];

        if (anim.isActiveAndEnabled)
        {
            anim.SetBool(Unlocked, IsUnlocked(level));
            anim.SetBool(Beaten, IsBeaten(level));
            anim.Update(0f);
        }
    }
    private void ShowLeaderboard(int index, bool refresh = true)
    {
        if (LeaderBoard.Count < LevelsPerFloor * 2)
            return;

        for (int i = 0; i < LevelsPerFloor; i++)
        {
            bool active = i == index;
            LeaderBoard[i].gameObject.SetActive(active);
            LeaderBoard[i + LevelsPerFloor].gameObject.SetActive(active);

            if (active && refresh)
                LeaderBoard[i].Refresh();
        }
    }

    private bool IsUnlocked(int level)
    {
        return level >= 0 && level < Fights.Length &&
               PlayerState.Instance.Fights.TryGetValue(Fights[level], out SaveData.FightSaveData d) &&
               d.unlocked;
    }

    private bool IsBeaten(int level)
    {
        return level >= 0 && level < Fights.Length &&
               PlayerState.Instance.Fights.TryGetValue(Fights[level], out SaveData.FightSaveData d) &&
               d.beaten;
    }

    public void SetFight()
    {
        SoundManager.Instance.ClearSound();
        SoundManager.Instance.PlaySound("Combat");
        FightDataTransfer.Instance.SetData(CurrentFight);
    }
    public void PlayHitSound()
    {
        SoundManager.Instance.PlaySound("Hit");
    }
    
    private void OnApplicationQuit()
    {
#if UNITY_EDITOR
        foreach (FightData fight in Fights)
        {
            matManager.Init(fight.enemy.material, false, false);
            matManager.OnQuit();
        }
#endif
    }
}
