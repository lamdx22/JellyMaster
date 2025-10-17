using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectionLayoutCtrl : MonoBehaviour
{
    [SerializeField] MarkObject _markObj;
    [SerializeField] Transform _holder;
    [SerializeField] SlotCtrl _prefab;

    protected Transform _currentSelect, _preSelect;

    protected List<SlotCtrl> _slots = new List<SlotCtrl>();
    Action<object> _callOnSelect;

    public virtual bool SetItems(List<object> items, Action<object> callOnSelect)
    {
        ResetSlot(_slots);
        _callOnSelect = callOnSelect;

        for (int i = 0; i < items.Count; i++)
        {
            var item = GetSlot(_prefab, _holder, _slots);
            item.gameObject.SetActive(true);
            item.Init(items[i]);
        }

        return true;
    }

    protected virtual void ResetSlot(List<SlotCtrl> slots)
    {
        slots?.ForEach(slot => slot.gameObject.SetActive(false));
    }

    protected virtual SlotCtrl GetSlot(SlotCtrl prefab, Transform holder, List<SlotCtrl> slots)
    {
        SlotCtrl slot = null;
        slot = slots.Find(s => !s.gameObject.activeSelf);
        if (slot == null)
        {
            slot = Instantiate(prefab, holder);
            slot.GetComponent<Button>().onClick.AddListener(() =>
            {
                OnSelectItem(slot);
            });
            _slots.Add(slot);
        }

        return slot;
    }

    protected virtual void OnSelectItem(SlotCtrl selectItem)
    {

    }
}
