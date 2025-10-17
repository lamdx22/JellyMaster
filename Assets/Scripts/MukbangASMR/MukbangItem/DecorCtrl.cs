using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DecorCtrl : MonoBehaviour
{
    [SerializedDictionary]
    [SerializeField] SerializedDictionary<DecorType, Image> _slots = new SerializedDictionary<DecorType, Image>();
    [SerializeField] Image _mukbangItemIcon;

    public Image MukbangItemIcon => _mukbangItemIcon;

    Dictionary<DecorType, DecorItemSO> _decorItems = new Dictionary<DecorType, DecorItemSO>();

    public MukbangItemSO Item { get; private set; }
    public List<DecorItemSO> DecorItems => _decorItems.Values.ToList();

    public virtual bool Init(MukbangItemSO item, List<DecorItemSO> decorItems)
    {
        this.Item = item;
        decorItems?.ForEach(decor => this.AddDecor(decor));
        return true;
    }

    public virtual void Clear()
    {
        _decorItems.Clear();
    }

    public void SetMukbangIcon(Sprite icon)
    {
        if (icon == null)
        {
            _mukbangItemIcon.gameObject.SetActive(false);
        }
        else
        {
            _mukbangItemIcon.gameObject.SetActive(true);
            _mukbangItemIcon.sprite = icon;
            _mukbangItemIcon.SetNativeSize();
        }
    }

    public bool SetDecorItems(List<DecorItemSO> items)
    {
        items.ForEach(item => AddDecor(item));
        return true;
    }

    public Image GetSlot(DecorType type)
    {
        if (_slots.ContainsKey(type)) return _slots[type];
        return null;
    }

    public void AddDecor(DecorItemSO item)
    {
        _decorItems[item.ItemType] = item;
        ReloadItem();
    }

    public void RemoveDecor(DecorItemSO item)
    {
        _decorItems.Remove(item.ItemType);
        ReloadItem();
    }

    public void ReloadItem()
    {
        foreach (var slot in _slots)
        {
            slot.Value.gameObject.SetActive(false);
        }

        foreach (var item in _decorItems.Values)
        {
            if (_slots.ContainsKey(item.ItemType))
                _slots[item.ItemType].gameObject.SetActive(true);

            if (item.ItemType.Equals(DecorType.Plate))
            {
                _slots[DecorType.Plate].sprite = item.Icon;
                _slots[DecorType.Plate].SetNativeSize();
            }
            else if (item.ItemType.Equals(DecorType.Topping1))
            {
                _slots[DecorType.Topping1].sprite = item.ItemIMG;
                _slots[DecorType.Topping1].SetNativeSize();
                ImageUtils.PivotBySprite(_slots[DecorType.Topping1]);
            }
            else if (item.ItemType.Equals(DecorType.Topping2))
            {
                if (item.name.Equals("blink0"))
                {
                    _slots[DecorType.Topping2].gameObject.SetActive(false);
                }
                else
                {
                    _slots[DecorType.Topping2].sprite = item.ItemIMG;
                    _slots[DecorType.Topping2].SetNativeSize();
                }
            }
        }

        _mukbangItemIcon.gameObject.SetActive(false);

        if (_decorItems.ContainsKey(DecorType.Mold) && _decorItems.ContainsKey(DecorType.Jellywater))
        {
            var jelly = MukbangItemData.GetItem(_decorItems[DecorType.Mold], _decorItems[DecorType.Jellywater]);

            SetMukbangIcon(jelly.Steps.Last());
        }
    }
}
