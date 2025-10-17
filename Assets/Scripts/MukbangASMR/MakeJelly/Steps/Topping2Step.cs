//using Coffee.UIExtensions;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Topping2Step // : BaseMakeJellyStep, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    /*
    [SerializeField] float _timeSprinkle, _delayToNext;
    [SerializeField] RectTransform _blinkAttachment;
    [SerializeField] AudioClip _blinkSound;
    [SerializeField] float _rangeMove = 170;
    [SerializeField] Vector3 _toJellyPos;
    DecorItemSO _itemSelected;

    UIParticle _blink;
    bool _sprinkle;

    float _offsetX;

    public override void EnterStep(Action onDone)
    {
        base.EnterStep(onDone);
        _panel.BlinkJar.gameObject.SetActive(true);
        _panel.DecorSelection.gameObject.SetActive(true);
        _panel.DoneBtn.gameObject.SetActive(true);
        _panel.TimeProcess.MaxValue = _timeSprinkle;
        _panel.TimeProcess.CurrentValue = 0;
        _panel.TimeProcess.onDone += OnMoveDone;

        _sprinkle = false;
        _panel.DoneBtn.onClick.AddListener(OnClickDone);
        var items = DecorItemData.GetDecorItemByType(DecorType.Topping2);
        _panel.DecorSelection.SetItems(items, OnSelectItem, items[0]);
        _panel.Bottom.ShowIntro(null);
    }

    private void OnDisable()
    {
        AudioManager.Instance?.StopSoundLoop();
    }

    public override void ExitStep()
    {
        _panel.Arrow.gameObject.SetActive(false);
        _panel.BlinkJar.gameObject.SetActive(false);
        OnDoneStep();
    }

    void OnSelectItem(DecorItemSO so)
    {
        _itemSelected = so;
        if (so.name.Equals("blink0"))
        {
            _panel.BlinkJar.gameObject.SetActive(false);
        }
        else
        {
            _panel.BlinkJar.gameObject.SetActive(true);
            _panel.BlinkJar.sprite = so.Icon;
        }
    }

    void OnMoveDone()
    {
        _panel.TimeProcess.onDone -= OnMoveDone;

        _sprinkle = false;
        _panel.Jelly.AddDecor(_itemSelected);
        LeanTween.delayedCall(_delayToNext, () =>
        {
            if (_blink != null) Destroy(_blink.gameObject);
            ExitStep();
        });
    }

    void OnClickDone()
    {
        _panel.MoveJellyTo(_toJellyPos);
        _panel.DoneBtn.onClick.RemoveListener(OnClickDone);
        _panel.AddDecorItem(_itemSelected);
        _panel.Bottom.ShowOuttro(() =>
        {
            if (_itemSelected.name.Equals("blink0"))
            {
                OnMoveDone();
            }
            else
            {
                _sprinkle = true;
                var blink = Resources.Load<UIParticle>($"Prefabs/Blinks/{_itemSelected.name}");
                _blink = Instantiate(blink, _blinkAttachment);
                _blink.StopEmission();
                _panel.Arrow.gameObject.SetActive(true);
                _panel.TimeProcess.gameObject.SetActive(true);
            }
        });
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!_sprinkle) return;
        _blink.StartEmission();
        _panel.Arrow.gameObject.SetActive(false);
        Vector2 touchPos = (Vector2)_panel.BlinkJar.transform.position - ScreenUtils.GetTouchPosition(Vector2.zero);
        _offsetX = touchPos.x;
        AudioManager.Instance.PlaySoundLoop(_blinkSound);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_sprinkle) return;
        _panel.TimeProcess.CurrentValue += Time.deltaTime;
        Vector2 touchPos = ScreenUtils.GetTouchPosition(Vector2.zero);
        float posX = Mathf.Clamp(touchPos.x + _offsetX - Screen.safeArea.width / 2f, -_rangeMove, _rangeMove);
        _panel.BlinkJar.transform.LeanSetLocalPosX(posX);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_sprinkle) return;
        _panel.Arrow.gameObject.SetActive(true);
        AudioManager.Instance.StopSoundLoop();
        _blink.StopEmission();
    }
    */
}
