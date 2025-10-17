using System;
using System.Collections.Generic;
using System.Linq;
using TT;
using UnityEngine;
using UnityEngine.UI;

public class BasketCtrl : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] ScrollRect _scrollRect;
    [SerializeField] float _convertPos = 40000f;
    [SerializeField] float _minX = -100f, _maxX = 100f;
    [SerializeField] RectTransform _rectTransform;
    [SerializeField] Button _button;
    [SerializeField] List<SlotBasket> _basketSlots;

    public List<SlotBasket> BasketSlots => _basketSlots;
    public List<SupermarketItemSO> Items => _basketSlots.Where(it => it.Item != null).Select(b => b.Item).ToList();

    public bool IsFull
    {
        get
        {
            return !_basketSlots.Any(slot => !slot.Icon.gameObject.activeSelf || slot.Item == null);
        }
    }

    public int PickNum
    {
        get
        {
            return _basketSlots.Where(slot => slot.Icon.gameObject.activeSelf && slot.Item != null).Count();
        }
    }

    List<SpringCtrl> _springCtrl;
    bool _canTakeOut = true;

    private void Awake()
    {
        _springCtrl = GetComponentsInChildren<SpringCtrl>().ToList();
        _button.onClick.AddListener(() =>
        {
            TakeOutItem();
        });
    }

    private void OnEnable()
    {
        ClearBasket();
    }

    private void Update()
    {
        float percent = Mathf.Clamp01(Mathf.Abs(_scrollRect.velocity.x / _convertPos));
        float xPos = Mathf.Clamp(_scrollRect.velocity.x * percent, _minX, _maxX);

        _rectTransform.anchoredPosition = new Vector2(xPos, _rectTransform.anchoredPosition.y);
    }

    public void ClearBasket()
    {
        _basketSlots.ForEach(slot =>
        {
            slot.Icon.gameObject.SetActive(false);
            slot.Item = null;
        });
    }

    public bool PutInItem(SlotShelfCtrl fromSlot, Action onPutDone)
    {
        var slot = GetSlot();
        if (slot == null) return false;
        fromSlot.CanPick = false;
        _canTakeOut = false;

        slot.SetItem(fromSlot.Item, fromSlot.GetFirstView().transform, () =>
        {
            fromSlot.CanPick = true;
            _canTakeOut = true;
            onPutDone?.Invoke();
            _springCtrl.ForEach(s => s.PlaySpring());
        });
        return true;
    }

    public bool TakeOutItem()
    {
        _springCtrl.ForEach(s => s.PlaySpring());
        if (!_canTakeOut) return false;
        var slot = GetLastPutIn();
        if (slot == null) return false;

        slot.TakeOut(null);
        Observer.Instance.NotifyWithData(ObserverTopic.OnTakeOut, slot);
        return true;
    }

    SlotBasket GetSlot()
    {
        for (int i = 0; i < _basketSlots.Count; i++)
        {
            if (!_basketSlots[i].Icon.gameObject.activeSelf) return _basketSlots[i];
        }
        return null;
    }

    SlotBasket GetLastPutIn()
    {
        for (int i = _basketSlots.Count - 1; i >= 0; i--)
        {
            if (_basketSlots[i].Icon.gameObject.activeSelf && _basketSlots[i].Item != null) return _basketSlots[i];
        }
        return null;
    }
}
