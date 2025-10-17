using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using System.Linq;
using TT;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JellyMukbang : ItemMukbang
{
    [SerializeField] SerializedDictionary<DecorType, Image> _slots = new SerializedDictionary<DecorType, Image>();

    Dictionary<DecorType, DecorItemSO> _decorItems = new Dictionary<DecorType, DecorItemSO>();
    #region Get Property
    #endregion

    public MukbangItemSO Item { get; private set; }
    public List<DecorItemSO> DecorItems => _decorItems.Values.ToList();

    public virtual bool Init(MukbangItemSO item, List<DecorItemSO> decorItems)
    {
        this.Item = item;
        _curStep = 0;
        _isDone = false;

        _icon.sprite = item.Steps.Last();
        _icon.SetNativeSize();
        SetDecorItems(decorItems);
        return true;
    }

    public override EmotionType GetEmotion()
    {
        return Item.Emotion;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (IsDone) return;
        ShowTool();
        transform.parent.SetAsLastSibling();
        _tool.transform.position = ScreenUtils.GetTouchPosition(Offset);
        Observer.Instance.NotifyWithData(ObserverTopic.OnSelectItem, this);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (IsDone) return;
        _tool.transform.position = ScreenUtils.GetTouchPosition(Offset);
        Observer.Instance.NotifyWithData(ObserverTopic.OnMovedItem, this);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (IsDone) return;
        HideTool();
        Observer.Instance.NotifyWithData(ObserverTopic.OnDropItem, this);
    }

    public override void ShowTool()
    {
        LeanTween.cancel(gameObject);

        _tool.transform.localScale = Vector2.zero;
        _tool.transform.LeanScale(Vector2.one, _scaleTime);
    }

    public override void HideTool()
    {
        LeanTween.cancel(gameObject);
        _tool.transform.LeanScale(Vector2.zero, _scaleTime).setOnComplete(() =>
        {
            _tool.transform.LeanScale(Vector2.one, _scaleTime / 2);
            _tool.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        });
    }

    public override void Consume()
    {
        if (IsDone) return;
        _curStep++;
        AudioManager.Instance.PlaySoundEffect(GameManager.Instance.CharSound.GetEatSound(SoundType.Jelly));
        NextToStep(_curStep);
    }

    void NextToStep(int step)
    {
        if (step < 0) return;
        ReloadItem();
        SetIconAtStep(step);
        if (step >= Item.Steps.Count)
        {
            IsDone = true;
            Observer.Instance.NotifyWithData(ObserverTopic.OnDropItem, this);
            Destroy(Tool.gameObject);
        }
    }

    void SetIconAtStep(int step)
    {
        if (step < 0 || step >= Item.Steps.Count)
        {
            _icon.gameObject.SetActive(false);
        }
        else
        {
            _icon.sprite = Item.Steps[Item.Steps.Count - step - 1];
            _icon.SetNativeSize();
        }
    }

    public bool SetDecorItems(List<DecorItemSO> items)
    {
        items?.ForEach(item => AddDecor(item));
        return true;
    }

    public void AddDecor(DecorItemSO item)
    {
        _decorItems[item.ItemType] = item;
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
            if (item.ItemType.Equals(DecorType.Plate))
            {
                _slots[item.ItemType].gameObject.SetActive(true);
                _slots[DecorType.Plate].sprite = item.Icon;
                _slots[DecorType.Plate].SetNativeSize();
            }
            else if (item.ItemType.Equals(DecorType.Topping1) && _curStep < 2)
            {
                _slots[item.ItemType].gameObject.SetActive(true);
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
                    _slots[item.ItemType].gameObject.SetActive(true);
                    _slots[DecorType.Topping2].sprite = item.ItemIMG;
                    _slots[DecorType.Topping2].SetNativeSize();
                }
            }
        }
    }
}
