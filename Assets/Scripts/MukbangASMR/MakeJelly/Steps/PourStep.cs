using Spine.Unity;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PourStep : BaseMakeJellyStep
{
    [SerializeField] float _timePour, _delayToNext = 0.5f;
    [SerializeField] Vector2 _jellyPos;
    [SerializeField] AudioClip _pourSound;
    [SerializeField] int _numTap;

    int _countTap;

    public override void EnterStep(Action onDone)
    {
        base.EnterStep(onDone);
        _countTap = _numTap;

        _panel.MoldSelection.gameObject.SetActive(false);
        _panel.MoldTop.gameObject.SetActive(true);
        _panel.Jelly.gameObject.SetActive(true);

        var mold = _panel.DecorItems.Find(item => item.ItemType.Equals(DecorType.Mold));
        var color = _panel.DecorItems.Find(item => item.ItemType.Equals(DecorType.Jellywater));

        List<string> skinNames = new List<string>
        {
            $"{mold.name}/{mold.name}",
            $"{mold.name}/{mold.name}-{color.name}"
        };

        SpineUtils.SetSkins(_panel.MoldTop.GetComponent<SkeletonGraphic>(), skinNames);

        _panel.Jelly.GetComponent<RectTransform>().anchoredPosition = _jellyPos;
        _panel.MoldTop.onClick.AddListener(OnTap);
    }

    public override void ExitStep()
    {
        _panel.MoldTop.gameObject.SetActive(false);
        //_panel.MoldTop.GetComponent<CanvasGroup>().alpha = 1;
        _panel.MoldTop.GetComponent<SkeletonGraphic>().Skeleton.A = 1;
        OnDoneStep();
    }

    void OnTap()
    {
        _countTap--;
        if (_countTap > 0) return;

        var mold = _panel.DecorItems.Find(item => item.ItemType.Equals(DecorType.Mold));

        List<string> skinNames = new List<string>
        {
            $"{mold.name}/{mold.name}"
        };
        SpineUtils.SetSkins(_panel.MoldTop.GetComponent<SkeletonGraphic>(), skinNames);

        _panel.MoldTop.onClick.RemoveListener(OnTap);
        _panel.Jelly.SetDecorItems(_panel.DecorItems);
        float originY = _panel.Jelly.MukbangItemIcon.rectTransform.anchoredPosition.y;

        var canvasGroup = _panel.Jelly.MukbangItemIcon.GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
        canvasGroup.LeanAlpha(1f, _timePour);
        LeanTween.value(gameObject, originY + 150, originY, _timePour)
        .setOnUpdate((float val) =>
        {
            _panel.Jelly.MukbangItemIcon.rectTransform.anchoredPosition = new Vector2(0, val);
        })
        .setEase(LeanTweenType.easeInQuint)
        .setOnComplete(() =>
        {
            _panel.Jelly.MukbangItemIcon.GetComponent<SpringCtrl>().PlaySpring();
            AudioManager.Instance.PlaySoundEffect(_pourSound);
        });

        Color color = _panel.MoldTop.GetComponent<SkeletonGraphic>().Skeleton.GetColor();

        LeanTween.value(gameObject, 1f, 0, _timePour + _delayToNext).setOnUpdate((float val) =>
        {
            Color newColor = new Color(color.r, color.g, color.b, val);
            _panel.MoldTop.GetComponent<SkeletonGraphic>().Skeleton.SetColor(newColor);
        }).setOnComplete(() =>
        {
            ExitStep();
        }); ;

        /*_panel.MoldTop.GetComponent<CanvasGroup>().LeanAlpha(0, _timePour + _delayToNext).setOnComplete(() =>
        {
            ExitStep();
        });*/

    }
}
