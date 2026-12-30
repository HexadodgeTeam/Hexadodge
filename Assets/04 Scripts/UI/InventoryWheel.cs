using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryWheel : MonoBehaviour
{
    private bool isReady = false;
    private const int InventoryImageOffset = 3;

    [Header("Données")] public List<GameObject> outlineObject = new List<GameObject>();
    public List<Image> itemEmplacement = new List<Image>();
    public List<Image> ConditionEmplacement = new List<Image>();
    public Sprite emptySlotSprite;
    public Sprite emptySlotSprite2;
    public Sprite emptySlotSprite3;

    [Header("Focus et description")] public bool IsInventory;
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

    [Header("Roue inventaire")] public WheelScroller inventoryScroller;
    public List<RectTransform> PivotSlotInventaire = new List<RectTransform>();
    public List<RectTransform> SlotInventaire = new List<RectTransform>();
    public List<bool> isSlotInventaireShow = new List<bool>();
    public List<int> indexItemInventaire = new List<int>();

    [Tooltip("Écart en degrés entre deux cartes.")]
    public float inventorySlotAngle = 7f;

    public Vector3 popScaleSlotInventaire;
    public Vector3 positionBaseSlotInventaire;
    public GameObject parentPop;
    public float popRange;

    [Header("Roue équipement")] public WheelScroller equipScroller;
    public List<RectTransform> PivotSlotEquipement = new List<RectTransform>();
    public List<RectTransform> SlotEquipement = new List<RectTransform>();
    public List<bool> isSlotEquipShow = new List<bool>();

    [Tooltip("Écart en degrés entre deux cartes. Négatif pour inverser l'ordre.")]
    public float equipSlotAngle = 14f;

    public Vector3 popScaleEquip;
    public float popRangeEquip;

    [Header("Animation de swap")] public float moveDuration = 0.15f;

    private int EquipSlotCount => Mathf.Min(PivotSlotEquipement.Count, InventoryImageOffset);

    private readonly List<Quaternion> slotBaseLocalRotation = new List<Quaternion>();

    private bool isSwapping;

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

        PadEquipList();
        CacheSlotBaseRotations();
        InitInventoryIndexes();
        SetupCards();
        inventoryScroller.DragStarted += () => changeDesciptionFocus(true);
        equipScroller.DragStarted += () => changeDesciptionFocus(false);
        OnItemsChanged();
        isReady = true;
    }

    private void Update()
    {
        if (!isSwapping)
        {
            UpdateInventoryWheel();
            UpdateEquipmentWheel();
        }

        SetOutline(0, IsInventory && inventoryScroller.IsSettled && ObtainedSkills.Count > 0);
        SetOutline(1, !IsInventory && equipScroller.IsSettled);
    }

    public void changeDesciptionFocus(bool isInventoryB)
    {
        IsInventory = isInventoryB;
        if (!isReady) return;
        RefreshDescription();
    }

    private void SetupCards()
    {
        for (int i = 0; i < SlotInventaire.Count; i++)
            SlotInventaire[i].gameObject.AddComponent<WheelCard>().Init(this, inventoryScroller, true, i);

        for (int i = 0; i < SlotEquipement.Count; i++)
            SlotEquipement[i].gameObject.AddComponent<WheelCard>().Init(this, equipScroller, false, i);
    }

    public void OnCardTapped(bool isInventoryCard, int slot)
    {
        if (!isReady || isSwapping) return;

        int index = isInventoryCard ? WheelIndexOf(slot) : slot;
        if (index < 0) return;

        WheelScroller scroller = isInventoryCard ? inventoryScroller : equipScroller;
        bool wasActive = IsInventory == isInventoryCard;
        changeDesciptionFocus(isInventoryCard);

        // Card not centered: focus.
        if (!wasActive || !scroller.IsCenteredOn(index))
            scroller.ScrollTo(index);
        else if (isInventoryCard)
            SwapItem();
        else
            RemoveItem();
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

        for (int i = EquipSlotCount - 1; i >= 0; i--)
        {
            if (GetEquippedItem(i) != null) continue;
            equipScroller.ScrollTo(i);
            break;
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
        for (int i = 0; i < EquipSlotCount; i++)
        {
            if (GetEquippedItem(i) == null) continue;
            equipScroller.ScrollTo(i);
            return;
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
        ok &= Require(inventoryScroller != null && equipScroller != null,
            "Un des deux WheelScroller n'est pas assigné.");
        ok &= Require(parentPop != null && nameItem != null && descriptionItem != null && lore != null,
            "parentPop, nameItem, descriptionItem ou lore n'est pas assigné.");
        ok &= Require(SlotInventaire.Count == invCount
                      && isSlotInventaireShow.Count == invCount,
            "Roue inventaire : PivotSlot, Slot et isSlotShow doivent avoir la même taille.");
        ok &= Require(SlotEquipement.Count == eqCount
                      && isSlotEquipShow.Count == eqCount,
            "Roue équipement : PivotSlot, Slot et isSlotShow doivent avoir la même taille.");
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

    private void UpdateInventoryWheel()
    {
        float position = inventoryScroller.Position;
        int count = PivotSlotInventaire.Count;

        for (int i = 0; i < count; i++)
        {
            // Les cartes sont recyclées : chacune affiche l'élément le plus proche du centre.
            int idx = i + count * Mathf.RoundToInt((position - i) / count);
            indexItemInventaire[i] = idx;

            float angle = inventorySlotAngle * (position - idx);
            SetPivotAngle(PivotSlotInventaire[i], angle);
            RefreshInventorySlotIcon(i);
            UpdateInventorySlotFocus(i, angle);
        }
    }

    private void UpdateEquipmentWheel()
    {
        float position = equipScroller.Position;

        for (int i = 0; i < PivotSlotEquipement.Count; i++)
        {
            float angle = equipSlotAngle * (position - i);
            SetPivotAngle(PivotSlotEquipement[i], angle);
            UpdateEquipmentSlotFocus(i, angle);
        }

        SortEquipmentCards();
    }

    private void SortEquipmentCards()
    {
        int count = PivotSlotEquipement.Count;
        int selected = Mathf.Clamp(Mathf.RoundToInt(equipScroller.Position), 0, count - 1);

        int sibling = int.MaxValue;

        foreach (RectTransform pivot in PivotSlotEquipement)
            sibling = Mathf.Min(sibling, pivot.GetSiblingIndex());

        for (int distance = count - 1; distance >= 0; distance--)
        for (int i = 0; i < count; i++)
            if (Mathf.Abs(i - selected) == distance)
                PivotSlotEquipement[i].SetSiblingIndex(sibling++);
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
        inventoryScroller.ItemCount = ObtainedSkills.Count;
        equipScroller.ItemCount = EquipSlotCount;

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
        if (sprite == null && imageIndex <= itemEquipedNumb - 1) sprite = emptySlotSprite;
        else if (sprite == null) sprite = emptySlotSprite3;

        if (image.sprite != sprite) image.sprite = sprite;
    }

    private void SetConditionIcon(int imageIndex, SkillData skill)
    {
        Image image = ConditionEmplacement[imageIndex];
        if (image == null) return;
        Sprite sprite = skill != null ? conditionSprite[(int)skill.conditionOnlyVisual] : null;
        if (sprite == null && imageIndex <= itemEquipedNumb - 1) sprite = emptySlotSprite;
        else if (sprite == null) sprite = emptySlotSprite3;

        if (image.sprite != sprite) image.sprite = sprite;
    }

    public List<Image> allSlotImages = new List<Image>();

    private void SetRarity(int imageIndex, SkillData skill)
    {
        Image image = allSlotImages[imageIndex];

        if (image == null) return;

        Sprite sprite = skill != null ? rarity[(int)skill.rarity] : null;
        if (sprite == null && imageIndex <= itemEquipedNumb - 1) sprite = emptySlotSprite2;
        else if (sprite == null) sprite = emptySlotSprite3;

        if (image.sprite != sprite) image.sprite = sprite;
    }

    private void SetOutline(int index, bool visible)
    {
        if (index < outlineObject.Count && outlineObject[index] != null)
            outlineObject[index].SetActive(visible);
    }
}