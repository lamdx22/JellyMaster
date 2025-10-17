using TT;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScanItem : DragDropItem
{
    [SerializeField] Image _icon;
    [SerializeField] SupermarketItemSO _itemSO;

    public bool IsScan;
    public bool BlockControl;
    public SupermarketItemSO SO => _itemSO;

    Vector3 _origionPos;
    Vector3 _originRotate;
    int _siblingIndex;

    private void Awake()
    {
        _origionPos = transform.position;
        _originRotate = transform.eulerAngles;
        _siblingIndex = transform.GetSiblingIndex();
    }

    private void OnEnable()
    {
        BlockControl = false;
        transform.position = _origionPos;
        transform.eulerAngles = _originRotate;
    }

    public bool Init(SupermarketItemSO item)
    {
        gameObject.SetActive(true);
        this._itemSO = item;
        IsScan = false;
        _icon.sprite = item.GetIcon();
        _icon.SetNativeSize();
        return true;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (BlockControl) return;
        transform.SetAsLastSibling();
        transform.eulerAngles = Vector3.zero;
        //transform.position = ScreenUtils.GetTouchPosition(Offset);
        Vector3 screenPoint = ScreenUtils.GetTouchPosition(Offset);
        Vector3 pos = Camera.main.ScreenToWorldPoint(screenPoint);
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        Observer.Instance.NotifyWithData(ObserverTopic.OnSelectItem, this);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (BlockControl) return;
        //transform.position = ScreenUtils.GetTouchPosition(Offset);
        Vector3 screenPoint = ScreenUtils.GetTouchPosition(Offset);
        Vector3 pos = Camera.main.ScreenToWorldPoint(screenPoint);
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        Observer.Instance.NotifyWithData(ObserverTopic.OnMovedItem, this);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (BlockControl) return;

        transform.eulerAngles = _originRotate;
        transform.SetSiblingIndex(_siblingIndex);
        transform.position = _origionPos;
        Observer.Instance.NotifyWithData(ObserverTopic.OnDropItem, this);
    }
}
