using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AskPopup : Popup
{
    [SerializeField] TextMeshProUGUI _title;
    [SerializeField] Button _okBtn;

    Action<bool> _result;

    protected override void Awake()
    {
        base.Awake();
        _okBtn.onClick.AddListener(() =>
        {
            this.HidePopup(() =>
            {
                _result?.Invoke(true);
                _result = null;
            });
        });

        if (HideBtn != null)
        {
            _hideBtn.onClick.AddListener(() =>
            {
                _result?.Invoke(false);
                _result = null;
            });
        }

        if (OverlayBtn != null)
        {
            _overlayBtn.onClick.AddListener(() =>
            {
                _result?.Invoke(false);
                _result = null;
            });
        }
    }

    public void ShowPopup(string text, Action<bool> result, Action callOnDone = null)
    {
        if (text != null)
        {
            _title.text = text;
        }
        _result = result;
        this.ShowPopup(callOnDone);
    }

    public override void HidePopup(Action callbackOnComplete = null)
    {
        base.HidePopup(() =>
        {
            callbackOnComplete?.Invoke();
        });
    }
}
