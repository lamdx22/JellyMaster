using System;
using System.Collections.Generic;

public class PickMoldStep : BaseMakeJellyStep
{
    DecorItemSO _itemSelected;
    public override void EnterStep(Action onDone)
    {
        base.EnterStep(onDone);
        _panel.DecorSelection.gameObject.SetActive(true);
        _panel.MoldSelection.gameObject.SetActive(true);
        SpineUtils.SetSkins(_panel.MoldSelection, null);
        _panel.DoneBtn.gameObject.SetActive(false);

        _panel.DoneBtn.onClick.AddListener(OnClickDone);
        var items = DecorItemData.GetDecorItemByType(DecorType.Mold);
        _panel.DecorSelection.SetItems(items, OnSelectItem);
        _panel.Bottom.ShowIntro(null);
    }

    public override void ExitStep()
    {
        _panel.DecorSelection.gameObject.SetActive(false);
        _panel.DoneBtn.gameObject.SetActive(false);
        _panel.DoneBtn.onClick.RemoveListener(OnClickDone);
        OnDoneStep();
    }

    void OnSelectItem(DecorItemSO so)
    {
        _itemSelected = so;
        _panel.DoneBtn.gameObject.SetActive(true);
        SpineUtils.SetSkins(_panel.MoldSelection, new List<string> { $"{so.name}/{so.name}" });
        _panel.MoldSelection.SetNativeSize();
    }

    void OnClickDone()
    {
        _panel.AddDecorItem(_itemSelected);
        _panel.Bottom.ShowOuttro(() =>
        {
            ExitStep();
        });
    }
}
