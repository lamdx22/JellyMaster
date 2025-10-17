using System;
using TT;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemMukbang : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public static bool BlockPick = false;
    public Action<ItemMukbang> onDone;

    [SerializeField] protected Image _icon;
    [SerializeField] protected Image _tool;
    [SerializeField] protected Vector2 _offset;
    [SerializeField] protected float _scaleTime = 0.1f;

    protected int _curStep;
    protected bool _isDone = false;

    #region Get Property
    public Image Icon => _icon;
    public Image Tool => _tool;
    public Vector2 Offset => _offset;
    public int CurStep => _curStep;
    public virtual bool IsDone
    {
        get { return _isDone; }
        protected set
        {
            _isDone = value;
            if (_icon != null)
                _icon.raycastTarget = !value;
            if (value)
            {
                onDone?.Invoke(this);
                this.HideTool();
            }
        }
    }
    #endregion

    public virtual EmotionType GetEmotion() => EmotionType.None;

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (IsDone) return;
        ShowTool();
        transform.parent.SetAsLastSibling();
        _tool.transform.position = ScreenUtils.GetTouchPosition(Offset);
        Observer.Instance.NotifyWithData(ObserverTopic.OnSelectItem, this);
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if (IsDone) return;
        _tool.transform.position = ScreenUtils.GetTouchPosition(Offset);
        Observer.Instance.NotifyWithData(ObserverTopic.OnMovedItem, this);
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        if (IsDone) return;
        HideTool();
        Observer.Instance.NotifyWithData(ObserverTopic.OnDropItem, this);
    }

    public virtual void ShowTool()
    {
        LeanTween.cancel(_tool.transform.gameObject);

        _tool.gameObject.SetActive(true);
        _tool.transform.localScale = Vector2.zero;
        _tool.transform.LeanScale(Vector2.one, _scaleTime);
    }

    public virtual void HideTool()
    {
        if (!_tool.gameObject.activeSelf) return;
        LeanTween.cancel(_tool.transform.gameObject);
        _tool.transform.LeanScale(Vector2.zero, _scaleTime).setOnComplete(() =>
        {
            _tool.transform.localPosition = Vector2.zero;
            _tool.gameObject.SetActive(false);
        });
    }

    public virtual void Consume()
    {

    }

    protected virtual bool CanPick()
    {
        return !BlockPick;
    }

    protected virtual bool CanDrag()
    {
        return true;
    }
}
