using UnityEngine;
using UnityEngine.EventSystems;

public class WheelCard : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler,
    IEndDragHandler
{
    private InventoryWheel _wheel;
    private WheelScroller _scroller;
    private bool _isInventoryCard;
    private int _slot;

    public void Init(InventoryWheel owner, WheelScroller wheelScroller, bool inventoryCard, int slotIndex)
    {
        _wheel = owner;
        _scroller = wheelScroller;
        _isInventoryCard = inventoryCard;
        _slot = slotIndex;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _wheel.OnCardTapped(_isInventoryCard, _slot);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        eventData.eligibleForClick = false;
        _scroller.OnBeginDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData) => _scroller.OnDrag(eventData);

    public void OnEndDrag(PointerEventData eventData) => _scroller.OnEndDrag(eventData);
}