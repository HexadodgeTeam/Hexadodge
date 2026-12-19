using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class InventoryWheel : MonoBehaviour
{
    private bool isReady = false;
    private const float StepAngle = 42f;
    private const float HalfStepAngle = StepAngle / 2f;
    private const int InventoryImageOffset = 3;

    [Header("Données")]
    public List<GameObject> outlineObject = new List<GameObject>();
    public List<Image> itemEmplacement = new List<Image>();
    public List<Image> ConditionEmplacement = new List<Image>();
    public Sprite emptySlotSprite;
    public Sprite emptySlotSprite2;
    public Sprite emptySlotSprite3;

    [Header("Focus et description")]
    public bool IsInventory;
    public TextMeshProUGUI nameItem;
    public TextMeshProUGUI rareteText;
    public TextMeshProUGUI descriptionItem;
    public TextMeshProUGUI condition;
    public TextMeshProUGUI lore;
    public int itemToShowInventaire;
    public int itemToShowEquipement;
    public Vector3 Deplacementpop;
    public Vector3 DeplacementInitial;
    public List<Sprite> conditionSprite = new List<Sprite>();
    public List<Sprite> rarity = new List<Sprite>();

    [Header("Roue inventaire")]
    public Scrollbar scrollbarInventaire;
    public List<RectTransform> PivotSlotInventaire = new List<RectTransform>();
    public List<RectTransform> SlotInventaire = new List<RectTransform>();
    public List<float> RotationInitialSlotInventaire = new List<float>();
    public List<bool> isSlotInventaireShow = new List<bool>();
    public List<int> indexItemInventaire = new List<int>();
    public float vitesseScroll = -10;
    public Vector3 popScaleSlotInventaire;
    public Vector3 positionBaseSlotInventaire;
    public GameObject parentPop;
    public float popRange;

    [Header("Roue inventaire - défilement élastique")]
    [Tooltip("Écart en degrés entre deux slots (StepAngle / nombre de pivots).")]
    public float inventorySlotAngle = 7f;
    [Tooltip("Nombre max de slots vides visibles aux extrémités quand on tire.")]
    public float overscrollItems = 2f;
    [Tooltip("Limite dure du tirage, en slots, au-delà des extrémités.")]
    public float maxRawOverscroll = 3f;
    [Tooltip("Durée du retour élastique.")]
    public float elasticDuration = 0.35f;

    [Header("Roue équipement")]
    public Scrollbar scrollbarEquipement;
    public List<RectTransform> PivotSlotEquipement = new List<RectTransform>();
    public List<RectTransform> SlotEquipement = new List<RectTransform>();
    public List<float> RotationInitialItemEquipement = new List<float>();
    public List<bool> isSlotEquipShow = new List<bool>();
    public float vitesseScrollEquip = -10;
    public Vector3 popScaleEquip;
    public float popRangeEquip;

    [Header("Snap")]
    public float snapIdleDelay = 0.12f;
    public float snapSpeedThreshold = 1f;
    public float snapDuration = 0.12f;

    private class SnapState
    {
        public float lastValue;
        public float idleTimer;
        public Coroutine routine;
    }

    private readonly SnapState inventorySnap = new SnapState();
    private readonly SnapState equipSnap = new SnapState();

    [Header("Animation de swap")]
    public float moveDuration = 0.15f;

    private int EquipSlotCount => Mathf.Min(PivotSlotEquipement.Count, InventoryImageOffset);

    private readonly List<Quaternion> slotBaseLocalRotation = new List<Quaternion>();

    private bool isSwapping;
    private float inventoryOriginAngle;
    private float inventoryPos;

    private static List<SkillData> ObtainedSkills;
    private static List<SkillData> EquippedSkills;
    
    

    private void Start()
    {
        PlayerState state = PlayerState.Instance;

        EquippedSkills = new List<SkillData>(state.EquippedSkills);
        EquippedSkills.RemoveAll(s => s == null);
        ObtainedSkills = state.ObtainedSkills.FindAll(s => s != null && !EquippedSkills.Contains(s));

        if (!ValidateSetup())
        {
            enabled = false;
            return;
        }

        inventoryOriginAngle = RotationInitialSlotInventaire[0];
        scrollbarInventaire.value = RawPosToValue(0f); // item 0 au centre au départ

        PadEquipList();
        CacheSlotBaseRotations();
        InitInventoryIndexes();
        OnItemsChanged();
        isReady = true;
    }

    private void Update()
    {
        if (isSwapping ) return;

        UpdateInventoryWheel();
        UpdateEquipmentWheel();
        UpdateInventorySnap();
        UpdateSnap(scrollbarEquipement, vitesseScrollEquip, RotationInitialItemEquipement[0], equipSnap);
    }

    public void changeDesciptionFocus(bool isInventoryB)
    {
        IsInventory = isInventoryB;
        if (!isReady) return; 
        RefreshDescription();
    }

    public void SwapItem()
    {
        if (isSwapping) return;
        StartCoroutine(SwapItemCoroutine());
        
        
    }

    private IEnumerator SwapItemCoroutine()
    {
        int inventorySlot = isSlotInventaireShow.IndexOf(true);
        int equipSlot = itemToShowEquipement;
        SkillData fromInventory = GetInventoryItem(itemToShowInventaire);

        if (inventorySlot < 0 || fromInventory == null
            || !IsValidEquipSlot(equipSlot)
            || equipSlot >= SlotEquipement.Count)
            yield break;

        isSwapping = true;

        RectTransform inventoryRect = SlotInventaire[inventorySlot];
        RectTransform equipRect = SlotEquipement[equipSlot];
        Vector3 inventoryLocalPos = inventoryRect.localPosition;
        Vector3 inventoryScale = inventoryRect.localScale;
        Vector3 equipLocalPos = equipRect.localPosition;
        Vector3 equipScale = equipRect.localScale;
        Vector3 inventoryWorldPos = inventoryRect.position;
        Vector3 equipWorldPos = equipRect.position;

        try
        {
            yield return StartCoroutine(Animate(moveDuration, t =>
            {
                inventoryRect.position = Vector3.Lerp(inventoryWorldPos, equipWorldPos, t);
                equipRect.position = Vector3.Lerp(equipWorldPos, inventoryWorldPos, t);

                inventoryRect.localScale = Vector3.Lerp(inventoryScale, equipScale, t);
                equipRect.localScale = Vector3.Lerp(equipScale, inventoryScale, t);
            }));
            ApplySwap(fromInventory, equipSlot);
        }
        finally
        {
            if (inventoryRect != null)
            {
                inventoryRect.localPosition = inventoryLocalPos;
                inventoryRect.localScale = inventoryScale;
            }

            if (equipRect != null)
            {
                equipRect.localPosition = equipLocalPos;
                equipRect.localScale = equipScale;
            }

            isSwapping = false;
        }

        bool y = false;
        for (int i = 0; i < 3; i++)
        {
            if (GetEquippedItem(i) == null && !y)
            {
                scrollbarEquipement.value = (0.1f+ 0.2f*(i))*2;
                y = true;
                yield return null;
            }
        }
    }

    private void ApplySwap(SkillData fromInventory, int equipSlot)
    {
        int inventoryIndex = ObtainedSkills.IndexOf(fromInventory);
        if (inventoryIndex < 0 || !IsValidEquipSlot(equipSlot)) return;

        SkillData fromEquipment = EquippedSkills[equipSlot];

        ObtainedSkills.RemoveAt(inventoryIndex);
        EquippedSkills[equipSlot] = fromInventory;

        if (fromEquipment != null)
            ObtainedSkills.Insert(inventoryIndex, fromEquipment);

        OnItemsChanged();
    }

    private static IEnumerator Animate(float duration, System.Action<float> apply)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            apply(Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        apply(1f);
    }

    public void RemoveItem()
    {
        if (isSwapping) return;
        if (!IsValidEquipSlot(itemToShowEquipement)) return;

        SkillData skill = EquippedSkills[itemToShowEquipement];
        if (skill == null) return;

        InsertInInventoryById(skill);
        EquippedSkills[itemToShowEquipement] = null;

        OnItemsChanged();
        for (int i = 0; i < 3; i++)
        {
            if (GetEquippedItem(i) != null)
            {
                scrollbarEquipement.value = (0.1f+ 0.2f*(i))*2;
                return;
            }
            
        }
    }

    private void InsertInInventoryById(SkillData skill)
    {
        int insertAt = Mathf.Clamp(skill.ID, 0, ObtainedSkills.Count);
        ObtainedSkills.Insert(insertAt, skill);
    }


    private bool ValidateSetup()
    {
        int invCount = PivotSlotInventaire.Count;
        int eqCount = PivotSlotEquipement.Count;

        bool ok = true;
        ok &= Require(scrollbarInventaire != null && scrollbarEquipement != null,
            "Une des deux scrollbars n'est pas assignée.");
        ok &= Require(parentPop != null && nameItem != null && descriptionItem != null && lore != null,
            "parentPop, nameItem, descriptionItem ou lore n'est pas assigné.");
        ok &= Require(SlotInventaire.Count == invCount
                      && RotationInitialSlotInventaire.Count == invCount
                      && isSlotInventaireShow.Count == invCount,
            "Roue inventaire : PivotSlot, Slot, RotationInitial et isSlotShow doivent avoir la même taille.");
        ok &= Require(SlotEquipement.Count == eqCount
                      && RotationInitialItemEquipement.Count == eqCount
                      && isSlotEquipShow.Count == eqCount,
            "Roue équipement : PivotSlot, Slot, RotationInitial et isSlotShow doivent avoir la même taille.");
        ok &= Require(itemEmplacement.Count >= InventoryImageOffset + invCount,
            $"itemEmplacement doit contenir au moins {InventoryImageOffset + invCount} images.");
        return ok;
    }

    private bool Require(bool condition, string message)
    {
        if (!condition) Debug.LogError($"[InventoryWheel] {message}", this);
        return condition;
    }

    private void PadEquipList()
    {
        while (EquippedSkills.Count < EquipSlotCount) EquippedSkills.Add(null);
    }

    private void CacheSlotBaseRotations()
    {
        slotBaseLocalRotation.Clear();

        foreach (RectTransform slot in SlotInventaire)
            slotBaseLocalRotation.Add(slot.localRotation);
    }

    private void InitInventoryIndexes()
    {
        indexItemInventaire.Clear();
        for (int i = 0; i < PivotSlotInventaire.Count; i++)
            indexItemInventaire.Add(i);
    }


    private float MaxPos => Mathf.Max(0, ObtainedSkills.Count - 1);

    private float ValueToRawPos(float value)
    {
        return ((value - 0.5f) * 360f * vitesseScroll + inventoryOriginAngle) / inventorySlotAngle;
    }

    private float RawPosToValue(float pos)
    {
        return 0.5f + (pos * inventorySlotAngle - inventoryOriginAngle) / (360f * vitesseScroll);
    }
    private static float RubberBand(float over, float limit)
    {
        if (limit <= 0f) return 0f;
        return (1f - 1f / (over * 0.55f / limit + 1f)) * limit;
    }

    private float ApplyElastic(float raw)
    {
        float max = MaxPos;
        if (raw < 0f) return -RubberBand(-raw, overscrollItems);
        if (raw > max) return max + RubberBand(raw - max, overscrollItems);
        return raw;
    }

   

    private int actualInventorySlot = 10;
    private void UpdateInventorySlotFocus(int slot, float angle)
    {
        RectTransform slotRect = SlotInventaire[slot];
        bool atCenter = Mathf.Abs(angle) < popRange;
        bool hasItem = WheelIndexOf(slot) >= 0;
        bool inCenter = atCenter && hasItem;

        if (atCenter && !hasItem && itemToShowInventaire != -1)
        {
            itemToShowInventaire = -1;
            RefreshDescription();
        }

        if (itemToShowInventaire != actualInventorySlot)
        {
            actualInventorySlot = itemToShowInventaire;
            SoundManager.Instance.PlaySound("Click");
        }

        if (inCenter)
        {
            slotRect.localScale = popScaleSlotInventaire;
            if (isSlotInventaireShow[slot]) return;

            isSlotInventaireShow[slot] = true;
            itemToShowInventaire = WheelIndexOf(slot);
            slotRect.SetParent(parentPop.transform);
            slotRect.localPosition = Vector3.zero;
            slotRect.localEulerAngles = Vector3.zero;

            RefreshDescription();
        }
        else
        {
            slotRect.localScale = Vector3.one;
            if (!isSlotInventaireShow[slot]) return;
            isSlotInventaireShow[slot] = false;
            slotRect.SetParent(PivotSlotInventaire[slot]);
            slotRect.localPosition = positionBaseSlotInventaire;
            slotRect.localRotation = slotBaseLocalRotation[slot];
        }
    }
    private int WheelIndexOf(int slot)
    {
        int idx = indexItemInventaire[slot];
        return idx >= 0 && idx < ObtainedSkills.Count ? idx : -1;
    }
    private void UpdateInventorySnap()
    {
        SnapState state = inventorySnap;

        if (state.routine != null)
        {
            if (!IsPointerHeld()) return;
            StopCoroutine(state.routine);
            state.routine = null;
        }

        float value = scrollbarInventaire.value;
        float scrollSpeed = Mathf.Abs(value - state.lastValue) / Mathf.Max(Time.deltaTime, 0.0001f);
        state.lastValue = value;

        if (IsPointerHeld() || scrollSpeed > snapSpeedThreshold)
        {
            state.idleTimer = 0f;
            return;
        }

        float raw = ValueToRawPos(value);
        bool outOfRange = raw < 0f || raw > MaxPos;
        float target = Mathf.Clamp(Mathf.Round(raw), 0f, MaxPos);

        state.idleTimer += Time.deltaTime;
        if (!outOfRange && state.idleTimer < snapIdleDelay) return; // retour élastique immédiat
        if (Mathf.Abs(target - raw) < 0.03f) return;

        state.routine = StartCoroutine(SnapRoutine(
            scrollbarInventaire, RawPosToValue(target), state, 0f,
            outOfRange ? elasticDuration : snapDuration));
    }
    private void UpdateInventoryWheel()
    {
        float max = MaxPos;
        float raw = ValueToRawPos(scrollbarInventaire.value);

        float clamped = Mathf.Clamp(raw, -maxRawOverscroll, max + maxRawOverscroll);
        if (!Mathf.Approximately(clamped, raw))
        {
            scrollbarInventaire.value = RawPosToValue(clamped);
            raw = clamped;
        }

        inventoryPos = ApplyElastic(raw);

        int count = PivotSlotInventaire.Count;
        for (int i = 0; i < count; i++)
        {
            int idx = i + count * Mathf.RoundToInt((inventoryPos - i) / count);
            indexItemInventaire[i] = idx;

            float angle = inventorySlotAngle * (inventoryPos - idx);
            SetPivotAngle(PivotSlotInventaire[i], angle);
            RefreshInventorySlotIcon(i);
            UpdateInventorySlotFocus(i, angle);
        }
    }
    private void UpdateEquipmentWheel()
    {
        
        for (int i = 0; i < PivotSlotEquipement.Count; i++)
        {
            float baseAngle = RotationInitialItemEquipement[i];
            float angle = ComputeWheelAngle(scrollbarEquipement, vitesseScrollEquip, baseAngle);

            NormalizeAngle(ref angle, ref baseAngle);
            RotationInitialItemEquipement[i] = baseAngle;

            SetPivotAngle(PivotSlotEquipement[i], angle);
            UpdateEquipmentSlotFocus(i, angle);
        }
    }

    private int actualEquipSlot = 10;
    private void UpdateEquipmentSlotFocus(int slot, float angle)
    {
        bool inCenter = Mathf.Abs(angle) < popRange;

        SlotEquipement[slot].localScale = inCenter ? popScaleEquip : Vector3.one;
        SlotEquipement[slot].localPosition = inCenter ? Deplacementpop : DeplacementInitial;

        if (itemToShowEquipement != actualEquipSlot)
        {
            actualEquipSlot = itemToShowEquipement;
            SoundManager.Instance.PlaySound("Click");
        }
        if (!inCenter)
        {
            isSlotEquipShow[slot] = false;
            return;
        }

        if (isSlotEquipShow[slot]) return;

        isSlotEquipShow[slot] = true;
        itemToShowEquipement = slot;
        RefreshDescription();
    }


    private static float ComputeWheelAngle(Scrollbar scrollbar, float speed, float baseAngle)
    {
        return (scrollbar.value - 0.5f) * 360f * speed + baseAngle;
    }

    private static int NormalizeAngle(ref float angle, ref float baseAngle)
    {
        int steps = 0;

        while (angle > HalfStepAngle)
        {
            angle -= StepAngle;
            baseAngle -= StepAngle;
            steps++;
        }

        while (angle < -HalfStepAngle)
        {
            angle += StepAngle;
            baseAngle += StepAngle;
            steps--;
        }

        return steps;
    }

    private static void SetPivotAngle(RectTransform pivot, float angle)
    {
        pivot.localEulerAngles = new Vector3(0f, 0f, angle);
    }

    private SkillData GetInventoryItem(int index)
    {
        return index >= 0 && index < ObtainedSkills.Count ? ObtainedSkills[index] : null;
    }

    public SkillData GetEquippedItem(int slot)
    {
        return IsValidEquipSlot(slot) ? EquippedSkills[slot] : null;
    }

    private bool IsValidEquipSlot(int slot)
    {
        return slot >= 0 && slot < EquippedSkills.Count;
    }

    private void OnItemsChanged()
    {
        RefreshAllIcons();
        RefreshSelection();
        RefreshDescription();

        PlayerState.Instance.EquippedSkills.Clear();
        foreach (SkillData skill in EquippedSkills)
        {
            if (skill)
            {
                PlayerState.Instance.EquippedSkills.Add(skill);
            }
        }
        // Save data when changing inventory.
        PlayerState.Instance.SaveData();
    }

    private void RefreshSelection()
    {
        int centeredInventorySlot = isSlotInventaireShow.IndexOf(true);
        if (centeredInventorySlot >= 0)
            itemToShowInventaire = WheelIndexOf(centeredInventorySlot);

        int centeredEquipSlot = isSlotEquipShow.IndexOf(true);
        if (centeredEquipSlot >= 0)
            itemToShowEquipement = centeredEquipSlot;
    }

    public Image rarityDesciption;
    public List<Sprite> rarityForDescription = new();
    public Image conditionDescription;
    private void RefreshDescription()
    {
        SkillData skill = IsInventory
            ? GetInventoryItem(itemToShowInventaire)
            : GetEquippedItem(itemToShowEquipement);
        
        bool hasSkill = skill != null;
        
        if (conditionDescription != null)
        {
            conditionDescription.enabled = hasSkill;
            if (hasSkill) conditionDescription.sprite = conditionSprite[(int)skill.conditionOnlyVisual];
        }

        if (rarityDesciption != null)
        {
            rarityDesciption.enabled = hasSkill;
            if (hasSkill) rarityDesciption.sprite = rarityForDescription[(int)skill.rarity];
        }
        nameItem.text = skill != null ? skill.Name : string.Empty;
        rareteText.text = skill != null ? skill.rarity.ToString() : string.Empty;
        descriptionItem.text = skill != null ? skill.Description : string.Empty;
        if (skill != null) condition.text = skill.conditionOnlyVisual.ToString();
        lore.text = skill != null ? skill.lore : string.Empty;
    }

    private void RefreshAllIcons()
    {
        for (int i = 0; i < PivotSlotInventaire.Count; i++)
            RefreshInventorySlotIcon(i);

        for (int n = 0; n < EquipSlotCount; n++)
        {
            SetIcon(n, GetEquippedItem(n));
            SetConditionIcon(n, GetEquippedItem(n));
            SetRarity(n, GetEquippedItem(n));
        }
    }

    private void RefreshInventorySlotIcon(int slot)
    {
        SkillData skill = GetInventoryItem(WheelIndexOf(slot)); 
        SetIcon(InventoryImageOffset + slot, skill);
        SetConditionIcon(InventoryImageOffset + slot, skill);
        SetRarity(InventoryImageOffset + slot, skill);
    }

    public int itemEquipedNumb = 3;
    private void SetIcon(int imageIndex, SkillData skill)
    {
        Image image = itemEmplacement[imageIndex];
        if (image == null) return;

        Sprite sprite = skill != null ? skill.Icon : null;
        if (sprite == null && imageIndex <= itemEquipedNumb-1) sprite = emptySlotSprite;
        else if (sprite == null) sprite = emptySlotSprite3;
        
        if (image.sprite != sprite) image.sprite = sprite;
    }

    private void SetConditionIcon(int imageIndex, SkillData skill)
    {
        
        Image image = ConditionEmplacement[imageIndex];
        if (image == null) return;
        Sprite sprite = skill != null ? conditionSprite[(int)skill.conditionOnlyVisual] : null;
        if (sprite == null && imageIndex <= itemEquipedNumb-1) sprite = emptySlotSprite;
        else if (sprite == null) sprite = emptySlotSprite3;

        if (image.sprite != sprite) image.sprite = sprite;
    }
    public List<Image> allSlotImages = new List<Image>();
    private void SetRarity(int imageIndex, SkillData skill)
    {
        
        Image image = allSlotImages[imageIndex];
        
        if (image == null) return;

        Sprite sprite = skill != null ? rarity[(int)skill.rarity] : null;
        if (sprite == null && imageIndex <= itemEquipedNumb-1) sprite = emptySlotSprite2;
        else if (sprite == null) sprite = emptySlotSprite3;

        if (image.sprite != sprite) image.sprite = sprite;
    }

    private static bool IsPointerHeld()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            return true;

        

        return false;
    }

    private const float SnapAngle = 7f;

    private void UpdateSnap(Scrollbar scrollbar, float speed, float baseAngle, SnapState state)
    {
        
        if (state.routine != null)
        {
            if (!IsPointerHeld()) return;
            StopCoroutine(state.routine);
            state.routine = null;
        }

        float value = scrollbar.value;
        float scrollSpeed = Mathf.Abs(value - state.lastValue) / Mathf.Max(Time.deltaTime, 0.0001f);
        state.lastValue = value;
        if (scrollbarEquipement.value<0.1f) scrollbarEquipement.value = Mathf.Lerp(scrollbarEquipement.value, 0.15f, Time.deltaTime); 
        if (scrollbarEquipement.value>0.9f) scrollbarEquipement.value = Mathf.Lerp(scrollbarEquipement.value, 0.85f, Time.deltaTime); 

        if (IsPointerHeld() || scrollSpeed > snapSpeedThreshold)
        {
            state.idleTimer = 0f;
            return;
        }

        state.idleTimer += Time.deltaTime;
        if (state.idleTimer < snapIdleDelay) return;

        float angle = ComputeWheelAngle(scrollbar, speed, baseAngle);
        float tmpBase = baseAngle;
        NormalizeAngle(ref angle, ref tmpBase);

        float nearest = Mathf.Round(angle / SnapAngle) * SnapAngle;
        float delta = nearest - angle;
        
        if (Mathf.Abs(delta) < 0.2f) return;
        float target = Mathf.Clamp01(value + delta / (360f * speed));
        state.routine = StartCoroutine(SnapRoutine(scrollbar, target, state, nearest, snapDuration));
    }

    private IEnumerator SnapRoutine(Scrollbar scrollbar, float target, SnapState state, float nearest, float duration)
    {
        outlineObject[1].SetActive(false);
        outlineObject[0].SetActive(false);
        float start = scrollbar.value;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            scrollbar.value = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, elapsed / duration));
            yield return null;
        }

        scrollbar.value = target;
        state.lastValue = target;
        state.idleTimer = 0f;
        state.routine = null;

        if (!Mathf.Approximately(nearest, 7)) outlineObject[1].SetActive(!IsInventory);
        if( PlayerState.Instance.ObtainedSkills.Count -PlayerState.Instance.EquippedSkills.Count!=0)outlineObject[0].SetActive(IsInventory);
      
    }
}

