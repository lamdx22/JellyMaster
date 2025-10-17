using System;
using UnityEngine;

public class Topping1Step : BaseMakeJellyStep
{
    [SerializeField] Vector2 _jellyPos;
    DecorItemSO _itemSelected;

    public override void EnterStep(Action onDone)
    {
        base.EnterStep(onDone);
        _panel.DecorSelection.gameObject.SetActive(true);
        _panel.DoneBtn.gameObject.SetActive(false);

        _panel.Jelly.SetDecorItems(_panel.DecorItems);
        _panel.MoveJellyTo(_jellyPos);

        _panel.DoneBtn.onClick.AddListener(OnClickDone);
        var items = DecorItemData.GetDecorItemByType(DecorType.Topping1);
        _panel.DecorSelection.SetItems(items, OnSelectItem);
        _panel.Bottom.ShowIntro(null);
    }

    public override void ExitStep()
    {
        OnDoneStep();
    }

    void OnSelectItem(DecorItemSO so)
    {
        _panel.DoneBtn.gameObject.SetActive(true);
        _itemSelected = so;
        _panel.Jelly.AddDecor(so);
        _panel.MoldSelection.SetNativeSize();
    }

    void OnClickDone()
    {
        _panel.AddDecorItem(_itemSelected);
        _panel.DoneBtn.onClick.RemoveListener(OnClickDone);
        _panel.Bottom.ShowOuttro(() =>
        {
            ExitStep();
        });
    }
}
