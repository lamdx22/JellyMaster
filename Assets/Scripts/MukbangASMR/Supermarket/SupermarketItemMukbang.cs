using System.Linq;
using TT;
using UnityEngine;
using UnityEngine.EventSystems;

public enum ToolCase
{
    ToolSpoon, Drink, Spoon, Nothing
}

public class SupermarketItemMukbang : ItemMukbang
{
    [SerializeField] float _delayHideTool = 1f, _timeOpen = 0.5f;
    [SerializeField] Vector2 _maxSize, _minSize;
    public SupermarketItemSO Item { get; private set; }
    public ToolCase ToolCase => _toolCase;

    bool _isOpen;
    ToolCase _toolCase;

    public bool Init(SupermarketItemSO item)
    {
        gameObject.SetActive(true);
        this.Item = item;
        _toolCase = GetItemCase(Item);
        _curStep = Item.Steps.Count - 1;
        IsDone = false;
        _isOpen = false;

        HandleIconAt(_curStep);
        _tool.gameObject.SetActive(false);
        ScaleRectTransform(_icon.rectTransform, _minSize, _maxSize);

        return true;
    }

    public void ScaleRectTransform(RectTransform rectTransform, Vector2 min, Vector2 max)
    {
        Vector2 currentSize = rectTransform.rect.size;
        float aspectRatio = currentSize.x / currentSize.y;

        Vector2 newSize = currentSize;

        if (currentSize.x < min.x)
        {
            newSize.x = min.x;
            newSize.y = min.x / aspectRatio;
        }
        else if (currentSize.x > max.x)
        {
            newSize.x = max.x;
            newSize.y = max.x / aspectRatio;
        }

        if (newSize.y < min.y)
        {
            newSize.y = min.y;
            newSize.x = min.y * aspectRatio;
        }
        else if (newSize.y > max.y)
        {
            newSize.y = max.y;
            newSize.x = max.y * aspectRatio;
        }

        float widthScale = newSize.x / currentSize.x;
        float heightScale = newSize.y / currentSize.y;

        Vector2 scaleFactor = new Vector2(widthScale, heightScale);

        rectTransform.localScale = scaleFactor * Vector2.one;
        rectTransform.GetComponent<SpringCtrl>()._defaultScale = widthScale;
    }

    public override EmotionType GetEmotion()
    {
        return Item.Emotion;
    }

    ToolCase GetItemCase(SupermarketItemSO item)
    {
        if (SupermarketItemData.IsDrinkItem(item)) return ToolCase.Drink;
        else if (item.SpoonfulOfFood == null) return ToolCase.Nothing;
        else if (item.Tool == null) return ToolCase.Spoon;
        else return ToolCase.ToolSpoon;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (!CanPick()) return;
        BlockPick = true;
        if (Item.HasBox() && !_isOpen)
        {
            OpenItem();
        }
        else
        {
            //_tool.transform.position = ScreenUtils.GetTouchPosition(Offset);
            Vector3 screenPoint = ScreenUtils.GetTouchPosition(Offset);
            Vector3 pos = Camera.main.ScreenToWorldPoint(screenPoint);
            _tool.transform.position = new Vector3(pos.x, pos.y, _tool.transform.position.z);

            ShowTool();
            HandleTool(false);
            if (_toolCase == ToolCase.Drink)
                _icon.enabled = false;
            else
                HandleIconAt(_curStep - 1, false);

            Observer.Instance.NotifyWithData(ObserverTopic.OnSelectItem, this);
        }
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (!CanDrag()) return;
        //_tool.transform.position = ScreenUtils.GetTouchPosition(Offset);
        Vector3 screenPoint = ScreenUtils.GetTouchPosition(Offset);
        Vector3 pos = Camera.main.ScreenToWorldPoint(screenPoint);
        _tool.transform.position = new Vector3(pos.x, pos.y, _tool.transform.position.z);
        Observer.Instance.NotifyWithData(ObserverTopic.OnMovedItem, this);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (IsDone) return;
        BlockPick = false;
        if (Item.HasBox() && !_isOpen)
        {
            _isOpen = true;
            return;
        }
        HideTool();
        HandleIconAt(_curStep);
        Observer.Instance.NotifyWithData(ObserverTopic.OnDropItem, this);
    }

    protected override bool CanPick()
    {
        return base.CanPick() && !IsDone;
    }

    protected override bool CanDrag()
    {
        if (!Tool.gameObject.activeSelf) return false;
        return !IsDone;
    }

    public override void Consume()
    {
        if (IsDone) return;
        var sound = GameManager.Instance.CharSound.GetEatSound(Item.EatSound);
        if (sound != null) AudioManager.Instance.PlaySoundEffect(sound);
        _curStep--;
        if ((Item.HasLastFrame() && _curStep == 0) || _curStep == -1)
        {
            if (_toolCase == ToolCase.Drink)
                _icon.sprite = Item.Steps.First();
            if (_toolCase == ToolCase.Nothing && Item.HasLastFrame())
            {
                _icon.sprite = Item.Steps.First();
                _icon.enabled = true;
            }
            IsDone = true;
            BlockPick = false;
        }
        else
        {
            HandleIconAt(_curStep, false);
            HandleTool(true);
        }
    }

    void OpenItem()
    {
        _curStep--;
        _icon.raycastTarget = false;
        UIManager.Instance.TouchScreen.SkipThisTime = true;
        AudioManager.Instance.PlaySoundEffect(GameManager.Instance.GameSound.GetSound("tear"));
        _icon.GetComponent<SpringCtrl>().PlaySpring();
        LeanTween.delayedCall(_timeOpen, () =>
        {
            _icon.raycastTarget = true;
            HandleIconAt(_curStep);
        });
    }

    void HandleIconAt(int index, bool active = true)
    {
        if (index < 0 || index >= Item.Steps.Count)
        {
            _icon.enabled = false;
        }
        else
        {
            if (_toolCase == ToolCase.Nothing && !active)
            {
                _icon.enabled = false;
            }
            else
            {
                _icon.enabled = true;
                _icon.sprite = Item.Steps[index];
                _icon.SetNativeSize();
            }
            
        }
    }

    void HandleTool(bool eaten)
    {
        switch (_toolCase)
        {
            case ToolCase.Nothing:
                _tool.sprite = Item.Steps[_curStep];
                break;
            case ToolCase.Drink:
                _tool.sprite = Item.Steps[_curStep];
                break;
            case ToolCase.Spoon:
                if (!eaten)
                {
                    _tool.sprite = Item.SpoonfulOfFood;
                    this.ShowTool();
                }
                else
                {
                    this.HideTool();
                }
                break;
            case ToolCase.ToolSpoon:
                _tool.sprite = eaten ? Item.Tool : Item.SpoonfulOfFood;
                if (eaten)
                {
                    LeanTween.delayedCall(_tool.gameObject, _delayHideTool, () =>
                    {
                        this.HideTool();
                    });
                }
                break;
        }

        ImageUtils.PivotBySprite(_tool);
        _tool.SetNativeSize();
    }
}
