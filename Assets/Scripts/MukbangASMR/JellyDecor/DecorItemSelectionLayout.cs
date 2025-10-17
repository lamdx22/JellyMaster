using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DecorItemSelectionLayout : MonoBehaviour
{
    [SerializeField] DecorItemSlot _decorItemPrefab;
    [SerializeField] Transform _holder;
    [SerializeField] MarkObject _markObj;
    [SerializeField] ScrollRect _scrollRect;
    [SerializeField] CoinBarCtrl _coinBar;

    DecorItemSlot _curSelect, _preSelect;
    List<DecorItemSlot> _slots = new List<DecorItemSlot>();
    Action<DecorItemSO> _callOnSelect;

    public MarkObject MarkObj => _markObj;

    public bool SetItems(List<DecorItemSO> decorItems, Action<DecorItemSO> callOnSelect, DecorItemSO defaultSelect = null)
    {
        ResetSlot(_slots);
        ResetLayout();
        _callOnSelect = callOnSelect;
        var sortedList = decorItems;
        DecorItemSO targetItem = null;
        if (DataCache.RequestInfo != null)
        {
            targetItem = DataCache.RequestInfo.Items.Find(item => item.ItemType == decorItems[0].ItemType);
            if (targetItem != null)
                sortedList = decorItems.OrderBy(obj => obj.name == targetItem.name ? 0 : 1).ToList();
        }

        // init list to slots
        for (int i = 0; i < sortedList.Count; i++)
        {
            var item = GetSlot(_decorItemPrefab, _holder);
            item.gameObject.SetActive(true);
            item.Init(sortedList[i], targetItem != null && sortedList[i].name.Equals(targetItem.name));
        }

        // find first select
        if (defaultSelect != null)
        {
            var firstSelectSlot = _slots.Find(slot => slot.Info.Equals(defaultSelect));
            PreSelectItem(firstSelectSlot);
        }

        return true;
    }

    public void ResetLayout()
    {
        _markObj.gameObject.SetActive(false);
        _scrollRect.content.anchoredPosition = Vector2.zero;
        _curSelect = null;
        _preSelect = null;
    }

    void ResetSlot(List<DecorItemSlot> slots)
    {
        slots?.ForEach(slot => slot.gameObject.SetActive(false));
    }

    DecorItemSlot GetSlot(DecorItemSlot prefab, Transform holder)
    {
        DecorItemSlot slot = null;
        slot = _slots.Find(s => !s.gameObject.activeSelf);
        if (slot == null)
        {
            slot = Instantiate(prefab, holder);
            slot.GetComponent<Button>().onClick.AddListener(() => { PreSelectItem(slot); });
            _slots.Add(slot);
        }

        return slot;
    }

    void PreSelectItem(DecorItemSlot selectItem)
    {
        if (selectItem.Equals(_curSelect)) return;
        if (!selectItem.EnoughLevel())
        {
            UIManager.Instance.Notify.Show($"This item unlocks at level {selectItem.Info.LevelRequire}.");
        }
        else if (selectItem.Info.UnlockType == UnlockType.Coin && !UserData.Instance.IsOwnedItem(selectItem.Info.name))
        {
            if (!UserData.Instance.TakeCoin(selectItem.Info.Price))
            {
                //UIManager.Instance.NotEnoughMoney.ShowPopup();
            }
            else
            {
                Debug.Log("buy item");
                _coinBar.AddCoin(-selectItem.Info.Price);
                selectItem.TurnPriceTxt(false);
                UserData.Instance.AddItem(selectItem.Info.name);
                SelectItem(selectItem);
            }
        }
        else if (selectItem.Info.UnlockType == UnlockType.Ads && !UserData.Instance.IsOwnedItem(selectItem.Info.name))
        {
            UserData.Instance.AddItem(selectItem.Info.name);
            Debug.Log("ads to buy item");
            selectItem.TurnAdsIcon(false);
            SelectItem(selectItem);
        }
        else
        {
            SelectItem(selectItem);
        }
    }

    void SelectItem(DecorItemSlot selectItem)
    {
        _callOnSelect?.Invoke(selectItem.Info);

        _markObj.gameObject.SetActive(true);
        _markObj.transform.SetParent(selectItem.transform);
        _preSelect = _curSelect;
        _curSelect = selectItem;
    }
}
