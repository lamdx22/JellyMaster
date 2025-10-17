using Spine;
using System;
using UnityEngine;

public class PourJellywaterStep : BaseMakeJellyStep
{
    [SerializeField] float _delayPlaySound = 0.1f;
    [SerializeField] AudioClip _pourSound;
    DecorItemSO _itemSelected;
    public override void EnterStep(Action onDone)
    {
        base.EnterStep(onDone);

        _panel.DecorSelection.gameObject.SetActive(true);
        _panel.DoneBtn.gameObject.SetActive(false);

        _panel.DoneBtn.onClick.AddListener(OnClickDone);
        var items = DecorItemData.GetDecorItemByType(DecorType.Jellywater);
        _panel.DecorSelection.SetItems(items, OnSelectItem);
        _panel.Bottom.ShowIntro(null);
    }

    public override void ExitStep()
    {
        _panel.DecorSelection.gameObject.SetActive(false);
        _panel.DoneBtn.gameObject.SetActive(false);
        OnDoneStep();
    }

    void OnSelectItem(DecorItemSO so)
    {
        _itemSelected = so;
        _panel.DoneBtn.gameObject.SetActive(true);
        var mold = _panel.DecorItems.Find(item => item.ItemType.Equals(DecorType.Mold));

        MakeJellyUtils.SetPourIdle(_panel.MoldSelection, mold, _itemSelected);
        _panel.MoldSelection.SetNativeSize();
    }

    void OnClickDone()
    {
        _panel.DecorItems.Add(_itemSelected);
        _panel.DoneBtn.onClick.RemoveListener(OnClickDone);
        LeanTween.delayedCall(_delayPlaySound, () => { AudioManager.Instance.PlaySoundEffect(_pourSound); });
        var mold = _panel.DecorItems.Find(item => item.ItemType.Equals(DecorType.Mold));
        _panel.Bottom.ShowOuttro(null);
        MakeJellyUtils.SetPour(_panel.MoldSelection, mold, _itemSelected, (TrackEntry track) =>
        {
            ExitStep();
        });
    }
}
